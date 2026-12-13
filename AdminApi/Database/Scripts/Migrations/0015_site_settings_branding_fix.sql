IF OBJECT_ID(N'dbo.SiteSettings', N'U') IS NOT NULL
BEGIN
    UPDATE [dbo].[SiteSettings]
    SET [CopyRightText] = N'© 2026 Autoshkolla Linda',
        [SiteTitle] = N'Autoshkolla'
    WHERE [CopyRightText] IS NULL
       OR [CopyRightText] LIKE N'%Vue Admin%'
       OR [CopyRightText] LIKE N'%2024%';
END
GO

