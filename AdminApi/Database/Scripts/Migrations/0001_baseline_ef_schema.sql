-- Baseline: the schema and seed data produced by the three original EF Core migrations
-- (20250725210556_initial, 20260309204837_candidates and exas, 20260309215112_etestimi_manual_candidate_accounts),
-- generated with `dotnet ef migrations script` and stripped of EF's own history table and transactions.
--
-- Existing databases already have these tables. For them every batch below is compiled but not executed
-- (SET NOEXEC ON), so this script is a no-op there and is simply recorded as applied.
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL
    SET NOEXEC ON;
GO



CREATE TABLE [Contacts] (
    [ContactId] int NOT NULL IDENTITY,
    [Name] nvarchar(200) NOT NULL,
    [Email] nvarchar(200) NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    CONSTRAINT [PK_Contacts] PRIMARY KEY ([ContactId])
);
GO

CREATE TABLE [ErrorLogs] (
    [ErrorLogId] int NOT NULL IDENTITY,
    [Status] int NULL,
    [StatusText] nvarchar(20) NOT NULL,
    [Url] nvarchar(1000) NOT NULL,
    [Message] nvarchar(2000) NULL,
    [AddedBy] int NULL,
    [DateAdded] datetime2 NOT NULL,
    CONSTRAINT [PK_ErrorLogs] PRIMARY KEY ([ErrorLogId])
);
GO

CREATE TABLE [Faqs] (
    [FaqId] int NOT NULL IDENTITY,
    [Title] nvarchar(1000) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_Faqs] PRIMARY KEY ([FaqId])
);
GO

CREATE TABLE [LogHistory] (
    [LogId] bigint NOT NULL IDENTITY,
    [LogCode] nvarchar(max) NULL,
    [LogDate] datetime2 NOT NULL,
    [UserId] int NOT NULL,
    [LogInTime] datetime2 NOT NULL,
    [LogOutTime] datetime2 NULL,
    [Ip] nvarchar(max) NULL,
    [Browser] nvarchar(max) NULL,
    [BrowserVersion] nvarchar(max) NULL,
    [Platform] nvarchar(max) NULL,
    CONSTRAINT [PK_LogHistory] PRIMARY KEY ([LogId])
);
GO

CREATE TABLE [Menu] (
    [MenuID] int NOT NULL IDENTITY,
    [ParentID] int NOT NULL,
    [MenuTitle] nvarchar(100) NOT NULL,
    [URL] nvarchar(500) NULL,
    [IsSubMenu] int NOT NULL,
    [SortOrder] int NOT NULL,
    [IconClass] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [AddedBy] int NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_Menu] PRIMARY KEY ([MenuID])
);
GO

CREATE TABLE [MenuGroup] (
    [MenuGroupID] int NOT NULL IDENTITY,
    [MenuGroupName] nvarchar(100) NOT NULL,
    [IsActive] bit NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [AddedBy] int NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_MenuGroup] PRIMARY KEY ([MenuGroupID])
);
GO

CREATE TABLE [MenuGroupWiseMenuMapping] (
    [MenuGroupWiseMenuMappingId] int NOT NULL IDENTITY,
    [MenuGroupId] int NOT NULL,
    [MenuId] int NOT NULL,
    [IsActive] bit NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [AddedBy] int NOT NULL,
    CONSTRAINT [PK_MenuGroupWiseMenuMapping] PRIMARY KEY ([MenuGroupWiseMenuMappingId])
);
GO

CREATE TABLE [SiteSettings] (
    [SiteSettingsId] int NOT NULL IDENTITY,
    [SiteTitle] nvarchar(100) NULL,
    [WelComeMessage] nvarchar(250) NULL,
    [CopyRightText] nvarchar(350) NULL,
    [LogoPath] nvarchar(500) NULL,
    [FaviconPath] nvarchar(500) NULL,
    [AppBarColor] nvarchar(200) NULL,
    [HeaderColor] nvarchar(50) NULL,
    [FooterColor] nvarchar(200) NULL,
    [BodyColor] nvarchar(200) NULL,
    [AllowWelcomeEmail] bit NOT NULL,
    [AllowFaq] bit NOT NULL,
    [AllowRightClick] bit NOT NULL,
    [ClientUrl] nvarchar(200) NULL,
    [DefaultEmail] nvarchar(200) NULL,
    [DisplayName] nvarchar(200) NULL,
    [Password] nvarchar(200) NULL,
    [Host] nvarchar(100) NULL,
    [Port] int NOT NULL,
    [Version] int NOT NULL,
    [HomeHeader1] nvarchar(max) NULL,
    [HomeDetail1] nvarchar(max) NULL,
    [HomePicture] nvarchar(500) NULL,
    [HomeHeader2] nvarchar(max) NULL,
    [HomeDetail2] nvarchar(max) NULL,
    [HomeBox1Header] nvarchar(max) NULL,
    [HomeBox1Detail] nvarchar(max) NULL,
    [HomeBox2Header] nvarchar(max) NULL,
    [HomeBox2Detail] nvarchar(max) NULL,
    [HomeBox3Header] nvarchar(max) NULL,
    [HomeBox3Detail] nvarchar(max) NULL,
    [HomeBox4Header] nvarchar(max) NULL,
    [HomeBox4Detail] nvarchar(max) NULL,
    [Feature1Header] nvarchar(max) NULL,
    [Feature1Detail] nvarchar(max) NULL,
    [Feature1Picture] nvarchar(500) NULL,
    [Feature2Header] nvarchar(max) NULL,
    [Feature2Detail] nvarchar(max) NULL,
    [Feature2Picture] nvarchar(500) NULL,
    [Feature3Header] nvarchar(max) NULL,
    [Feature3Detail] nvarchar(max) NULL,
    [Feature3Picture] nvarchar(500) NULL,
    [Feature4Header] nvarchar(max) NULL,
    [Feature4Detail] nvarchar(max) NULL,
    [Feature4Picture] nvarchar(500) NULL,
    [RegistrationText] nvarchar(max) NULL,
    [ContactUsText] nvarchar(max) NULL,
    [ContactUsTelephone] nvarchar(max) NULL,
    [ContactUsEmail] nvarchar(max) NULL,
    [FooterText] nvarchar(max) NULL,
    [FooterFacebook] nvarchar(max) NULL,
    [FooterTwitter] nvarchar(max) NULL,
    [FooterLinkedin] nvarchar(max) NULL,
    [FooterInstagram] nvarchar(max) NULL,
    [ForgetPasswordEmailSubject] nvarchar(max) NULL,
    [ForgetPasswordEmailHeader] nvarchar(max) NULL,
    [ForgetPasswordEmailBody] nvarchar(max) NULL,
    [WelcomeEmailSubject] nvarchar(max) NULL,
    [WelcomeEmailHeader] nvarchar(max) NULL,
    [WelcomeEmailBody] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_SiteSettings] PRIMARY KEY ([SiteSettingsId])
);
GO

