using AdminApi.Models;
using AdminApi.Models.Notification;
using Hangfire;
using Microsoft.EntityFrameworkCore;

namespace AdminApi.Services.Notifications
{
    /// <summary>
    /// Moves due rows from dbo.Notifications to the outside world. Runs every minute and right after DispatchSoon().
    /// Single API instance (IIS): the distributed lock below is enough to prevent double sends.
    /// </summary>
    public sealed class NotificationDispatchJob(AppDbContext db, SmtpEmailSender smtp, IBackgroundJobClient jobs,
                                               ILogger<NotificationDispatchJob> log)
    {
        public const string RecurringJobId = "notifications-dispatch";
        private const int BatchSize = 50;
        private static readonly TimeSpan[] Backoff =
            [TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(30), TimeSpan.FromHours(2), TimeSpan.FromHours(12)];

        [DisableConcurrentExecution(timeoutInSeconds: 60)]
        [AutomaticRetry(Attempts = 0)] // retries are per notification (Backoff), not per job run
        public async Task RunAsync(CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var batch = await db.Notifications
                .Where(n => (n.Status == NotificationStatus.Pending && n.NextAttemptAt <= now)
                         || (n.Status == NotificationStatus.Processing && n.LockedUntil < now)) // crashed mid-send
                .OrderBy(n => n.NextAttemptAt)
                .Take(BatchSize)
                .ToListAsync(ct);
            if (batch.Count == 0) return;

            // Claim the batch first, so a crash mid-send leaves rows that are retried after LockedUntil, not lost.
            foreach (var n in batch)
            {
                n.Status = NotificationStatus.Processing;
                n.LockedUntil = now.AddMinutes(5);
                n.AttemptCount++;
            }
            await db.SaveChangesAsync(ct);

            SmtpEmailSender.SmtpSession? session = null;
            Exception? connectError = null;
            try
            {
                foreach (var n in batch)
                {
                    try
                    {
                        if (n.Channel == NotificationChannel.Email)
                        {
                            if (session == null && connectError == null)
                            {
                                try { session = await smtp.ConnectAsync(await db.EmailSettings.AsNoTracking().FirstAsync(ct), ct); }
                                catch (Exception ex) when (ex is not OperationCanceledException) { connectError = ex; }
                            }
                            if (connectError != null) throw connectError;
                            await session!.SendAsync(n.ToAddress!, n.Subject, n.Body, ct);
                        }
                        n.Status = NotificationStatus.Sent;
                        n.SentAt = DateTime.UtcNow;
                        n.LastError = null;
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        log.LogWarning(ex, "Notification {Id} attempt {Attempt} failed", n.NotificationId, n.AttemptCount);
                        n.LastError = ex.Message.Length > 1000 ? ex.Message[..1000] : ex.Message;
                        if (n.AttemptCount > Backoff.Length) n.Status = NotificationStatus.Failed;
                        else { n.Status = NotificationStatus.Pending; n.NextAttemptAt = DateTime.UtcNow + Backoff[n.AttemptCount - 1]; }
                    }
                    n.LockedUntil = null;
                    await db.SaveChangesAsync(CancellationToken.None); // record the outcome even when shutting down
                }
            }
            finally
            {
                if (session != null) await session.DisposeAsync();
            }

            // More due rows than one batch: continue right away instead of waiting for the next minute.
            if (batch.Count == BatchSize)
                jobs.Enqueue<NotificationDispatchJob>(j => j.RunAsync(CancellationToken.None));
        }
    }
}
