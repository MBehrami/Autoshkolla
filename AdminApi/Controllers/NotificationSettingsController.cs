using AdminApi.Models;
using AdminApi.Models.Helper;
using AdminApi.Models.Notification;
using AdminApi.Services.Notifications;
using MailKit.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminApi.Controllers
{
    /// <summary>SMTP settings, notification templates and the notification log.</summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class NotificationSettingsController(AppDbContext db, SmtpEmailSender smtp, INotificationService notifications) : ControllerBase
    {
        private int CurrentUserId => int.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : 0;

        public sealed record EmailSettingsDto(bool IsEnabled, string Host, int Port, string SecurityMode,
                                              string? Username, string? Password, string FromEmail, string? FromName);
        public sealed record TemplateUpdateDto(string? Subject, string Body, bool IsActive);
        public sealed record PreviewDto(string? Subject, string Body);

        // ── SMTP ──

        [HttpGet]
        public async Task<ActionResult> GetEmailSettings()
        {
            var s = await db.EmailSettings.AsNoTracking().FirstAsync();
            return Ok(new
            {
                s.IsEnabled, s.Host, s.Port, s.SecurityMode, s.Username, s.FromEmail, s.FromName,
                HasPassword = !string.IsNullOrEmpty(s.PasswordProtected), // the password itself is never returned
                SecurityModes = Enum.GetNames<SecureSocketOptions>()
            });
        }

        [HttpPut]
        public async Task<ActionResult> UpdateEmailSettings(EmailSettingsDto model)
        {
            if (!Enum.TryParse<SecureSocketOptions>(model.SecurityMode, true, out _) || model.Port is < 1 or > 65535)
                return BadRequest(new Confirmation { Status = "error", ResponseMsg = "Porti ose siguria SMTP nuk është e vlefshme." });

            var s = await db.EmailSettings.FirstAsync();
            s.IsEnabled = model.IsEnabled;
            s.Host = model.Host.Trim();
            s.Port = model.Port;
            s.SecurityMode = model.SecurityMode;
            s.Username = string.IsNullOrWhiteSpace(model.Username) ? null : model.Username.Trim();
            s.FromEmail = model.FromEmail.Trim();
            s.FromName = model.FromName;
            if (!string.IsNullOrEmpty(model.Password)) // empty = keep the current password
                s.PasswordProtected = smtp.ProtectPassword(model.Password);
            s.LastUpdatedBy = CurrentUserId;
            s.LastUpdatedDate = DateTime.Now;
            await db.SaveChangesAsync();
            return Ok(new Confirmation { Status = "success", ResponseMsg = "U ruajt me sukses" });
        }

        public sealed record TestEmailDto(string? To);

        /// <summary>Sends a test email right away, using the saved settings, to the given address or else the caller's own.</summary>
        [HttpPost]
        public async Task<ActionResult> SendTestEmail([FromBody] TestEmailDto? model, CancellationToken ct)
        {
            var to = model?.To?.Trim();
            if (string.IsNullOrEmpty(to))
                to = await db.Users.Where(u => u.UserId == CurrentUserId).Select(u => u.Email).FirstOrDefaultAsync(ct);
            if (string.IsNullOrWhiteSpace(to))
                return BadRequest(new Confirmation { Status = "error", ResponseMsg = "Përdoruesi juaj nuk ka email." });
            // MimeKit accepts local-only names like "abc", so a domain is required too.
            if (!MimeKit.MailboxAddress.TryParse(to, out var mailbox) || string.IsNullOrEmpty(mailbox.Domain))
                return BadRequest(new Confirmation { Status = "error", ResponseMsg = "Email-i nuk është i vlefshëm." });
            try
            {
                await using var session = await smtp.ConnectAsync(await db.EmailSettings.AsNoTracking().FirstAsync(ct), ct);
                await session.SendAsync(to, "Email testues", "<p>Konfigurimi SMTP funksionon.</p>", ct);
                return Ok(new Confirmation { Status = "success", ResponseMsg = $"Email-i testues u dërgua te {to}" });
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // The SMTP error text is what the admin needs to fix the settings.
                return Ok(new Confirmation { Status = "error", ResponseMsg = "Dërgimi dështoi: " + ex.Message });
            }
        }

        // ── Templates ──

        [HttpGet]
        public async Task<ActionResult> GetTemplates() =>
            Ok(await db.NotificationTemplates.AsNoTracking().OrderBy(t => t.Code).ThenBy(t => t.Channel).ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetTemplate(int id) =>
            await db.NotificationTemplates.FindAsync(id) is { } t ? Ok(t) : NotFound();

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateTemplate(int id, TemplateUpdateDto model)
        {
            var t = await db.NotificationTemplates.FindAsync(id);
            if (t == null) return NotFound();
            if (string.IsNullOrWhiteSpace(model.Body))
                return BadRequest(new Confirmation { Status = "error", ResponseMsg = "Trupi është i detyrueshëm." });
            t.Subject = model.Subject;
            t.Body = model.Body;
            t.IsActive = model.IsActive;
            t.LastUpdatedBy = CurrentUserId;
            t.LastUpdatedDate = DateTime.Now;
            await db.SaveChangesAsync();
            return Ok(new Confirmation { Status = "success", ResponseMsg = "U ruajt me sukses" });
        }

        /// <summary>Renders unsaved subject/body with sample values ("[Name]") inside the email layout.</summary>
        [HttpPost("{id:int}")]
        public async Task<ActionResult> PreviewTemplate(int id, PreviewDto model)
        {
            var t = await db.NotificationTemplates.AsNoTracking().FirstOrDefaultAsync(x => x.NotificationTemplateId == id);
            if (t == null) return NotFound();
            var siteTitle = await db.SiteSettings.AsNoTracking().OrderBy(s => s.SiteSettingsId).Select(s => s.SiteTitle).FirstOrDefaultAsync();
            var values = (t.Placeholders ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToDictionary(p => p, p => (string?)$"[{p}]", StringComparer.OrdinalIgnoreCase);
            values["SiteTitle"] = siteTitle;

            bool isEmail = t.Channel == NotificationChannel.Email;
            var subject = TemplateRenderer.Render(model.Subject ?? "", values, htmlEncode: false);
            var body = TemplateRenderer.Render(model.Body, values, htmlEncode: isEmail);
            if (isEmail && t.Code != NotificationService.LayoutCode)
            {
                var layout = await db.NotificationTemplates.AsNoTracking()
                    .Where(x => x.Code == NotificationService.LayoutCode && x.IsActive).Select(x => x.Body).FirstOrDefaultAsync();
                if (layout != null) body = TemplateRenderer.WrapInLayout(layout, subject, body, siteTitle);
            }
            return Ok(new { subject, body });
        }

        // ── Log ──

        [HttpGet]
        public async Task<ActionResult> GetLog(int page = 1, int pageSize = 25, NotificationStatus? status = null,
                                               string? channel = null, string? search = null)
        {
            pageSize = Math.Clamp(pageSize, 1, 100);
            var q = db.Notifications.AsNoTracking();
            if (status != null) q = q.Where(n => n.Status == status);
            if (!string.IsNullOrEmpty(channel)) q = q.Where(n => n.Channel == channel);
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(n => n.ToAddress!.Contains(search) || n.Subject!.Contains(search));

            var total = await q.CountAsync();
            var items = await q.OrderByDescending(n => n.NotificationId)
                .Skip((Math.Max(page, 1) - 1) * pageSize).Take(pageSize)
                .Select(n => new
                {
                    n.NotificationId, n.Channel, n.TemplateCode, n.RecipientUserId, n.RecipientCandidateAccountId, n.ToAddress,
                    n.Subject, n.Status, n.AttemptCount, n.NextAttemptAt, n.LastError, n.CreatedAt, n.SentAt, n.ReadAt
                })
                .ToListAsync();
            return Ok(new { total, items });
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult> GetLogBody(long id) =>
            await db.Notifications.AsNoTracking().Where(n => n.NotificationId == id).Select(n => new { n.Subject, n.Body }).FirstOrDefaultAsync()
                is { } n ? Ok(n) : NotFound();

        [HttpPost("{id:long}")]
        public Task<ActionResult> Retry(long id) => ChangeStatus(id, NotificationStatus.Failed, n =>
        {
            n.Status = NotificationStatus.Pending;
            n.AttemptCount = 0;
            n.NextAttemptAt = DateTime.UtcNow;
        }, dispatch: true);

        [HttpPost("{id:long}")]
        public Task<ActionResult> Cancel(long id) => ChangeStatus(id, NotificationStatus.Pending, n => n.Status = NotificationStatus.Cancelled);

        private async Task<ActionResult> ChangeStatus(long id, NotificationStatus requiredStatus, Action<Notification> change, bool dispatch = false)
        {
            var n = await db.Notifications.FindAsync(id);
            if (n == null) return NotFound();
            if (n.Status != requiredStatus)
                return BadRequest(new Confirmation { Status = "error", ResponseMsg = "Ky veprim nuk lejohet për statusin aktual." });
            change(n);
            await db.SaveChangesAsync();
            if (dispatch) notifications.DispatchSoon();
            return Ok(new Confirmation { Status = "success", ResponseMsg = "U ruajt me sukses" });
        }
    }
}