CREATE TABLE [UserRole] (
    [UserRoleId] int NOT NULL IDENTITY,
    [RoleName] nvarchar(100) NOT NULL,
    [RoleDesc] nvarchar(500) NULL,
    [MenuGroupId] int NULL,
    [IsActive] bit NOT NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_UserRole] PRIMARY KEY ([UserRoleId])
);
GO

CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [UserRoleId] int NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [Password] nvarchar(100) NOT NULL,
    [PasswordSalt] nvarchar(max) NULL,
    [Mobile] nvarchar(100) NULL,
    [DateOfBirth] nvarchar(max) NULL,
    [ImagePath] nvarchar(500) NULL,
    [ForgetPasswordRef] nvarchar(200) NULL,
    [IsActive] bit NOT NULL,
    [AddedBy] int NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [LastPasswordChangeDate] datetime2 NULL,
    [PasswordChangedBy] int NULL,
    [IsPasswordChange] bit NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
);
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'FaqId', N'AddedBy', N'DateAdded', N'Description', N'IsActive', N'IsMigrationData', N'LastUpdatedBy', N'LastUpdatedDate', N'Title') AND [object_id] = OBJECT_ID(N'[Faqs]'))
    SET IDENTITY_INSERT [Faqs] ON;
INSERT INTO [Faqs] ([FaqId], [AddedBy], [DateAdded], [Description], [IsActive], [IsMigrationData], [LastUpdatedBy], [LastUpdatedDate], [Title])
VALUES (1, 1, '2025-07-25T23:05:56.4238942+02:00', N'Vue Admin is a single page admin template developed by Vue with .Net core 8 API. It’s covered most common features that you need to start a project.', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, N'What are the purposes of this app?'),
(2, 1, '2025-07-25T23:05:56.4238945+02:00', N'The most amazing part of this template is, you have five popular Relational database connectivity options here. You have flexibility to choose Sql server, Mysql, Sqlite, PostgreSql and Oracle 12c+.', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, N'Why this app differs from others?');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'FaqId', N'AddedBy', N'DateAdded', N'Description', N'IsActive', N'IsMigrationData', N'LastUpdatedBy', N'LastUpdatedDate', N'Title') AND [object_id] = OBJECT_ID(N'[Faqs]'))
    SET IDENTITY_INSERT [Faqs] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'AddedBy', N'DateAdded', N'IconClass', N'IsActive', N'IsMigrationData', N'IsSubMenu', N'LastUpdatedBy', N'LastUpdatedDate', N'MenuTitle', N'ParentID', N'SortOrder', N'URL') AND [object_id] = OBJECT_ID(N'[Menu]'))
    SET IDENTITY_INSERT [Menu] ON;
