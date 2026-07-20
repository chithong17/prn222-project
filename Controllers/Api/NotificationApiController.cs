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
            if (userId == null) return BadRequest(ApiResponse<object>.Error(400, "Không xác định được người dùng"));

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
            if (userId == null) return BadRequest(ApiResponse<object>.Error(400, "Không xác định được người dùng"));

            var count = await _ctx.Notifications.CountAsync(n => n.UserId == userId.Value && !n.IsRead);
            return Ok(ApiResponse<int>.Success(count));
        }

        [HttpPut("{id:long}/read")]
        public async Task<IActionResult> MarkRead(long id)
        {
            var userId = GetUserId();
            if (userId == null) return BadRequest(ApiResponse<object>.Error(400, "Không xác định được người dùng"));

            var notification = await _ctx.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId.Value);
            if (notification == null) return NotFound(ApiResponse<object>.Error(404, "Không tìm thấy thông báo"));

            notification.IsRead = true;
            await _ctx.SaveChangesAsync();
            return Ok(ApiResponse<object>.Success(null));
        }

        private Guid? GetUserId()
        {
            var userIdStr = User.FindFirst("userId")?.Value;
            return Guid.TryParse(userIdStr, out var userId) ? userId : null;
        }
    }
}
