IF COL_LENGTH('dbo.PracticalLessons', 'AdditionalLessonId') IS NULL
BEGIN
    ALTER TABLE [dbo].[PracticalLessons] ADD [AdditionalLessonId] INT NULL;
END
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'PracticalLessons' AND COLUMN_NAME = 'CandidateId'
    AND IS_NULLABLE = 'NO'
)
BEGIN
    ALTER TABLE [dbo].[PracticalLessons] ALTER COLUMN [CandidateId] INT NULL;
END
GO

IF COL_LENGTH('dbo.PracticalLessons', 'Status') IS NULL
BEGIN
    ALTER TABLE [dbo].[PracticalLessons] ADD [Status] NVARCHAR(20) NULL;
END
IF COL_LENGTH('dbo.PracticalLessons', 'CancellationReason') IS NULL
BEGIN
    ALTER TABLE [dbo].[PracticalLessons] ADD [CancellationReason] NVARCHAR(500) NULL;
END
IF COL_LENGTH('dbo.PracticalLessons', 'CancelledDate') IS NULL
BEGIN
    ALTER TABLE [dbo].[PracticalLessons] ADD [CancelledDate] DATETIME2 NULL;
END
GO