INSERT INTO [Menu] ([MenuID], [AddedBy], [DateAdded], [IconClass], [IsActive], [IsMigrationData], [IsSubMenu], [LastUpdatedBy], [LastUpdatedDate], [MenuTitle], [ParentID], [SortOrder], [URL])
VALUES (1, 1, '2025-07-25T23:05:56.4238032+02:00', N'mdi-menu', CAST(0 AS bit), CAST(1 AS bit), 1, NULL, NULL, N'Menus', 0, 2, N''),
(2, 1, '2025-07-25T23:05:56.4238036+02:00', N'', CAST(0 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'All Menu', 1, 0, N'/menu'),
(3, 1, '2025-07-25T23:05:56.4238039+02:00', N'', CAST(0 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'Menu Group', 1, 0, N'/menu-group'),
(4, 1, '2025-07-25T23:05:56.4238042+02:00', N'mdi-account', CAST(0 AS bit), CAST(1 AS bit), 1, NULL, NULL, N'Users', 0, 3, N''),
(5, 1, '2025-07-25T23:05:56.4238044+02:00', N'', CAST(0 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'All User', 4, 0, N'/users'),
(6, 1, '2025-07-25T23:05:56.4238046+02:00', N'', CAST(0 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'Roles', 4, 0, N'/user-role'),
(7, 1, '2025-07-25T23:05:56.4238049+02:00', N'mdi-history', CAST(0 AS bit), CAST(1 AS bit), 1, NULL, NULL, N'Logs', 0, 4, N''),
(8, 1, '2025-07-25T23:05:56.4238051+02:00', N'', CAST(0 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'Browsing Log', 7, 0, N'/browse-log'),
(9, 1, '2025-07-25T23:05:56.4238055+02:00', N'', CAST(0 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'Error Log', 7, 0, N'/error-log'),
(10, 1, '2025-07-25T23:05:56.4238083+02:00', N'mdi-home', CAST(1 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'Dashboard', 0, 1, N'/dashboard'),
(11, 1, '2025-07-25T23:05:56.4238085+02:00', N'mdi-frequently-asked-questions', CAST(0 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'FAQ', 0, 5, N'/faq'),
(12, 1, '2025-07-25T23:05:56.4238088+02:00', N'mdi-contacts', CAST(0 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'Contact', 0, 6, N'/contact'),
(13, 1, '2025-07-25T23:05:56.4238090+02:00', N'mdi-cog', CAST(0 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'App Settings', 0, 7, N'/settings');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'AddedBy', N'DateAdded', N'IconClass', N'IsActive', N'IsMigrationData', N'IsSubMenu', N'LastUpdatedBy', N'LastUpdatedDate', N'MenuTitle', N'ParentID', N'SortOrder', N'URL') AND [object_id] = OBJECT_ID(N'[Menu]'))
    SET IDENTITY_INSERT [Menu] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuGroupID', N'AddedBy', N'DateAdded', N'IsActive', N'IsMigrationData', N'LastUpdatedBy', N'LastUpdatedDate', N'MenuGroupName') AND [object_id] = OBJECT_ID(N'[MenuGroup]'))
    SET IDENTITY_INSERT [MenuGroup] ON;
INSERT INTO [MenuGroup] ([MenuGroupID], [AddedBy], [DateAdded], [IsActive], [IsMigrationData], [LastUpdatedBy], [LastUpdatedDate], [MenuGroupName])
VALUES (1, 1, '2025-07-25T23:05:56.4236753+02:00', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, N'Super Admin Group'),
(2, 1, '2025-07-25T23:05:56.4236805+02:00', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, N'User Group');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuGroupID', N'AddedBy', N'DateAdded', N'IsActive', N'IsMigrationData', N'LastUpdatedBy', N'LastUpdatedDate', N'MenuGroupName') AND [object_id] = OBJECT_ID(N'[MenuGroup]'))
    SET IDENTITY_INSERT [MenuGroup] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuGroupWiseMenuMappingId', N'AddedBy', N'DateAdded', N'IsActive', N'IsMigrationData', N'MenuGroupId', N'MenuId') AND [object_id] = OBJECT_ID(N'[MenuGroupWiseMenuMapping]'))
    SET IDENTITY_INSERT [MenuGroupWiseMenuMapping] ON;
INSERT INTO [MenuGroupWiseMenuMapping] ([MenuGroupWiseMenuMappingId], [AddedBy], [DateAdded], [IsActive], [IsMigrationData], [MenuGroupId], [MenuId])
VALUES (1, 1, '2025-07-25T23:05:56.4238413+02:00', CAST(1 AS bit), CAST(1 AS bit), 1, 2),
(2, 1, '2025-07-25T23:05:56.4238421+02:00', CAST(1 AS bit), CAST(1 AS bit), 1, 3),
(3, 1, '2025-07-25T23:05:56.4238424+02:00', CAST(1 AS bit), CAST(1 AS bit), 1, 5),
(4, 1, '2025-07-25T23:05:56.4238426+02:00', CAST(1 AS bit), CAST(1 AS bit), 1, 6),
(5, 1, '2025-07-25T23:05:56.4238428+02:00', CAST(1 AS bit), CAST(1 AS bit), 1, 8),
(6, 1, '2025-07-25T23:05:56.4238430+02:00', CAST(1 AS bit), CAST(1 AS bit), 1, 9),
(7, 1, '2025-07-25T23:05:56.4238432+02:00', CAST(1 AS bit), CAST(1 AS bit), 1, 10),
(8, 1, '2025-07-25T23:05:56.4238434+02:00', CAST(1 AS bit), CAST(1 AS bit), 1, 11),
(9, 1, '2025-07-25T23:05:56.4238436+02:00', CAST(1 AS bit), CAST(1 AS bit), 1, 12),
(10, 1, '2025-07-25T23:05:56.4238438+02:00', CAST(1 AS bit), CAST(1 AS bit), 1, 13),
(11, 1, '2025-07-25T23:05:56.4238439+02:00', CAST(1 AS bit), CAST(1 AS bit), 2, 10);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuGroupWiseMenuMappingId', N'AddedBy', N'DateAdded', N'IsActive', N'IsMigrationData', N'MenuGroupId', N'MenuId') AND [object_id] = OBJECT_ID(N'[MenuGroupWiseMenuMapping]'))
    SET IDENTITY_INSERT [MenuGroupWiseMenuMapping] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SiteSettingsId', N'AddedBy', N'AllowFaq', N'AllowRightClick', N'AllowWelcomeEmail', N'AppBarColor', N'BodyColor', N'ClientUrl', N'ContactUsEmail', N'ContactUsTelephone', N'ContactUsText', N'CopyRightText', N'DateAdded', N'DefaultEmail', N'DisplayName', N'FaviconPath', N'Feature1Detail', N'Feature1Header', N'Feature1Picture', N'Feature2Detail', N'Feature2Header', N'Feature2Picture', N'Feature3Detail', N'Feature3Header', N'Feature3Picture', N'Feature4Detail', N'Feature4Header', N'Feature4Picture', N'FooterColor', N'FooterFacebook', N'FooterInstagram', N'FooterLinkedin', N'FooterText', N'FooterTwitter', N'ForgetPasswordEmailBody', N'ForgetPasswordEmailHeader', N'ForgetPasswordEmailSubject', N'HeaderColor', N'HomeBox1Detail', N'HomeBox1Header', N'HomeBox2Detail', N'HomeBox2Header', N'HomeBox3Detail', N'HomeBox3Header', N'HomeBox4Detail', N'HomeBox4Header', N'HomeDetail1', N'HomeDetail2', N'HomeHeader1', N'HomeHeader2', N'HomePicture', N'Host', N'IsActive', N'IsMigrationData', N'LastUpdatedBy', N'LastUpdatedDate', N'LogoPath', N'Password', N'Port', N'RegistrationText', N'SiteTitle', N'Version', N'WelComeMessage', N'WelcomeEmailBody', N'WelcomeEmailHeader', N'WelcomeEmailSubject') AND [object_id] = OBJECT_ID(N'[SiteSettings]'))
    SET IDENTITY_INSERT [SiteSettings] ON;
INSERT INTO [SiteSettings] ([SiteSettingsId], [AddedBy], [AllowFaq], [AllowRightClick], [AllowWelcomeEmail], [AppBarColor], [BodyColor], [ClientUrl], [ContactUsEmail], [ContactUsTelephone], [ContactUsText], [CopyRightText], [DateAdded], [DefaultEmail], [DisplayName], [FaviconPath], [Feature1Detail], [Feature1Header], [Feature1Picture], [Feature2Detail], [Feature2Header], [Feature2Picture], [Feature3Detail], [Feature3Header], [Feature3Picture], [Feature4Detail], [Feature4Header], [Feature4Picture], [FooterColor], [FooterFacebook], [FooterInstagram], [FooterLinkedin], [FooterText], [FooterTwitter], [ForgetPasswordEmailBody], [ForgetPasswordEmailHeader], [ForgetPasswordEmailSubject], [HeaderColor], [HomeBox1Detail], [HomeBox1Header], [HomeBox2Detail], [HomeBox2Header], [HomeBox3Detail], [HomeBox3Header], [HomeBox4Detail], [HomeBox4Header], [HomeDetail1], [HomeDetail2], [HomeHeader1], [HomeHeader2], [HomePicture], [Host], [IsActive], [IsMigrationData], [LastUpdatedBy], [LastUpdatedDate], [LogoPath], [Password], [Port], [RegistrationText], [SiteTitle], [Version], [WelComeMessage], [WelcomeEmailBody], [WelcomeEmailHeader], [WelcomeEmailSubject])
VALUES (1, 1, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N'#363636', N'#F9F9F9', NULL, N'email@email.com', N'+xx (xx) xxxxx-xxxx', N'Lorem ipsum dolor sit amet consectetur adipisicing elit. Iste explicabo commodi quisquam asperiores dolore ad enim provident veniam perferendis voluptate, perspiciatis. ', N'© 2024 Copyright Vue Admin', '2025-07-25T23:05:56.4238725+02:00', N'', NULL, N'', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.', N'Lorem ipsum', N'', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.', N'Lorem ipsum', N'', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.', N'Lorem ipsum', N'', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.', N'Lorem ipsum', N'', N'#FFFFFF', N'', N'', N'', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.', N'', N'Forget Password Body', N'Forget Password Header', N'Forget Password', N'#F5F5F5', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.', N'Lorem ipsum', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.', N'Lorem ipsum', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.', N'Lorem ipsum', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.', N'Lorem ipsum', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat.', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.', N'Lorem ipsum dolor sit amet !', N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam', N'', N'smtp.gmail.com', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, N'', N'', 587, N'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.', N'Vue Admin', 1, N'Hello there,Sign in to start your task!', N'Welcome Body', N'Welcome Header', N'Welcome');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SiteSettingsId', N'AddedBy', N'AllowFaq', N'AllowRightClick', N'AllowWelcomeEmail', N'AppBarColor', N'BodyColor', N'ClientUrl', N'ContactUsEmail', N'ContactUsTelephone', N'ContactUsText', N'CopyRightText', N'DateAdded', N'DefaultEmail', N'DisplayName', N'FaviconPath', N'Feature1Detail', N'Feature1Header', N'Feature1Picture', N'Feature2Detail', N'Feature2Header', N'Feature2Picture', N'Feature3Detail', N'Feature3Header', N'Feature3Picture', N'Feature4Detail', N'Feature4Header', N'Feature4Picture', N'FooterColor', N'FooterFacebook', N'FooterInstagram', N'FooterLinkedin', N'FooterText', N'FooterTwitter', N'ForgetPasswordEmailBody', N'ForgetPasswordEmailHeader', N'ForgetPasswordEmailSubject', N'HeaderColor', N'HomeBox1Detail', N'HomeBox1Header', N'HomeBox2Detail', N'HomeBox2Header', N'HomeBox3Detail', N'HomeBox3Header', N'HomeBox4Detail', N'HomeBox4Header', N'HomeDetail1', N'HomeDetail2', N'HomeHeader1', N'HomeHeader2', N'HomePicture', N'Host', N'IsActive', N'IsMigrationData', N'LastUpdatedBy', N'LastUpdatedDate', N'LogoPath', N'Password', N'Port', N'RegistrationText', N'SiteTitle', N'Version', N'WelComeMessage', N'WelcomeEmailBody', N'WelcomeEmailHeader', N'WelcomeEmailSubject') AND [object_id] = OBJECT_ID(N'[SiteSettings]'))
    SET IDENTITY_INSERT [SiteSettings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserRoleId', N'AddedBy', N'DateAdded', N'IsActive', N'IsMigrationData', N'LastUpdatedBy', N'LastUpdatedDate', N'MenuGroupId', N'RoleDesc', N'RoleName') AND [object_id] = OBJECT_ID(N'[UserRole]'))
    SET IDENTITY_INSERT [UserRole] ON;
INSERT INTO [UserRole] ([UserRoleId], [AddedBy], [DateAdded], [IsActive], [IsMigrationData], [LastUpdatedBy], [LastUpdatedDate], [MenuGroupId], [RoleDesc], [RoleName])
VALUES (1, 1, '2025-07-25T23:05:56.4237121+02:00', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, 1, NULL, N'Admin'),
(2, 1, '2025-07-25T23:05:56.4237125+02:00', CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, 2, NULL, N'User');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserRoleId', N'AddedBy', N'DateAdded', N'IsActive', N'IsMigrationData', N'LastUpdatedBy', N'LastUpdatedDate', N'MenuGroupId', N'RoleDesc', N'RoleName') AND [object_id] = OBJECT_ID(N'[UserRole]'))
    SET IDENTITY_INSERT [UserRole] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'AddedBy', N'DateAdded', N'DateOfBirth', N'Email', N'ForgetPasswordRef', N'FullName', N'ImagePath', N'IsActive', N'IsMigrationData', N'IsPasswordChange', N'LastPasswordChangeDate', N'LastUpdatedBy', N'LastUpdatedDate', N'Mobile', N'Password', N'PasswordChangedBy', N'PasswordSalt', N'UserRoleId') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] ON;
INSERT INTO [Users] ([UserId], [AddedBy], [DateAdded], [DateOfBirth], [Email], [ForgetPasswordRef], [FullName], [ImagePath], [IsActive], [IsMigrationData], [IsPasswordChange], [LastPasswordChangeDate], [LastUpdatedBy], [LastUpdatedDate], [Mobile], [Password], [PasswordChangedBy], [PasswordSalt], [UserRoleId])
VALUES (1, 1, '2025-07-25T23:05:56.4237701+02:00', NULL, N'admin@vueadmin.com', NULL, N'John Doe', NULL, CAST(1 AS bit), CAST(1 AS bit), CAST(0 AS bit), NULL, NULL, NULL, NULL, N'c7JZ+u1vrHp/FQqdD69JQhBTDoLnCNba6dqVyKpEXu4=', NULL, N'3fdcuIxZk3sdxmjJPM0FuA==', 1),
(2, 1, '2025-07-25T23:05:56.4237707+02:00', NULL, N'user@vueadmin.com', NULL, N'Helen Smith', NULL, CAST(1 AS bit), CAST(1 AS bit), CAST(0 AS bit), NULL, NULL, NULL, NULL, N'AJNri22q/JA3fbO4m0QIRYxEChegS461t7J1f7C/td8=', NULL, N'gLtMyAEbVeLjZGj312VXyg==', 2);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'AddedBy', N'DateAdded', N'DateOfBirth', N'Email', N'ForgetPasswordRef', N'FullName', N'ImagePath', N'IsActive', N'IsMigrationData', N'IsPasswordChange', N'LastPasswordChangeDate', N'LastUpdatedBy', N'LastUpdatedDate', N'Mobile', N'Password', N'PasswordChangedBy', N'PasswordSalt', N'UserRoleId') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] OFF;
GO




DROP TABLE [Contacts];
GO

DROP TABLE [Faqs];
GO

DELETE FROM [Menu]
WHERE [MenuID] = 11;
SELECT @@ROWCOUNT;

GO

DELETE FROM [Menu]
WHERE [MenuID] = 12;
SELECT @@ROWCOUNT;

GO

CREATE TABLE [CandidateInstallments] (
    [InstallmentId] int NOT NULL IDENTITY,
    [CandidateId] int NOT NULL,
    [InstallmentNumber] int NOT NULL,
    [Amount] int NOT NULL,
    [InstallmentDate] nvarchar(20) NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_CandidateInstallments] PRIMARY KEY ([InstallmentId])
);
GO

CREATE TABLE [Candidates] (
    [CandidateId] int NOT NULL IDENTITY,
    [SerialNumber] nvarchar(4) NULL,
    [FirstName] nvarchar(100) NOT NULL,
    [ParentName] nvarchar(100) NULL,
    [LastName] nvarchar(100) NOT NULL,
    [DateOfBirth] nvarchar(20) NULL,
    [PersonalNumber] nvarchar(10) NULL,
    [PhoneNumber] nvarchar(50) NULL,
    [PlaceOfBirth] nvarchar(200) NULL,
    [Address] nvarchar(500) NULL,
    [CategoryId] int NOT NULL,
    [InstructorId] int NULL,
    [VehicleType] nvarchar(20) NULL,
    [PaymentMethod] nvarchar(20) NULL,
    [PracticalHours] int NULL,
    [TotalServiceAmount] int NOT NULL,
    [DocWithdrawalAmount] int NULL,
    [DocWithdrawalDate] nvarchar(20) NULL,
    [DrivingPaymentAmount] int NULL,
    [DrivingPaymentDate] nvarchar(20) NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_Candidates] PRIMARY KEY ([CandidateId])
);
GO

CREATE TABLE [Categories] (
    [CategoryId] int NOT NULL IDENTITY,
    [CategoryName] nvarchar(10) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
);
GO

CREATE TABLE [DailyReportEntries] (
    [DailyReportEntryId] int NOT NULL IDENTITY,
    [EntryDate] nvarchar(20) NOT NULL,
    [EntryType] nvarchar(20) NOT NULL,
    [SerialNumber] int NOT NULL,
    [FullName] nvarchar(200) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Description] nvarchar(500) NOT NULL,
    [SourceType] nvarchar(50) NULL,
    [SourceId] int NULL,
    [ReversalOfEntryId] int NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    CONSTRAINT [PK_DailyReportEntries] PRIMARY KEY ([DailyReportEntryId])
);
GO

CREATE TABLE [DailyReportStatuses] (
    [DailyReportStatusId] int NOT NULL IDENTITY,
    [ReportDate] nvarchar(20) NOT NULL,
    [Status] nvarchar(10) NOT NULL,
    [ClosedBy] int NULL,
    [ClosedAt] datetime2 NULL,
    CONSTRAINT [PK_DailyReportStatuses] PRIMARY KEY ([DailyReportStatusId])
);
GO

CREATE TABLE [DrivingSessions] (
    [DrivingSessionId] int NOT NULL IDENTITY,
    [CandidateId] int NOT NULL,
    [VehicleId] int NOT NULL,
    [InstructorUserId] int NULL,
    [DrivingDate] nvarchar(20) NOT NULL,
    [DrivingTime] nvarchar(10) NOT NULL,
    [PaymentAmount] decimal(18,2) NOT NULL,
    [PaymentDate] nvarchar(20) NULL,
    [Status] nvarchar(20) NULL,
    [Examiner] nvarchar(100) NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    CONSTRAINT [PK_DrivingSessions] PRIMARY KEY ([DrivingSessionId])
);
GO

CREATE TABLE [ExamCategories] (
    [ExamCategoryId] int NOT NULL IDENTITY,
    [Code] nvarchar(20) NOT NULL,
    [Title] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    [SortOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    [AddedBy] int NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_ExamCategories] PRIMARY KEY ([ExamCategoryId])
);
GO

CREATE TABLE [InstructorProfiles] (
    [InstructorProfileId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [FirstName] nvarchar(100) NULL,
    [ParentName] nvarchar(100) NULL,
    [LastName] nvarchar(100) NULL,
    [PersonalNumber] nvarchar(10) NULL,
    [ScheduleType] nvarchar(20) NULL,
    [LicenseNumber] nvarchar(50) NULL,
    [LicenseValidityDate] nvarchar(20) NULL,
    [LicensePhotoPath] nvarchar(500) NULL,
    [DateAdded] datetime2 NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_InstructorProfiles] PRIMARY KEY ([InstructorProfileId])
);
GO

CREATE TABLE [PracticalLessons] (
    [PracticalLessonId] int NOT NULL IDENTITY,
    [CandidateId] int NOT NULL,
    [InstructorUserId] int NOT NULL,
    [LessonDate] nvarchar(20) NOT NULL,
    [Time] nvarchar(10) NOT NULL,
    [EndTime] nvarchar(10) NULL,
    [Vehicle] nvarchar(100) NULL,
    [DateAdded] datetime2 NOT NULL,
    CONSTRAINT [PK_PracticalLessons] PRIMARY KEY ([PracticalLessonId])
);
GO

CREATE TABLE [ScheduleEvents] (
    [ScheduleEventId] int NOT NULL IDENTITY,
    [EventDate] nvarchar(20) NOT NULL,
    [StartTime] nvarchar(10) NOT NULL,
    [EndTime] nvarchar(10) NOT NULL,
    [InstructorUserId] int NOT NULL,
    [CandidateId] int NOT NULL,
    [VehicleId] int NOT NULL,
    [Notes] nvarchar(500) NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    CONSTRAINT [PK_ScheduleEvents] PRIMARY KEY ([ScheduleEventId])
);
GO

CREATE TABLE [VehicleFuels] (
    [VehicleFuelId] int NOT NULL IDENTITY,
    [FillDate] nvarchar(20) NOT NULL,
    [VehicleId] int NOT NULL,
    [FuelAmount] decimal(18,2) NOT NULL,
    [FuelType] nvarchar(20) NOT NULL,
    [StaffUserId] int NOT NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    CONSTRAINT [PK_VehicleFuels] PRIMARY KEY ([VehicleFuelId])
);
GO

CREATE TABLE [Vehicles] (
    [VehicleId] int NOT NULL IDENTITY,
    [PlateNumber] nvarchar(20) NOT NULL,
    [ChassisNumber] nvarchar(50) NULL,
    [Color] nvarchar(30) NULL,
    [Type] nvarchar(50) NULL,
    [Brand] nvarchar(50) NULL,
    [RegistrationDate] nvarchar(20) NULL,
    [ExpiryDate] nvarchar(20) NULL,
    [CertificateNumber] nvarchar(50) NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_Vehicles] PRIMARY KEY ([VehicleId])
);
GO

CREATE TABLE [VehicleServices] (
    [VehicleServiceId] int NOT NULL IDENTITY,
    [VehicleId] int NOT NULL,
    [ServiceDate] nvarchar(20) NULL,
    [Description] nvarchar(500) NULL,
    [Cost] decimal(18,2) NULL,
    [AddedBy] int NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    CONSTRAINT [PK_VehicleServices] PRIMARY KEY ([VehicleServiceId])
);
GO

CREATE TABLE [CandidateAccounts] (
    [CandidateAccountId] int NOT NULL IDENTITY,
    [CandidateId] int NOT NULL,
    [PhoneNumber] nvarchar(50) NOT NULL,
    [Email] nvarchar(100) NULL,
    [Password] nvarchar(200) NOT NULL,
    [PasswordSalt] nvarchar(max) NULL,
    [ValidTo] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    [LastLoginDate] datetime2 NULL,
    [AddedBy] int NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_CandidateAccounts] PRIMARY KEY ([CandidateAccountId]),
    CONSTRAINT [FK_CandidateAccounts_Candidates_CandidateId] FOREIGN KEY ([CandidateId]) REFERENCES [Candidates] ([CandidateId]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Exams] (
    [ExamId] int NOT NULL IDENTITY,
    [ExamCategoryId] int NOT NULL,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [DurationMinutes] int NOT NULL,
    [PassPercent] int NOT NULL,
    [SortOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    [AddedBy] int NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_Exams] PRIMARY KEY ([ExamId]),
    CONSTRAINT [FK_Exams_ExamCategories_ExamCategoryId] FOREIGN KEY ([ExamCategoryId]) REFERENCES [ExamCategories] ([ExamCategoryId]) ON DELETE CASCADE
);
GO

CREATE TABLE [ExamQuestions] (
    [ExamQuestionId] int NOT NULL IDENTITY,
    [ExamId] int NOT NULL,
    [Text] nvarchar(2000) NOT NULL,
    [ImagePath] nvarchar(500) NULL,
    [SortOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    [AddedBy] int NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_ExamQuestions] PRIMARY KEY ([ExamQuestionId]),
    CONSTRAINT [FK_ExamQuestions_Exams_ExamId] FOREIGN KEY ([ExamId]) REFERENCES [Exams] ([ExamId]) ON DELETE CASCADE
);
GO

CREATE TABLE [ExamQuestionOptions] (
    [ExamQuestionOptionId] int NOT NULL IDENTITY,
    [ExamQuestionId] int NOT NULL,
    [OptionText] nvarchar(1000) NOT NULL,
    [IsCorrect] bit NOT NULL,
    [SortOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    [AddedBy] int NOT NULL,
    [IsMigrationData] bit NOT NULL,
    [DateAdded] datetime2 NOT NULL,
    [LastUpdatedDate] datetime2 NULL,
    [LastUpdatedBy] int NULL,
    CONSTRAINT [PK_ExamQuestionOptions] PRIMARY KEY ([ExamQuestionOptionId]),
    CONSTRAINT [FK_ExamQuestionOptions_ExamQuestions_ExamQuestionId] FOREIGN KEY ([ExamQuestionId]) REFERENCES [ExamQuestions] ([ExamQuestionId]) ON DELETE CASCADE
);
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'AddedBy', N'CategoryName', N'DateAdded', N'Description', N'IsActive', N'IsMigrationData', N'LastUpdatedBy', N'LastUpdatedDate') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([CategoryId], [AddedBy], [CategoryName], [DateAdded], [Description], [IsActive], [IsMigrationData], [LastUpdatedBy], [LastUpdatedDate])
VALUES (1, 1, N'A1', '2026-03-09T21:48:36.9932817+01:00', NULL, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL),
(2, 1, N'A2', '2026-03-09T21:48:36.9932820+01:00', NULL, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL),
(3, 1, N'A', '2026-03-09T21:48:36.9932822+01:00', NULL, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL),
(4, 1, N'B', '2026-03-09T21:48:36.9932823+01:00', NULL, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL),
(5, 1, N'B+E', '2026-03-09T21:48:36.9932824+01:00', NULL, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL),
(6, 1, N'C1', '2026-03-09T21:48:36.9932826+01:00', NULL, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL),
(7, 1, N'C', '2026-03-09T21:48:36.9932827+01:00', NULL, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'AddedBy', N'CategoryName', N'DateAdded', N'Description', N'IsActive', N'IsMigrationData', N'LastUpdatedBy', N'LastUpdatedDate') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] OFF;
GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932105+01:00'
WHERE [MenuID] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932109+01:00'
WHERE [MenuID] = 2;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932111+01:00'
WHERE [MenuID] = 3;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932113+01:00'
WHERE [MenuID] = 4;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932114+01:00'
WHERE [MenuID] = 5;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932116+01:00'
WHERE [MenuID] = 6;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932118+01:00'
WHERE [MenuID] = 7;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932119+01:00'
WHERE [MenuID] = 8;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932121+01:00'
WHERE [MenuID] = 9;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932123+01:00'
WHERE [MenuID] = 10;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T21:48:36.9932124+01:00'
WHERE [MenuID] = 13;
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'AddedBy', N'DateAdded', N'IconClass', N'IsActive', N'IsMigrationData', N'IsSubMenu', N'LastUpdatedBy', N'LastUpdatedDate', N'MenuTitle', N'ParentID', N'SortOrder', N'URL') AND [object_id] = OBJECT_ID(N'[Menu]'))
    SET IDENTITY_INSERT [Menu] ON;
