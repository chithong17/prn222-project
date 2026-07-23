using Fapanese.Data;
using Fapanese.Models.DTOs.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Authorize]
    [Route("api/notifications")]
    public class NotificationApiController : ControllerBase
    {
        private readonly ApplicationDbContext _ctx;
        public NotificationApiController(ApplicationDbContext ctx) => _ctx = ctx;

        [HttpGet]
        public async Task<IActionResult> GetMine()
        {
            var userId = GetUserId();
            if (userId == null)
                return BadRequest(ApiResponse<object>.Error(400, "Khong xac dinh duoc nguoi dung"));

            await CleanupStaleClassNotificationsAsync(userId.Value);

            var items = await _ctx.Notifications
                .Where(n => n.UserId == userId.Value)
                .OrderByDescending(n => n.CreatedAt)
                .Take(30)
                .Select(n => new NotificationResponse
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    Link = n.Link,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();

            return Ok(ApiResponse<List<NotificationResponse>>.Success(items));
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult> UnreadCount()
        {
            var userId = GetUserId();
            if (userId == null)
                return BadRequest(ApiResponse<object>.Error(400, "Khong xac dinh duoc nguoi dung"));

            await CleanupStaleClassNotificationsAsync(userId.Value);

            var count = await _ctx.Notifications.CountAsync(n => n.UserId == userId.Value && !n.IsRead);
            return Ok(ApiResponse<int>.Success(count));
        }

        [HttpPut("{id:long}/read")]
        public async Task<IActionResult> MarkRead(long id)
        {
            var userId = GetUserId();
            if (userId == null)
                return BadRequest(ApiResponse<object>.Error(400, "Khong xac dinh duoc nguoi dung"));

            var notification = await _ctx.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId.Value);
            if (notification == null)
                return NotFound(ApiResponse<object>.Error(404, "Khong tim thay thong bao"));

            notification.IsRead = true;
            await _ctx.SaveChangesAsync();
            return Ok(ApiResponse<object>.Success(null));
        }

        private Guid? GetUserId()
        {
            var userIdStr = User.FindFirst("userId")?.Value;
            return Guid.TryParse(userIdStr, out var userId) ? userId : null;
        }

        private async Task CleanupStaleClassNotificationsAsync(Guid userId)
        {
            var classNotifications = await _ctx.Notifications
                .Where(n => n.UserId == userId
                    && n.Link != null
                    && n.Link.StartsWith("/class/detail/"))
                .ToListAsync();

            if (classNotifications.Count == 0) return;

            var classIds = classNotifications
                .Select(n => TryGetClassId(n.Link, out var classId) ? classId : (long?)null)
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .Distinct()
                .ToList();

            if (classIds.Count == 0) return;

            var existingClassIds = await _ctx.ClassCourses
                .Where(c => classIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync();

            var existingSet = existingClassIds.ToHashSet();
            var staleNotifications = classNotifications
                .Where(n => TryGetClassId(n.Link, out var classId) && !existingSet.Contains(classId))
                .ToList();

            if (staleNotifications.Count == 0) return;

            _ctx.Notifications.RemoveRange(staleNotifications);
            await _ctx.SaveChangesAsync();
        }

        private static bool TryGetClassId(string? link, out long classId)
        {
            classId = 0;
            const string prefix = "/class/detail/";
            if (string.IsNullOrWhiteSpace(link) || !link.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return false;

            var value = link[prefix.Length..].Split('?', '#')[0];
            return long.TryParse(value, out classId);
        }
    }
}
