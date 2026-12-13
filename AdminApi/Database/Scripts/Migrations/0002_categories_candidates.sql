IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Categories] (
        [CategoryId] INT IDENTITY(1,1) NOT NULL,
        [CategoryName] NVARCHAR(10) NOT NULL,
        [Description] NVARCHAR(500) NULL,
        [IsActive] BIT NOT NULL,
        [AddedBy] INT NOT NULL,
        [DateAdded] DATETIME2 NOT NULL,
        [IsMigrationData] BIT NOT NULL DEFAULT 0,
        [LastUpdatedDate] DATETIME2 NULL,
        [LastUpdatedBy] INT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
    );
    INSERT INTO [dbo].[Categories] ([CategoryName],[Description],[IsActive],[AddedBy],[DateAdded],[IsMigrationData])
    VALUES (N'A1',NULL,1,1,GETUTCDATE(),1),(N'A2',NULL,1,1,GETUTCDATE(),1),(N'A',NULL,1,1,GETUTCDATE(),1),(N'B',NULL,1,1,GETUTCDATE(),1),(N'B+E',NULL,1,1,GETUTCDATE(),1),(N'C1',NULL,1,1,GETUTCDATE(),1),(N'C',NULL,1,1,GETUTCDATE(),1);
END
GO

IF OBJECT_ID(N'dbo.Candidates', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Candidates] (
        [CandidateId] INT IDENTITY(1,1) NOT NULL,
        [SerialNumber] NVARCHAR(4) NULL,
        [FirstName] NVARCHAR(100) NOT NULL,
        [ParentName] NVARCHAR(100) NULL,
        [LastName] NVARCHAR(100) NOT NULL,
        [DateOfBirth] NVARCHAR(20) NULL,
        [PersonalNumber] NVARCHAR(10) NULL,
        [PhoneNumber] NVARCHAR(50) NULL,
        [PlaceOfBirth] NVARCHAR(200) NULL,
        [Address] NVARCHAR(500) NULL,
        [CategoryId] INT NOT NULL,
        [InstructorId] INT NULL,
        [VehicleType] NVARCHAR(20) NULL,
        [PaymentMethod] NVARCHAR(20) NULL,
        [PracticalHours] INT NULL,
        [TotalServiceAmount] INT NOT NULL,
        [AddedBy] INT NOT NULL,
        [DateAdded] DATETIME2 NOT NULL,
        [IsMigrationData] BIT NOT NULL DEFAULT 0,
        [LastUpdatedDate] DATETIME2 NULL,
        [LastUpdatedBy] INT NULL,
        CONSTRAINT [PK_Candidates] PRIMARY KEY ([CandidateId]),
        CONSTRAINT [FK_Candidates_Categories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories]([CategoryId]),
        CONSTRAINT [FK_Candidates_Users] FOREIGN KEY ([InstructorId]) REFERENCES [dbo].[Users]([UserId])
    );
END
-- Make SerialNumber nullable for existing DBs
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'SerialNumber' AND IS_NULLABLE = 'NO')
BEGIN
    ALTER TABLE [dbo].[Candidates] ALTER COLUMN [SerialNumber] NVARCHAR(4) NULL;
END
-- Add new payment columns
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'DocWithdrawalAmount')
BEGIN
    ALTER TABLE [dbo].[Candidates] ADD [DocWithdrawalAmount] INT NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'DocWithdrawalDate')
BEGIN
    ALTER TABLE [dbo].[Candidates] ADD [DocWithdrawalDate] NVARCHAR(20) NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'DrivingPaymentAmount')
BEGIN
    ALTER TABLE [dbo].[Candidates] ADD [DrivingPaymentAmount] INT NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Candidates' AND COLUMN_NAME = 'DrivingPaymentDate')
BEGIN
    ALTER TABLE [dbo].[Candidates] ADD [DrivingPaymentDate] NVARCHAR(20) NULL;
END
GO

IF OBJECT_ID(N'dbo.CandidateInstallments', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CandidateInstallments] (
        [InstallmentId] INT IDENTITY(1,1) NOT NULL,
        [CandidateId] INT NOT NULL,
        [InstallmentNumber] INT NOT NULL,
        [Amount] INT NOT NULL,
        [InstallmentDate] NVARCHAR(20) NULL,
        [AddedBy] INT NOT NULL,
        [DateAdded] DATETIME2 NOT NULL,
        [LastUpdatedDate] DATETIME2 NULL,
        [LastUpdatedBy] INT NULL,
        CONSTRAINT [PK_CandidateInstallments] PRIMARY KEY ([InstallmentId]),
        CONSTRAINT [FK_CandidateInstallments_Candidates] FOREIGN KEY ([CandidateId]) REFERENCES [dbo].[Candidates]([CandidateId])
    );
END
GO