INSERT INTO [Menu] ([MenuID], [AddedBy], [DateAdded], [IconClass], [IsActive], [IsMigrationData], [IsSubMenu], [LastUpdatedBy], [LastUpdatedDate], [MenuTitle], [ParentID], [SortOrder], [URL])
VALUES (14, 1, '2026-03-09T21:48:36.9932126+01:00', N'mdi-account-group', CAST(1 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'Candidates', 0, 8, N'/candidates'),
(15, 1, '2026-03-09T21:48:36.9932128+01:00', N'mdi-account-tie', CAST(1 AS bit), CAST(1 AS bit), 0, NULL, NULL, N'Instructors', 0, 9, N'/instructors');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'AddedBy', N'DateAdded', N'IconClass', N'IsActive', N'IsMigrationData', N'IsSubMenu', N'LastUpdatedBy', N'LastUpdatedDate', N'MenuTitle', N'ParentID', N'SortOrder', N'URL') AND [object_id] = OBJECT_ID(N'[Menu]'))
    SET IDENTITY_INSERT [Menu] OFF;
GO

UPDATE [MenuGroup] SET [DateAdded] = '2026-03-09T21:48:36.9931084+01:00'
WHERE [MenuGroupID] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroup] SET [DateAdded] = '2026-03-09T21:48:36.9931105+01:00'
WHERE [MenuGroupID] = 2;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932267+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932269+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 2;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932271+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 3;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932272+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 4;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932274+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 5;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932275+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 6;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932276+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 7;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932278+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 8;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932279+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 9;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932280+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 10;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T21:48:36.9932282+01:00', [MenuGroupId] = 1, [MenuId] = 14
WHERE [MenuGroupWiseMenuMappingId] = 11;
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuGroupWiseMenuMappingId', N'AddedBy', N'DateAdded', N'IsActive', N'IsMigrationData', N'MenuGroupId', N'MenuId') AND [object_id] = OBJECT_ID(N'[MenuGroupWiseMenuMapping]'))
    SET IDENTITY_INSERT [MenuGroupWiseMenuMapping] ON;
