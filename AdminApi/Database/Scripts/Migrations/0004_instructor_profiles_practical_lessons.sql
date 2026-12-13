IF OBJECT_ID(N'dbo.InstructorProfiles', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InstructorProfiles] (
        [InstructorProfileId] INT IDENTITY(1,1) NOT NULL,
        [UserId] INT NOT NULL,
        [FirstName] NVARCHAR(100) NULL,
        [ParentName] NVARCHAR(100) NULL,
        [LastName] NVARCHAR(100) NULL,
        [PersonalNumber] NVARCHAR(10) NULL,
        [ScheduleType] NVARCHAR(20) NULL,
        [LicenseNumber] NVARCHAR(50) NULL,
        [LicenseValidityDate] NVARCHAR(20) NULL,
        [LicensePhotoPath] NVARCHAR(500) NULL,
        [DateAdded] DATETIME2 NOT NULL,
        [LastUpdatedDate] DATETIME2 NULL,
        [LastUpdatedBy] INT NULL,
        CONSTRAINT [PK_InstructorProfiles] PRIMARY KEY ([InstructorProfileId]),
        CONSTRAINT [FK_InstructorProfiles_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([UserId])
    );
END
GO

IF OBJECT_ID(N'dbo.PracticalLessons', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PracticalLessons] (
        [PracticalLessonId] INT IDENTITY(1,1) NOT NULL,
        [CandidateId] INT NOT NULL,
        [InstructorUserId] INT NOT NULL,
        [LessonDate] NVARCHAR(20) NOT NULL,
        [Time] NVARCHAR(10) NOT NULL,
        [EndTime] NVARCHAR(10) NULL,
        [Vehicle] NVARCHAR(100) NULL,
        [DateAdded] DATETIME2 NOT NULL,
        CONSTRAINT [PK_PracticalLessons] PRIMARY KEY ([PracticalLessonId]),
        CONSTRAINT [FK_PracticalLessons_Candidates] FOREIGN KEY ([CandidateId]) REFERENCES [dbo].[Candidates]([CandidateId]),
        CONSTRAINT [FK_PracticalLessons_Users] FOREIGN KEY ([InstructorUserId]) REFERENCES [dbo].[Users]([UserId])
    );
END
-- Add EndTime column if it doesn't exist (for DBs created before this change)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'PracticalLessons' AND COLUMN_NAME = 'EndTime')
BEGIN
    ALTER TABLE [dbo].[PracticalLessons] ADD [EndTime] NVARCHAR(10) NULL;
END
GO

