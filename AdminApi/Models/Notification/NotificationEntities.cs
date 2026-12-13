namespace AdminApi.Models.Notification
{
    public static class NotificationChannel
    {
        public const string Email = "Email";
        public const string InApp = "InApp";
    }

    public enum NotificationStatus : byte { Pending = 0, Processing = 1, Sent = 2, Failed = 3, Cancelled = 4 }

    public class Notification
    {
        public long NotificationId { get; set; }
        public required string Channel { get; set; }
        public string? TemplateCode { get; set; }
        public int? RecipientUserId { get; set; }
        public int? RecipientCandidateAccountId { get; set; }
        public string? ToAddress { get; set; }
        public string? Subject { get; set; }
        public required string Body { get; set; }
        public NotificationStatus Status { get; set; }
        public int AttemptCount { get; set; }
        public DateTime NextAttemptAt { get; set; }
        public DateTime? LockedUntil { get; set; }
        public string? LastError { get; set; }
        public string? DedupKey { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? ReadAt { get; set; }
    }

    public class NotificationTemplate
    {
        public int NotificationTemplateId { get; set; }
        public required string Code { get; set; }
        public required string Channel { get; set; }
        public required string Name { get; set; }
        public string? Subject { get; set; }
        public required string Body { get; set; }
        public string? Placeholders { get; set; }
        public bool IsActive { get; set; }
        public int? LastUpdatedBy { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
    }

    public class EmailSettings
    {
        public int EmailSettingsId { get; set; }
        public bool IsEnabled { get; set; }
        public string Host { get; set; } = "";
        public int Port { get; set; }
        public string SecurityMode { get; set; } = "StartTls";
        public string? Username { get; set; }
        public string? PasswordProtected { get; set; }
        public string FromEmail { get; set; } = "";
        public string? FromName { get; set; }
        public int? LastUpdatedBy { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
    }
}
