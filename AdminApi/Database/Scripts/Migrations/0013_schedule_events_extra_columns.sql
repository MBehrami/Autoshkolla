IF COL_LENGTH('dbo.ScheduleEvents', 'Status') IS NULL
BEGIN
    ALTER TABLE [dbo].[ScheduleEvents] ADD [Status] NVARCHAR(20) NULL;
END
GO

IF COL_LENGTH('dbo.ScheduleEvents', 'AdditionalLessonId') IS NULL
BEGIN
    ALTER TABLE [dbo].[ScheduleEvents] ADD [AdditionalLessonId] INT NULL;
END
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'ScheduleEvents' AND COLUMN_NAME = 'CandidateId'
    AND IS_NULLABLE = 'NO'
)
BEGIN
    ALTER TABLE [dbo].[ScheduleEvents] ALTER COLUMN [CandidateId] INT NULL;
END
GO

