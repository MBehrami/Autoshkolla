IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuGroup] WHERE [MenuGroupID] = 3)
BEGIN
    SET IDENTITY_INSERT [dbo].[MenuGroup] ON;
    INSERT INTO [dbo].[MenuGroup] ([MenuGroupID],[MenuGroupName],[IsActive],[DateAdded],[AddedBy],[IsMigrationData])
    VALUES (3, N'Instructor Group', 1, GETUTCDATE(), 1, 0);
    SET IDENTITY_INSERT [dbo].[MenuGroup] OFF;
END
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuGroupWiseMenuMapping] WHERE [MenuGroupId] = 3 AND [MenuId] = 14)
BEGIN
    INSERT INTO [dbo].[MenuGroupWiseMenuMapping] ([MenuGroupId],[MenuId],[IsActive],[IsMigrationData],[DateAdded],[AddedBy])
    VALUES (3, 14, 1, 1, GETUTCDATE(), 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [RoleName] = N'Instructor')
BEGIN
    INSERT INTO [dbo].[UserRole] ([RoleName],[RoleDesc],[MenuGroupId],[IsActive],[AddedBy],[DateAdded],[IsMigrationData])
    VALUES (N'Instructor', N'Driving instructor', 3, 1, 1, GETUTCDATE(), 0);
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Menu] WHERE [MenuID] = 15)
BEGIN
    SET IDENTITY_INSERT [dbo].[Menu] ON;
    INSERT INTO [dbo].[Menu] ([MenuID],[ParentID],[MenuTitle],[URL],[IsSubMenu],[SortOrder],[IconClass],[IsActive],[DateAdded],[AddedBy],[IsMigrationData])
    VALUES (15, 0, N'Instructors', N'/instructors', 0, 9, N'mdi-account-tie', 1, GETUTCDATE(), 1, 1);
    SET IDENTITY_INSERT [dbo].[Menu] OFF;
END
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuGroupWiseMenuMapping] WHERE [MenuGroupId] = 1 AND [MenuId] = 15)
BEGIN
    INSERT INTO [dbo].[MenuGroupWiseMenuMapping] ([MenuGroupId],[MenuId],[IsActive],[IsMigrationData],[DateAdded],[AddedBy])
    VALUES (1, 15, 1, 1, GETUTCDATE(), 1);
END
GO

