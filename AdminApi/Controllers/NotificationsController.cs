using AdminApi.Models;
using AdminApi.Models.Notification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminApi.Controllers
{
    /// <summary>In-app inbox of the signed-in staff user. The user id always comes from the token.</summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize]
    public class NotificationsController(AppDbContext db) : ControllerBase
    {
        private int CurrentUserId => int.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : 0;

        private IQueryable<Notification> Inbox => db.Notifications.Where(n =>
            n.RecipientUserId == CurrentUserId && n.Channel == NotificationChannel.InApp && n.Status == NotificationStatus.Sent);

        [HttpGet]
        public async Task<ActionResult> Mine(int take = 20) =>
            Ok(await Inbox.AsNoTracking().OrderByDescending(n => n.CreatedAt).Take(Math.Clamp(take, 1, 100))
                .Select(n => new { n.NotificationId, n.Subject, n.Body, n.CreatedAt, n.ReadAt })
                .ToListAsync());

        [HttpGet]
        public async Task<ActionResult> UnreadCount() => Ok(await Inbox.CountAsync(n => n.ReadAt == null));

        [HttpPost("{id:long}")]
        public async Task<ActionResult> MarkRead(long id)
        {
            await Inbox.Where(n => n.NotificationId == id && n.ReadAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.ReadAt, DateTime.UtcNow));
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult> MarkAllRead()
        {
            await Inbox.Where(n => n.ReadAt == null).ExecuteUpdateAsync(s => s.SetProperty(n => n.ReadAt, DateTime.UtcNow));
            return NoContent();
        }
    }
}
