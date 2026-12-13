IF OBJECT_ID(N'dbo.Vehicles', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Vehicles] (
        [VehicleId] INT IDENTITY(1,1) NOT NULL,
        [PlateNumber] NVARCHAR(20) NOT NULL,
        [ChassisNumber] NVARCHAR(50) NULL,
        [Color] NVARCHAR(30) NULL,
        [Type] NVARCHAR(50) NULL,
        [Brand] NVARCHAR(50) NULL,
        [RegistrationDate] NVARCHAR(20) NULL,
        [ExpiryDate] NVARCHAR(20) NULL,
        [CertificateNumber] NVARCHAR(50) NULL,
        [AddedBy] INT NOT NULL,
        [DateAdded] DATETIME2 NOT NULL,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [IsMigrationData] BIT NOT NULL DEFAULT 0,
        [LastUpdatedDate] DATETIME2 NULL,
        [LastUpdatedBy] INT NULL,
        CONSTRAINT [PK_Vehicles] PRIMARY KEY ([VehicleId])
    );
END
-- Add IsActive column if missing (for existing DBs)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Vehicles' AND COLUMN_NAME = 'IsActive')
BEGIN
    ALTER TABLE [dbo].[Vehicles] ADD [IsActive] BIT NOT NULL DEFAULT 1;
END

IF OBJECT_ID(N'dbo.VehicleFuels', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[VehicleFuels] (
        [VehicleFuelId] INT IDENTITY(1,1) NOT NULL,
        [FillDate] NVARCHAR(20) NOT NULL,
        [VehicleId] INT NOT NULL,
        [FuelAmount] DECIMAL(18,2) NOT NULL,
        [FuelType] NVARCHAR(20) NOT NULL,
        [StaffUserId] INT NOT NULL,
        [AddedBy] INT NOT NULL,
        [DateAdded] DATETIME2 NOT NULL,
        CONSTRAINT [PK_VehicleFuels] PRIMARY KEY ([VehicleFuelId]),
        CONSTRAINT [FK_VehicleFuels_Vehicles] FOREIGN KEY ([VehicleId]) REFERENCES [dbo].[Vehicles]([VehicleId]),
        CONSTRAINT [FK_VehicleFuels_Users] FOREIGN KEY ([StaffUserId]) REFERENCES [dbo].[Users]([UserId])
    );
END

IF OBJECT_ID(N'dbo.VehicleServices', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[VehicleServices] (
        [VehicleServiceId] INT IDENTITY(1,1) NOT NULL,
        [VehicleId] INT NOT NULL,
        [ServiceCompany] NVARCHAR(200) NULL,
        [ServiceDate] NVARCHAR(20) NULL,
        [Cost] DECIMAL(18,2) NULL,
        [Description] NVARCHAR(1000) NULL,
        [StaffUserId] INT NULL,
        [DailyReportEntryId] INT NULL,
        [AddedBy] INT NOT NULL,
        [DateAdded] DATETIME2 NOT NULL,
        CONSTRAINT [PK_VehicleServices] PRIMARY KEY ([VehicleServiceId]),
        CONSTRAINT [FK_VehicleServices_Vehicles] FOREIGN KEY ([VehicleId]) REFERENCES [dbo].[Vehicles]([VehicleId])
    );
END
ELSE
BEGIN
    IF COL_LENGTH('dbo.VehicleServices', 'ServiceCompany') IS NULL
        ALTER TABLE [dbo].[VehicleServices] ADD [ServiceCompany] NVARCHAR(200) NULL;
    IF COL_LENGTH('dbo.VehicleServices', 'StaffUserId') IS NULL
        ALTER TABLE [dbo].[VehicleServices] ADD [StaffUserId] INT NULL;
    IF COL_LENGTH('dbo.VehicleServices', 'DailyReportEntryId') IS NULL
        ALTER TABLE [dbo].[VehicleServices] ADD [DailyReportEntryId] INT NULL;
END
GO

