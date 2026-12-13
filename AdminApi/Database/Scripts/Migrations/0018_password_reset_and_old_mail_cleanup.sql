-- 1) Password reset: Users.ForgetPasswordRef now holds a SHA-256 hash of a one-time token, valid until ForgetPasswordExpires.
--    Old GUID references never expired, so they are invalidated.
ALTER TABLE dbo.Users ADD ForgetPasswordExpires DATETIME2 NULL;
GO
UPDATE dbo.Users SET ForgetPasswordRef = NULL WHERE ForgetPasswordRef IS NOT NULL;
GO

-- 2) SMTP and email texts moved to dbo.EmailSettings / dbo.NotificationTemplates (0017).
--    Dropping the old columns also removes the plain-text SMTP password.
DECLARE @sql NVARCHAR(MAX) = N'';
SELECT @sql += N'ALTER TABLE dbo.SiteSettings DROP CONSTRAINT ' + QUOTENAME(dc.name) + N';'
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID(N'dbo.SiteSettings')
  AND c.name IN (N'DefaultEmail', N'DisplayName', N'Password', N'Host', N'Port',
                 N'ForgetPasswordEmailSubject', N'ForgetPasswordEmailHeader', N'ForgetPasswordEmailBody',
                 N'WelcomeEmailSubject', N'WelcomeEmailHeader', N'WelcomeEmailBody');
EXEC sys.sp_executesql @sql;
GO

ALTER TABLE dbo.SiteSettings DROP COLUMN
    DefaultEmail, DisplayName, Password, Host, Port,
    ForgetPasswordEmailSubject, ForgetPasswordEmailHeader, ForgetPasswordEmailBody,
    WelcomeEmailSubject, WelcomeEmailHeader, WelcomeEmailBody;
GO
