using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Api
{
    [ApiController]
    [Route("api/students")]
    public class StudentApiController : ControllerBase
    {
        private readonly IStudentService _svc;
        public StudentApiController(IStudentService svc) => _svc = svc;

        [HttpGet]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _svc.GetAllStudentsAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _svc.GetStudentByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Create([FromBody] CreateStudentRequest request)
        {
            var result = await _svc.CreateStudentAsync(request);
            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStudentRequest request)
        {
            var result = await _svc.UpdateStudentAsync(id, request);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _svc.DeleteStudentAsync(id);
            return Ok(result);
        }

        [HttpGet("{id:guid}/classes")]
        [Authorize]
        public async Task<IActionResult> GetClasses(Guid id)
        {
            var result = await _svc.GetClassesByStudentAsync(id);
            return Ok(result);
        }

        [HttpPost("{id:guid}/classes/{classId:long}")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> Enroll(Guid id, long classId)
        {
            var result = await _svc.EnrollStudentInClassAsync(id, classId);
            return Ok(result);
        }

        [HttpDelete("{id:guid}/classes/{classId:long}")]
        [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
        public async Task<IActionResult> RemoveFromClass(Guid id, long classId)
        {
            var result = await _svc.RemoveStudentFromClassAsync(id, classId);
            return Ok(result);
        }

        [HttpGet("{id:guid}/statistics")]
        [Authorize]
        public async Task<IActionResult> Statistics(Guid id)
        {
            var result = await _svc.GetStudentStatisticsAsync(id);
            return Ok(result);
        }

        [HttpGet("{id:guid}/submissions")]
        [Authorize]
        public async Task<IActionResult> Submissions(Guid id)
        {
            var result = await _svc.GetStudentSubmissionsAsync(id);
            return Ok(result);
        }
    }
}
