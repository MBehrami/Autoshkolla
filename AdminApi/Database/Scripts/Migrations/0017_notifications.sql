-- Notification system: SMTP settings, editable templates and the outbox table processed by Hangfire.

CREATE TABLE dbo.EmailSettings (
    EmailSettingsId   INT IDENTITY CONSTRAINT PK_EmailSettings PRIMARY KEY,
    IsEnabled         BIT           NOT NULL CONSTRAINT DF_EmailSettings_IsEnabled DEFAULT 0,
    Host              NVARCHAR(200) NOT NULL CONSTRAINT DF_EmailSettings_Host DEFAULT N'',
    Port              INT           NOT NULL CONSTRAINT DF_EmailSettings_Port DEFAULT 587,
    SecurityMode      NVARCHAR(30)  NOT NULL CONSTRAINT DF_EmailSettings_SecurityMode DEFAULT N'StartTls', -- MailKit SecureSocketOptions name
    Username          NVARCHAR(200) NULL,
    PasswordProtected NVARCHAR(MAX) NULL,   -- encrypted with ASP.NET Core Data Protection, never returned by the API
    FromEmail         NVARCHAR(200) NOT NULL CONSTRAINT DF_EmailSettings_FromEmail DEFAULT N'',
    FromName          NVARCHAR(200) NULL,
    LastUpdatedBy     INT NULL,
    LastUpdatedDate   DATETIME2 NULL
);
GO

-- Carry over the old SMTP settings. The plain-text password is not copied: it must be re-entered in the UI.
INSERT INTO dbo.EmailSettings (IsEnabled, Host, Port, Username, FromEmail, FromName)
SELECT TOP (1) 0, ISNULL(Host, N''), CASE WHEN Port > 0 THEN Port ELSE 587 END, DefaultEmail, ISNULL(DefaultEmail, N''), ISNULL(DisplayName, SiteTitle)
FROM dbo.SiteSettings ORDER BY SiteSettingsId;

IF NOT EXISTS (SELECT 1 FROM dbo.EmailSettings)
    INSERT INTO dbo.EmailSettings DEFAULT VALUES;
GO

CREATE TABLE dbo.NotificationTemplates (
    NotificationTemplateId INT IDENTITY CONSTRAINT PK_NotificationTemplates PRIMARY KEY,
    Code            NVARCHAR(100)  NOT NULL,
    Channel         NVARCHAR(20)   NOT NULL,   -- Email | InApp
    Name            NVARCHAR(200)  NOT NULL,
    Subject         NVARCHAR(300)  NULL,
    Body            NVARCHAR(MAX)  NOT NULL,   -- HTML for Email, plain text for InApp
    Placeholders    NVARCHAR(1000) NULL,       -- comma separated, shown as help in the editor
    IsActive        BIT            NOT NULL CONSTRAINT DF_NotificationTemplates_IsActive DEFAULT 1,
    LastUpdatedBy   INT NULL,
    LastUpdatedDate DATETIME2 NULL,
    CONSTRAINT UQ_NotificationTemplates_Code_Channel UNIQUE (Code, Channel)
);
GO

CREATE TABLE dbo.Notifications (
    NotificationId              BIGINT IDENTITY CONSTRAINT PK_Notifications PRIMARY KEY,
    Channel                     NVARCHAR(20)   NOT NULL,
    TemplateCode                NVARCHAR(100)  NULL,       -- NULL for custom messages
    RecipientUserId             INT NULL,
    RecipientCandidateAccountId INT NULL,
    ToAddress                   NVARCHAR(200)  NULL,       -- email address at enqueue time
    Subject                     NVARCHAR(300)  NULL,
    Body                        NVARCHAR(MAX)  NOT NULL,   -- already rendered
    Status                      TINYINT        NOT NULL CONSTRAINT DF_Notifications_Status DEFAULT 0, -- 0 Pending, 1 Processing, 2 Sent, 3 Failed, 4 Cancelled
    AttemptCount                INT            NOT NULL CONSTRAINT DF_Notifications_AttemptCount DEFAULT 0,
    NextAttemptAt               DATETIME2      NOT NULL CONSTRAINT DF_Notifications_NextAttemptAt DEFAULT SYSUTCDATETIME(),
    LockedUntil                 DATETIME2      NULL,
    LastError                   NVARCHAR(1000) NULL,
    DedupKey                    NVARCHAR(200)  NULL,
    CreatedBy                   INT NULL,
    CreatedAt                   DATETIME2      NOT NULL CONSTRAINT DF_Notifications_CreatedAt DEFAULT SYSUTCDATETIME(),
    SentAt                      DATETIME2      NULL,
    ReadAt                      DATETIME2      NULL
);
GO

