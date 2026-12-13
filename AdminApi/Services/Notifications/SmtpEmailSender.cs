using AdminApi.Models.Notification;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.DataProtection;
using MimeKit;

namespace AdminApi.Services.Notifications
{
    /// <summary>Sends HTML email with MailKit using the SMTP settings stored in dbo.EmailSettings.</summary>
    public sealed class SmtpEmailSender(IDataProtectionProvider dataProtection)
    {
        private readonly IDataProtector _protector = dataProtection.CreateProtector("EmailSettings.Password");

        public string ProtectPassword(string password) => _protector.Protect(password);

        /// <summary>Opens one SMTP connection; call <see cref="SmtpSession.SendAsync"/> per message, then dispose.</summary>
        public async Task<SmtpSession> ConnectAsync(EmailSettings settings, CancellationToken ct)
        {
            if (!settings.IsEnabled)
                throw new InvalidOperationException("Dërgimi i email-eve është i çaktivizuar në konfigurime.");
            if (string.IsNullOrWhiteSpace(settings.Host) || string.IsNullOrWhiteSpace(settings.FromEmail))
                throw new InvalidOperationException("Konfigurimi SMTP është i paplotë (Host / From).");

            var client = new SmtpClient { Timeout = 30_000 };
            try
            {
                var security = Enum.TryParse<SecureSocketOptions>(settings.SecurityMode, true, out var s) ? s : SecureSocketOptions.StartTls;
                await client.ConnectAsync(settings.Host, settings.Port, security, ct);
                if (!string.IsNullOrEmpty(settings.PasswordProtected))
                    await client.AuthenticateAsync(settings.Username ?? settings.FromEmail, _protector.Unprotect(settings.PasswordProtected), ct);
                return new SmtpSession(client, new MailboxAddress(settings.FromName ?? settings.FromEmail, settings.FromEmail));
            }
            catch
            {
                client.Dispose();
                throw;
            }
        }

        public sealed class SmtpSession(SmtpClient client, MailboxAddress from) : IAsyncDisposable
        {
            public async Task SendAsync(string to, string? subject, string htmlBody, CancellationToken ct)
            {
                var message = new MimeMessage { Subject = subject ?? "" };
                message.From.Add(from);
                message.To.Add(MailboxAddress.Parse(to));
                message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();
                await client.SendAsync(message, ct);
            }

            public async ValueTask DisposeAsync()
            {
                if (client.IsConnected)
                    try { await client.DisconnectAsync(true); } catch { /* connection already broken */ }
                client.Dispose();
            }
        }
    }
}
