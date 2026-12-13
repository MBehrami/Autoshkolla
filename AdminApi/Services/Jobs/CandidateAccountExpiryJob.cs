using AdminApi.Models;
using Hangfire;
using Microsoft.EntityFrameworkCore;

namespace AdminApi.Services.Jobs
{
    /// <summary>
    /// Nightly: deactivates ETestimi candidate accounts whose ValidTo has passed.
    /// Replaces the SQL Agent job; the logic stays in dbo.sp_DeactivateExpiredCandidateAccounts.
    /// </summary>
    public sealed class CandidateAccountExpiryJob(AppDbContext db, ILogger<CandidateAccountExpiryJob> log)
    {
        public const string RecurringJobId = "candidate-accounts-expire";

        [DisableConcurrentExecution(timeoutInSeconds: 60)]
        public async Task RunAsync(CancellationToken ct)
        {
            await db.Database.ExecuteSqlRawAsync("EXEC dbo.sp_DeactivateExpiredCandidateAccounts", ct);
            log.LogInformation("Expired candidate accounts deactivated."); // the procedure uses SET NOCOUNT ON, so no row count
        }
    }
}
