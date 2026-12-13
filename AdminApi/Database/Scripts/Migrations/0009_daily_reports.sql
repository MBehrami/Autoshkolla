IF OBJECT_ID(N'dbo.DailyReportEntries', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DailyReportEntries] (
        [DailyReportEntryId] INT IDENTITY(1,1) NOT NULL,
        [EntryDate] NVARCHAR(20) NOT NULL,
        [EntryType] NVARCHAR(20) NOT NULL,
        [SerialNumber] INT NOT NULL,
        [FullName] NVARCHAR(200) NOT NULL,
        [Amount] DECIMAL(18,2) NOT NULL,
        [Description] NVARCHAR(500) NOT NULL,
        [SourceType] NVARCHAR(50) NULL,
        [SourceId] INT NULL,
        [ReversalOfEntryId] INT NULL,
        [AddedBy] INT NOT NULL,
        [DateAdded] DATETIME2 NOT NULL,
        CONSTRAINT [PK_DailyReportEntries] PRIMARY KEY ([DailyReportEntryId])
    );
END

IF OBJECT_ID(N'dbo.DailyReportStatuses', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DailyReportStatuses] (
        [DailyReportStatusId] INT IDENTITY(1,1) NOT NULL,
        [ReportDate] NVARCHAR(20) NOT NULL,
        [Status] NVARCHAR(10) NOT NULL DEFAULT 'Open',
        [ClosedBy] INT NULL,
        [ClosedAt] DATETIME2 NULL,
        CONSTRAINT [PK_DailyReportStatuses] PRIMARY KEY ([DailyReportStatusId])
    );
END
GO

