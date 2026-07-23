using Fapanese.Data;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/submissions")]
    public class MaterialSubmissionApiController : ControllerBase
    {
        private readonly ApplicationDbContext _ctx;

        public MaterialSubmissionApiController(ApplicationDbContext ctx)
        {
            _ctx = ctx;
        }

        [HttpGet("class/{classId:long}")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> GetByClass(long classId)
        {
            var submissions = await _ctx.MaterialSubmissions
                .Include(ms => ms.Student).ThenInclude(s => s.User)
                .Include(ms => ms.Material)
                .Where(ms => ms.ClassCourseId == classId)
                .OrderByDescending(ms => ms.SubmittedAt)
                .ThenByDescending(ms => ms.Id)
                .ToListAsync();
            var items = submissions.Select(ToResponse).ToList();

            return Ok(ApiResponse<List<MaterialSubmissionResponse>>.Success(items));
        }

        [HttpGet("class/{classId:long}/material/{materialId:long}")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> GetByClassAndMaterial(long classId, long materialId)
        {
            var submissions = await _ctx.MaterialSubmissions
                .Include(ms => ms.Student).ThenInclude(s => s.User)
                .Include(ms => ms.Material)
                .Where(ms => ms.ClassCourseId == classId && ms.MaterialId == materialId)
                .OrderByDescending(ms => ms.SubmittedAt)
                .ThenByDescending(ms => ms.Id)
                .ToListAsync();
            var items = submissions.Select(ToResponse).ToList();

            return Ok(ApiResponse<List<MaterialSubmissionResponse>>.Success(items));
        }

        [HttpGet("{id:long}")]
        [Authorize]
        public async Task<IActionResult> GetById(long id)
        {
            var submission = await _ctx.MaterialSubmissions
                .Include(ms => ms.Student).ThenInclude(s => s.User)
                .Include(ms => ms.Material)
                .FirstOrDefaultAsync(ms => ms.Id == id);

            if (submission == null)
            {
                return NotFound(ApiResponse<object>.Error(404, "Submission not found"));
            }

            return Ok(ApiResponse<MaterialSubmissionResponse>.Success(ToResponse(submission)));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Submit([FromBody] SubmitMaterialRequest req)
        {
            try
            {
                var userIdStr = User.FindFirst("userId")?.Value
                    ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!Guid.TryParse(userIdStr, out var studentId))
                {
                    return Unauthorized(ApiResponse<object>.Error(401, "Cannot identify current student"));
                }

                var materialId = req.MaterialId != 0 ? req.MaterialId : req.ClassMaterialId;
                if (materialId == 0 || req.ClassCourseId == 0)
                {
                    return BadRequest(ApiResponse<object>.Error(400, "MaterialId and ClassCourseId are required"));
                }

                if (string.IsNullOrWhiteSpace(req.SubmissionText)
                    && string.IsNullOrWhiteSpace(req.FileUrl)
                    && string.IsNullOrWhiteSpace(req.SubmissionLink))
                {
                    return BadRequest(ApiResponse<object>.Error(400, "Submission content is required"));
                }

                var material = await _ctx.Materials.FirstOrDefaultAsync(m => m.Id == materialId);
                if (material == null)
                {
                    return NotFound(ApiResponse<object>.Error(404, "Material not found"));
                }

                if (material.Type != MaterialType.ASSIGNMENT)
                {
                    return BadRequest(ApiResponse<object>.Error(400, "Only assignment materials can be submitted"));
                }

                var materialAssigned = await _ctx.ClassMaterials.AnyAsync(cm =>
                    cm.ClassCourseId == req.ClassCourseId && cm.MaterialId == materialId);

                if (!materialAssigned)
                {
                    return BadRequest(ApiResponse<object>.Error(400, "Material is not assigned to this class"));
                }

                var enrolled = await _ctx.StudentClasses.AnyAsync(sc =>
                    sc.StudentId == studentId && sc.ClassCourseId == req.ClassCourseId);

                if (!enrolled)
                {
                    return StatusCode(403, ApiResponse<object>.Error(403, "Student is not enrolled in this class"));
                }

                var submission = await _ctx.MaterialSubmissions
                    .Include(ms => ms.Student).ThenInclude(s => s.User)
                    .Include(ms => ms.Material)
                    .FirstOrDefaultAsync(ms =>
                        ms.StudentId == studentId
                        && ms.MaterialId == materialId
                        && ms.ClassCourseId == req.ClassCourseId);

                if (submission == null)
                {
                    submission = new MaterialSubmission
                    {
                        StudentId = studentId,
                        MaterialId = materialId,
                        ClassCourseId = req.ClassCourseId
                    };
                    _ctx.MaterialSubmissions.Add(submission);
                }

                submission.FileUrl = req.FileUrl;
                submission.FileType = req.FileType;
                submission.SubmissionText = req.SubmissionText;
                submission.SubmissionLink = req.SubmissionLink;
                submission.SubmittedAt = DateTime.UtcNow;
                submission.Status = SubmissionStatus.SUBMITTED;

                await _ctx.SaveChangesAsync();

                await _ctx.Entry(submission).Reference(ms => ms.Student).LoadAsync();
                await _ctx.Entry(submission.Student).Reference(s => s.User).LoadAsync();
                await _ctx.Entry(submission).Reference(ms => ms.Material).LoadAsync();

                return Ok(ApiResponse<MaterialSubmissionResponse>.Success(
                    ToResponse(submission),
                    "Submission saved successfully"));
            }
            catch (Exception ex)
            {
                var message = ex.InnerException?.Message ?? ex.Message;
                return StatusCode(500, ApiResponse<object>.Error(500, "Submit failed: " + message));
            }
        }

        [HttpPut("{id:long}/grade")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Grade(long id, [FromBody] GradeSubmissionRequest req)
        {
            var submission = await _ctx.MaterialSubmissions.FindAsync(id);
            if (submission == null)
            {
                return NotFound(ApiResponse<object>.Error(404, "Submission not found"));
            }

            submission.Score = req.Score;
            submission.Feedback = req.Feedback;
            submission.Status = SubmissionStatus.GRADED;

            await _ctx.SaveChangesAsync();
            return Ok(ApiResponse<object>.Success(null, "Grade saved successfully"));
        }

        [HttpGet("my/{studentId:guid}")]
        [Authorize]
        public async Task<IActionResult> GetByStudent(Guid studentId)
        {
            var currentUserIdStr = User.FindFirst("userId")?.Value
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentRoleNames = User.FindAll(ClaimTypes.Role)
                .Select(c => c.Value.ToUpperInvariant())
                .ToHashSet();

            if (Guid.TryParse(currentUserIdStr, out var currentUserId)
                && currentUserId != studentId
                && !currentRoleNames.Contains("ROLE_ADMIN")
                && !currentRoleNames.Contains("ROLE_LECTURER"))
            {
                return StatusCode(403, ApiResponse<object>.Error(403, "Cannot view another student's submissions"));
            }

            var submissions = await _ctx.MaterialSubmissions
                .Include(ms => ms.Material)
                .Where(ms => ms.StudentId == studentId)
                .OrderByDescending(ms => ms.SubmittedAt)
                .ToListAsync();
            var items = submissions.Select(ToResponse).ToList();

            return Ok(ApiResponse<List<MaterialSubmissionResponse>>.Success(items));
        }

        private static MaterialSubmissionResponse ToResponse(MaterialSubmission submission)
        {
            return new MaterialSubmissionResponse
            {
                Id = submission.Id,
                StudentId = submission.StudentId,
                StudentName = submission.Student == null
                    ? null
                    : $"{submission.Student.FirstName} {submission.Student.LastName}".Trim(),
                MaterialId = submission.MaterialId,
                MaterialTitle = submission.Material == null ? null : submission.Material.Title,
                ClassCourseId = submission.ClassCourseId,
                SubmittedAt = submission.SubmittedAt,
                FileUrl = submission.FileUrl,
                FileType = submission.FileType,
                SubmissionText = submission.SubmissionText,
                SubmissionLink = submission.SubmissionLink,
                Score = submission.Score,
                Feedback = submission.Feedback,
                Status = submission.Status.ToString()
            };
        }
    }

    public class SubmitMaterialRequest
    {
        public Guid StudentId { get; set; }
        public long MaterialId { get; set; }
        public long ClassMaterialId { get; set; }
        public long ClassCourseId { get; set; }
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
        public string? SubmissionText { get; set; }
        public string? SubmissionLink { get; set; }
    }

    public class GradeSubmissionRequest
    {
        public double Score { get; set; }
        public string? Feedback { get; set; }
    }
}