CREATE INDEX IX_Notifications_Due ON dbo.Notifications (NextAttemptAt) INCLUDE (Status) WHERE Status IN (0, 1);
CREATE INDEX IX_Notifications_UserInbox ON dbo.Notifications (RecipientUserId, CreatedAt DESC) INCLUDE (ReadAt, Status) WHERE Channel = N'InApp';
CREATE UNIQUE INDEX UX_Notifications_DedupKey ON dbo.Notifications (DedupKey) WHERE DedupKey IS NOT NULL;
GO

-- Default templates. Inserted once by this migration; afterwards they are edited only from the UI.
INSERT INTO dbo.NotificationTemplates (Code, Channel, Name, Subject, Body, Placeholders) VALUES
(N'EmailLayout', N'Email', N'Pamja e përbashkët e email-eve', NULL,
N'<!doctype html>
<html><head><meta charset="utf-8"><title>{{Subject}}</title></head>
<body style="margin:0;background:#f2f3f8;font-family:Arial,Helvetica,sans-serif;">
  <table width="100%" cellpadding="0" cellspacing="0" style="background:#f2f3f8;padding:40px 0;">
    <tr><td align="center">
      <table width="95%" cellpadding="0" cellspacing="0" style="max-width:640px;background:#fff;border-radius:4px;">
        <tr><td style="padding:24px 32px;border-bottom:1px solid #eee;font-size:20px;font-weight:bold;color:#1e1e2d;">{{SiteTitle}}</td></tr>
        <tr><td style="padding:32px;color:#455056;font-size:15px;line-height:24px;">{{Body}}</td></tr>
        <tr><td style="padding:16px 32px;border-top:1px solid #eee;color:#999;font-size:12px;">Ky email u dërgua automatikisht nga {{SiteTitle}}.</td></tr>
      </table>
    </td></tr>
  </table>
</body></html>',
N'Subject,Body,SiteTitle'),

(N'PasswordReset', N'Email', N'Rivendosja e fjalëkalimit', N'Rivendosni fjalëkalimin - {{SiteTitle}}',
N'<p>Përshëndetje {{FullName}},</p>
<p>Kemi marrë një kërkesë për të rivendosur fjalëkalimin tuaj. Klikoni lidhjen më poshtë brenda {{ExpiresInMinutes}} minutave:</p>
<p><a href="{{ResetLink}}" style="background:#455a64;color:#fff;padding:10px 24px;border-radius:4px;text-decoration:none;display:inline-block;">Rivendos fjalëkalimin</a></p>
<p>Nëse nuk e keni kërkuar ju, injoroni këtë email.</p>',
N'FullName,ResetLink,ExpiresInMinutes,SiteTitle'),

(N'Welcome', N'Email', N'Mirëseardhje për përdorues të ri', N'Mirë se vini në {{SiteTitle}}',
N'<p>Përshëndetje {{FullName}},</p>
<p>Llogaria juaj në {{SiteTitle}} u krijua me email-in <b>{{Email}}</b>.</p>
<p><a href="{{LoginUrl}}">Hyni në aplikacion</a></p>',
N'FullName,Email,LoginUrl,SiteTitle');
GO
