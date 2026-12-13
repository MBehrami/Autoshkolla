-- Re-applied on every `db migrate` (RunAlways), so it must stay re-runnable.
-- Deactivates CandidateAccounts whose ValidTo date has passed.
CREATE OR ALTER PROCEDURE dbo.sp_DeactivateExpiredCandidateAccounts
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.CandidateAccounts
    SET IsActive = 0
    WHERE IsActive = 1
      AND ValidTo < CAST(GETDATE() AS DATE);

    SELECT @@ROWCOUNT AS DeactivatedAccountCount;
END;
GO