INSERT INTO [MenuGroupWiseMenuMapping] ([MenuGroupWiseMenuMappingId], [AddedBy], [DateAdded], [IsActive], [IsMigrationData], [MenuGroupId], [MenuId])
VALUES (12, 1, '2026-03-09T21:48:36.9932283+01:00', CAST(1 AS bit), CAST(1 AS bit), 1, 15),
(13, 1, '2026-03-09T21:48:36.9932285+01:00', CAST(1 AS bit), CAST(1 AS bit), 2, 10);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuGroupWiseMenuMappingId', N'AddedBy', N'DateAdded', N'IsActive', N'IsMigrationData', N'MenuGroupId', N'MenuId') AND [object_id] = OBJECT_ID(N'[MenuGroupWiseMenuMapping]'))
    SET IDENTITY_INSERT [MenuGroupWiseMenuMapping] OFF;
GO

UPDATE [SiteSettings] SET [DateAdded] = '2026-03-09T21:48:36.9932465+01:00'
WHERE [SiteSettingsId] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [UserRole] SET [DateAdded] = '2026-03-09T21:48:36.9931338+01:00'
WHERE [UserRoleId] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [UserRole] SET [DateAdded] = '2026-03-09T21:48:36.9931341+01:00'
WHERE [UserRoleId] = 2;
SELECT @@ROWCOUNT;

