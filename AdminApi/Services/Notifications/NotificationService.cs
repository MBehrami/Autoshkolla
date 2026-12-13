using System.Net;
using System.Text.RegularExpressions;
using AdminApi.Models;
using AdminApi.Models.Notification;
using Hangfire;
using Microsoft.EntityFrameworkCore;

namespace AdminApi.Services.Notifications
{
    /// <summary>Who receives a notification. Email is resolved from the user / candidate account when not given.</summary>
    public sealed record NotificationRecipient(int? UserId = null, int? CandidateAccountId = null, string? Email = null);

    public interface INotificationService
    {
        /// <summary>
        /// Renders every active template with this code (one per channel) and adds the notifications to the current
        /// AppDbContext. Nothing is written until the caller's SaveChangesAsync, so they commit together with the business change.
        /// </summary>
        Task AddAsync(string templateCode, NotificationRecipient to, object? model = null,
                      DateTime? sendAfterUtc = null, string? dedupKey = null, CancellationToken ct = default);

        /// <summary>Custom text without a template. Saved with the caller's SaveChangesAsync.</summary>
        Task AddCustomAsync(string channel, NotificationRecipient to, string? subject, string body,
                            DateTime? sendAfterUtc = null, string? dedupKey = null, CancellationToken ct = default);

        /// <summary>Call after SaveChangesAsync to send now instead of at the next minute.</summary>
        void DispatchSoon();
    }

    public sealed class NotificationService(AppDbContext db, IBackgroundJobClient jobs, IHttpContextAccessor http,
                                            ILogger<NotificationService> log) : INotificationService
    {
        public const string LayoutCode = "EmailLayout";

        public async Task AddAsync(string templateCode, NotificationRecipient to, object? model = null,
                                   DateTime? sendAfterUtc = null, string? dedupKey = null, CancellationToken ct = default)
        {
            var codes = new[] { templateCode, LayoutCode };
            var templates = await db.NotificationTemplates.AsNoTracking()
                .Where(t => codes.Contains(t.Code) && t.IsActive).ToListAsync(ct);
            var layout = templates.FirstOrDefault(t => t.Code == LayoutCode);
            var values = TemplateRenderer.ToValues(model);
            if (!values.ContainsKey("SiteTitle"))
                values["SiteTitle"] = await db.SiteSettings.AsNoTracking().OrderBy(s => s.SiteSettingsId).Select(s => s.SiteTitle).FirstOrDefaultAsync(ct);

            foreach (var t in templates.Where(t => t.Code == templateCode))
            {
                bool isEmail = t.Channel == NotificationChannel.Email;
                var subject = TemplateRenderer.Render(t.Subject ?? "", values, htmlEncode: false, log, t.Code);
                var body = TemplateRenderer.Render(t.Body, values, htmlEncode: isEmail, log, t.Code);
                if (isEmail && layout != null)
                    body = TemplateRenderer.WrapInLayout(layout.Body, subject, body, values.GetValueOrDefault("SiteTitle"));

                await AddRowAsync(t.Channel, to, subject, body, t.Code, sendAfterUtc, dedupKey, ct);
            }
            if (!templates.Any(t => t.Code == templateCode))
                log.LogWarning("No active notification template '{Code}'; nothing queued.", templateCode);
        }

        public Task AddCustomAsync(string channel, NotificationRecipient to, string? subject, string body,
                                   DateTime? sendAfterUtc = null, string? dedupKey = null, CancellationToken ct = default)
            => AddRowAsync(channel, to, subject, body, null, sendAfterUtc, dedupKey, ct);

        public void DispatchSoon() => jobs.Enqueue<NotificationDispatchJob>(j => j.RunAsync(CancellationToken.None));

        private async Task AddRowAsync(string channel, NotificationRecipient to, string? subject, string body, string? templateCode,
                                       DateTime? sendAfterUtc, string? dedupKey, CancellationToken ct)
        {
            // One key per channel, so the same event can produce an email and an in-app message.
            var key = dedupKey == null ? null : $"{dedupKey}:{channel}";
            if (key != null && (await db.Notifications.AnyAsync(n => n.DedupKey == key, ct)
                                || db.Notifications.Local.Any(n => n.DedupKey == key)))
                return;

            string? address = null;
            if (channel == NotificationChannel.Email)
            {
                address = to.Email
                    ?? (to.UserId != null ? await db.Users.Where(u => u.UserId == to.UserId).Select(u => u.Email).FirstOrDefaultAsync(ct) : null)
                    ?? (to.CandidateAccountId != null ? await db.CandidateAccounts.Where(c => c.CandidateAccountId == to.CandidateAccountId).Select(c => c.Email).FirstOrDefaultAsync(ct) : null);
                if (string.IsNullOrWhiteSpace(address))
                {
                    log.LogInformation("Email notification '{Code}' skipped: recipient has no email address.", templateCode);
                    return;
                }
            }

            var now = DateTime.UtcNow;
            // In-app messages have nothing to transmit: visible immediately unless scheduled for later.
            bool deliveredNow = channel == NotificationChannel.InApp && (sendAfterUtc == null || sendAfterUtc <= now);
            db.Notifications.Add(new Notification
            {
                Channel = channel,
                TemplateCode = templateCode,
                RecipientUserId = to.UserId,
                RecipientCandidateAccountId = to.CandidateAccountId,
                ToAddress = address,
                Subject = subject,
                Body = body,
                Status = deliveredNow ? NotificationStatus.Sent : NotificationStatus.Pending,
                SentAt = deliveredNow ? now : null,
                NextAttemptAt = sendAfterUtc ?? now,
                DedupKey = key,
                CreatedBy = int.TryParse(http.HttpContext?.User.FindFirst("sub")?.Value, out var uid) ? uid : null,
                CreatedAt = now
            });
        }
    }

    /// <summary>
    /// {{Name}} placeholder replacement. Deliberately not a template engine: admin-edited templates must not execute code.
    /// </summary>
    public static partial class TemplateRenderer
    {
        [GeneratedRegex(@"\{\{\s*(\w+)\s*\}\}")]
        private static partial Regex Placeholder();

        public static Dictionary<string, string?> ToValues(object? model)
        {
            var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            if (model is IDictionary<string, string?> dict)
                foreach (var kv in dict) values[kv.Key] = kv.Value;
            else if (model != null)
                foreach (var p in model.GetType().GetProperties())
                    values[p.Name] = Convert.ToString(p.GetValue(model), System.Globalization.CultureInfo.InvariantCulture);
            return values;
        }

        public static string Render(string template, IReadOnlyDictionary<string, string?> values, bool htmlEncode,
                                    ILogger? log = null, string? templateCode = null)
            => Placeholder().Replace(template, m =>
            {
                if (values.TryGetValue(m.Groups[1].Value, out var v))
                    return (htmlEncode ? WebUtility.HtmlEncode(v) : v) ?? "";
                log?.LogWarning("Template '{Code}' uses unknown placeholder {Placeholder}.", templateCode, m.Value);
                return m.Value;
            });

        /// <summary>Body is already HTML and goes in unencoded; Subject and SiteTitle are encoded.</summary>
        public static string WrapInLayout(string layout, string subject, string bodyHtml, string? siteTitle)
            => Render(layout, new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
            {
                ["Subject"] = WebUtility.HtmlEncode(subject),
                ["SiteTitle"] = WebUtility.HtmlEncode(siteTitle),
                ["Body"] = bodyHtml
            }, htmlEncode: false);
    }
}
