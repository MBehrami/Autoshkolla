-- Guarded: databases that ran the old startup SQL from the main branch may already have these columns and the index.
IF COL_LENGTH('dbo.Candidates', 'RegistrationDate') IS NULL
    ALTER TABLE dbo.Candidates ADD RegistrationDate NVARCHAR(20) NULL;
IF COL_LENGTH('dbo.Candidates', 'AvailableSchedule') IS NULL
    ALTER TABLE dbo.Candidates ADD AvailableSchedule NVARCHAR(MAX) NULL;
IF COL_LENGTH('dbo.Vehicles', 'Transmission') IS NULL
    ALTER TABLE dbo.Vehicles ADD Transmission NVARCHAR(20) NULL;
IF COL_LENGTH('dbo.Vehicles', 'SixMonthDate') IS NULL
    ALTER TABLE dbo.Vehicles ADD SixMonthDate NVARCHAR(20) NULL;
GO

-- Style 104 = dd.MM.yyyy
UPDATE dbo.Candidates SET RegistrationDate = CONVERT(NVARCHAR(10), DateAdded, 104)
WHERE RegistrationDate IS NULL OR RegistrationDate = N'';

UPDATE dbo.Vehicles
SET SixMonthDate = CONVERT(NVARCHAR(10), DATEADD(MONTH, 6, TRY_CONVERT(DATE, RegistrationDate, 104)), 104)
WHERE (SixMonthDate IS NULL OR SixMonthDate = N'') AND TRY_CONVERT(DATE, RegistrationDate, 104) IS NOT NULL;
GO

-- PersonalNumber is unique per category. Existing duplicates must be fixed by hand, so stop with a clear message.
IF EXISTS (SELECT 1 FROM dbo.Candidates WHERE PersonalNumber <> N'' GROUP BY PersonalNumber, CategoryId HAVING COUNT(*) > 1)
    THROW 50019, N'Candidates has duplicate PersonalNumber + CategoryId rows. Fix them, then run db migrate again.', 1;

-- Drop any old unique index or constraint on PersonalNumber alone; it would block a second category.
DECLARE @sql NVARCHAR(MAX) = N'';
SELECT @sql += CASE WHEN i.is_unique_constraint = 1
        THEN N'ALTER TABLE dbo.Candidates DROP CONSTRAINT ' + QUOTENAME(i.name) + N';'
        ELSE N'DROP INDEX ' + QUOTENAME(i.name) + N' ON dbo.Candidates;' END
FROM sys.indexes i
WHERE i.object_id = OBJECT_ID(N'dbo.Candidates') AND i.is_unique = 1 AND i.is_primary_key = 0
  AND EXISTS (SELECT 1 FROM sys.index_columns ic WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
              AND ic.is_included_column = 0 AND COL_NAME(ic.object_id, ic.column_id) = N'PersonalNumber')
  AND (SELECT COUNT(*) FROM sys.index_columns ic WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
       AND ic.is_included_column = 0) = 1;
EXEC sp_executesql @sql;

DROP INDEX IF EXISTS UX_Candidates_PersonalNumber_CategoryId ON dbo.Candidates;
CREATE UNIQUE INDEX UX_Candidates_PersonalNumber_CategoryId
    ON dbo.Candidates (PersonalNumber, CategoryId)
    WHERE PersonalNumber IS NOT NULL AND PersonalNumber <> N'';
GO