GO

UPDATE [Users] SET [DateAdded] = '2026-03-09T21:48:36.9931773+01:00'
WHERE [UserId] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [Users] SET [DateAdded] = '2026-03-09T21:48:36.9931778+01:00'
WHERE [UserId] = 2;
SELECT @@ROWCOUNT;

GO

CREATE UNIQUE INDEX [IX_CandidateAccounts_CandidateId] ON [CandidateAccounts] ([CandidateId]);
GO

CREATE UNIQUE INDEX [IX_CandidateAccounts_Email] ON [CandidateAccounts] ([Email]) WHERE [Email] IS NOT NULL;
GO

CREATE UNIQUE INDEX [IX_CandidateAccounts_PhoneNumber] ON [CandidateAccounts] ([PhoneNumber]);
GO

CREATE UNIQUE INDEX [IX_ExamCategories_Code] ON [ExamCategories] ([Code]);
GO

CREATE INDEX [IX_ExamQuestionOptions_ExamQuestionId] ON [ExamQuestionOptions] ([ExamQuestionId]);
GO

CREATE INDEX [IX_ExamQuestions_ExamId] ON [ExamQuestions] ([ExamId]);
GO

CREATE INDEX [IX_Exams_ExamCategoryId] ON [Exams] ([ExamCategoryId]);
GO




