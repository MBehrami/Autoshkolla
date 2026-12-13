-- Create SuperAdmin role if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [RoleName] = N'SuperAdmin')
BEGIN
    INSERT INTO [dbo].[UserRole] ([RoleName], [RoleDesc], [MenuGroupId], [IsActive], [AddedBy], [DateAdded], [IsMigrationData])
    VALUES (N'SuperAdmin', N'Full system access', 1, 1, 1, GETDATE(), 0);
END
GO

