IF COL_LENGTH('dbo.AdditionalLessons', 'LinkedCandidateId') IS NULL
BEGIN
    ALTER TABLE [dbo].[AdditionalLessons] ADD [LinkedCandidateId] INT NULL;
END
GO