DROP INDEX [IX_CandidateAccounts_CandidateId] ON [CandidateAccounts];
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CandidateAccounts]') AND [c].[name] = N'CandidateId');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [CandidateAccounts] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [CandidateAccounts] ALTER COLUMN [CandidateId] int NULL;
GO

ALTER TABLE [CandidateAccounts] ADD [FirstName] nvarchar(100) NULL;
GO

ALTER TABLE [CandidateAccounts] ADD [LastName] nvarchar(100) NULL;
GO

UPDATE [Categories] SET [DateAdded] = '2026-03-09T22:51:11.8830274+01:00'
WHERE [CategoryId] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [Categories] SET [DateAdded] = '2026-03-09T22:51:11.8830278+01:00'
WHERE [CategoryId] = 2;
SELECT @@ROWCOUNT;

GO

UPDATE [Categories] SET [DateAdded] = '2026-03-09T22:51:11.8830279+01:00'
WHERE [CategoryId] = 3;
SELECT @@ROWCOUNT;

GO

UPDATE [Categories] SET [DateAdded] = '2026-03-09T22:51:11.8830280+01:00'
WHERE [CategoryId] = 4;
SELECT @@ROWCOUNT;

GO

UPDATE [Categories] SET [DateAdded] = '2026-03-09T22:51:11.8830282+01:00'
WHERE [CategoryId] = 5;
SELECT @@ROWCOUNT;

