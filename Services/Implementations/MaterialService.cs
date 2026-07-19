using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Fapanese.Services.Implementations
{
    public class MaterialService : IMaterialService
    {
        private readonly ApplicationDbContext _ctx;
        public MaterialService(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<List<MaterialResponse>> GetByLecturerIdAsync(Guid lecturerId)
        {
            var items = await _ctx.Materials
                .Where(m => m.LecturerId == lecturerId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
            return items.Select(m => Map(m, null)).ToList();
        }
        public async Task<MaterialResponse?> GetByIdAsync(long id)
        {
            var m = await _ctx.Materials.Include(x => x.Lecturer).FirstOrDefaultAsync(x => x.Id == id);
            return m == null ? null : Map(m, m.Lecturer);
        }
        public async Task<MaterialResponse> CreateAsync(MaterialRequest request)
        {
            var m = new Material
            {
                Title = request.Title,
                Description = request.Description,
                FileUrl = request.FileUrl,
                FileType = request.FileType,
                FileSize = request.FileSize,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Type = ParseMaterialType(request.Type),
                LecturerId = request.LecturerId
            };
            _ctx.Materials.Add(m);
            await _ctx.SaveChangesAsync();
            return Map(m, null);
        }
        public async Task<MaterialResponse> UpdateAsync(long id, MaterialRequest request)
        {
            var m = await _ctx.Materials.FindAsync(id) ?? throw new KeyNotFoundException();
            m.Title = request.Title;
            m.Description = request.Description;
            m.FileUrl = request.FileUrl;
            m.FileType = request.FileType;
            m.FileSize = request.FileSize;
            m.Type = ParseMaterialType(request.Type);
            m.UpdatedAt = DateTime.UtcNow;
            await _ctx.SaveChangesAsync();
            return Map(m, null);
        }
        public async Task DeleteAsync(long id)
        {
            var m = await _ctx.Materials.FindAsync(id) ?? throw new KeyNotFoundException();
            _ctx.Materials.Remove(m);
            await _ctx.SaveChangesAsync();
        }
        public async Task<List<ClassMaterialResponse>> GetByClassCourseIdAsync(long classCourseId, Guid? studentId)
        {
            var cms = await _ctx.ClassMaterials
                .Include(cm => cm.Material)
                .Where(cm => cm.ClassCourseId == classCourseId)
                .ToListAsync();
            var result = new List<ClassMaterialResponse>();
            foreach (var cm in cms)
            {
                bool submitted = studentId.HasValue && await _ctx.MaterialSubmissions.AnyAsync(
                    ms => ms.MaterialId == cm.MaterialId
                       && ms.StudentId == studentId.Value
                       && ms.ClassCourseId == classCourseId);
                result.Add(new ClassMaterialResponse
                {
                    ClassCourseId = cm.ClassCourseId,
                    MaterialId = cm.MaterialId,
                    MaterialTitle = cm.Material.Title,
                    MaterialType = cm.Material.Type.ToString(),
                    FileUrl = cm.Material.FileUrl,
                    FileType = cm.Material.FileType,
                    FileSize = cm.Material.FileSize,
                    AssignedAt = cm.AssignedAt,
                    Deadline = cm.Deadline,
                    IsSubmitted = submitted
                });
            }
            return result;
        }
        public async Task AssignToClassAsync(long classCourseId, long materialId, DateTime? deadline)
        {
            if (!await _ctx.Materials.AnyAsync(m => m.Id == materialId))
                throw new KeyNotFoundException();

            if (await _ctx.ClassMaterials.AnyAsync(cm => cm.ClassCourseId == classCourseId && cm.MaterialId == materialId))
                return;

            _ctx.ClassMaterials.Add(new ClassMaterial
            {
                ClassCourseId = classCourseId,
                MaterialId = materialId,
                AssignedAt = DateTime.UtcNow,
                Deadline = deadline
            });
            await _ctx.SaveChangesAsync();
        }
        public async Task UnassignFromClassAsync(long classCourseId, long materialId)
        {
            var cm = await _ctx.ClassMaterials
                .FirstOrDefaultAsync(x => x.ClassCourseId == classCourseId && x.MaterialId == materialId);
            if (cm != null) { _ctx.ClassMaterials.Remove(cm); await _ctx.SaveChangesAsync(); }
        }
        public async Task<List<MaterialResponse>> GetAvailableForClassAsync(long classCourseId)
        {
            var assignedIds = await _ctx.ClassMaterials
                .Where(cm => cm.ClassCourseId == classCourseId)
                .Select(cm => cm.MaterialId)
                .ToListAsync();
            var classCourse = await _ctx.ClassCourses.FindAsync(classCourseId) ?? throw new KeyNotFoundException();
            var items = await _ctx.Materials
                .Where(m => m.LecturerId == classCourse.LecturerId
                    && !assignedIds.Contains(m.Id))
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
            return items.Select(m => Map(m, null)).ToList();
        }
        private MaterialResponse Map(Material m, Lecturer? lecturer) => new()
        {
            Id = m.Id,
            Title = m.Title,
            Description = m.Description,
            FileUrl = m.FileUrl,
            FileType = m.FileType,
            FileSize = m.FileSize,
            CreatedAt = m.CreatedAt,
            Type = m.Type.ToString(),
            LecturerId = m.LecturerId,
            LecturerName = lecturer != null ? $"{lecturer.FirstName} {lecturer.LastName}" : null
        };

        private static MaterialType ParseMaterialType(string? value)
        {
            var normalized = (value ?? string.Empty).Trim();
            if (normalized == "1") return MaterialType.RESOURCE;
            if (normalized == "2") return MaterialType.ASSIGNMENT;
            if (normalized.Equals("EXERCISE", StringComparison.OrdinalIgnoreCase)) return MaterialType.ASSIGNMENT;
            if (Enum.TryParse<MaterialType>(normalized, true, out var type)) return type;
            return MaterialType.RESOURCE;
        }
    }
}