GO

UPDATE [Categories] SET [DateAdded] = '2026-03-09T22:51:11.8830283+01:00'
WHERE [CategoryId] = 6;
SELECT @@ROWCOUNT;

GO

UPDATE [Categories] SET [DateAdded] = '2026-03-09T22:51:11.8830284+01:00'
WHERE [CategoryId] = 7;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829407+01:00'
WHERE [MenuID] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829411+01:00'
WHERE [MenuID] = 2;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829412+01:00'
WHERE [MenuID] = 3;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829414+01:00'
WHERE [MenuID] = 4;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829416+01:00'
WHERE [MenuID] = 5;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829417+01:00'
WHERE [MenuID] = 6;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829419+01:00'
WHERE [MenuID] = 7;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829421+01:00'
WHERE [MenuID] = 8;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829423+01:00'
WHERE [MenuID] = 9;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829424+01:00'
WHERE [MenuID] = 10;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829426+01:00'
WHERE [MenuID] = 13;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829427+01:00'
WHERE [MenuID] = 14;
SELECT @@ROWCOUNT;

GO

UPDATE [Menu] SET [DateAdded] = '2026-03-09T22:51:11.8829429+01:00'
WHERE [MenuID] = 15;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroup] SET [DateAdded] = '2026-03-09T22:51:11.8828192+01:00'
WHERE [MenuGroupID] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroup] SET [DateAdded] = '2026-03-09T22:51:11.8828237+01:00'
WHERE [MenuGroupID] = 2;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829636+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829638+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 2;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829639+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 3;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829641+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 4;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829642+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 5;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829644+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 6;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829645+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 7;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829646+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 8;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829648+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 9;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829649+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 10;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829650+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 11;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829652+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 12;
SELECT @@ROWCOUNT;

GO

UPDATE [MenuGroupWiseMenuMapping] SET [DateAdded] = '2026-03-09T22:51:11.8829653+01:00'
WHERE [MenuGroupWiseMenuMappingId] = 13;
SELECT @@ROWCOUNT;

GO

UPDATE [SiteSettings] SET [DateAdded] = '2026-03-09T22:51:11.8829862+01:00'
WHERE [SiteSettingsId] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [UserRole] SET [DateAdded] = '2026-03-09T22:51:11.8828534+01:00'
WHERE [UserRoleId] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [UserRole] SET [DateAdded] = '2026-03-09T22:51:11.8828537+01:00'
WHERE [UserRoleId] = 2;
SELECT @@ROWCOUNT;

GO

UPDATE [Users] SET [DateAdded] = '2026-03-09T22:51:11.8829051+01:00'
WHERE [UserId] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [Users] SET [DateAdded] = '2026-03-09T22:51:11.8829057+01:00'
WHERE [UserId] = 2;
SELECT @@ROWCOUNT;

GO

CREATE UNIQUE INDEX [IX_CandidateAccounts_CandidateId] ON [CandidateAccounts] ([CandidateId]) WHERE [CandidateId] IS NOT NULL;
GO



SET NOEXEC OFF;
GO
