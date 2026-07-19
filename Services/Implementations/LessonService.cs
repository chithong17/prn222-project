using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Services.Implementations
{
    public class LessonService : ILessonService
    {
        private readonly ApplicationDbContext _context;

        public LessonService(ApplicationDbContext context) => _context = context;

        public async Task<List<LessonResponse>> GetByCourseIdAsync(long courseId)
        {
            var lessons = await _context.Lessons
                .Where(l => l.CourseId == courseId)
                .Include(l => l.LessonParts)
                .OrderBy(l => l.OrderIndex)
                .ToListAsync();
            return lessons.Select(Map).ToList();
        }

        public async Task<List<LessonResponse>> GetByCourseCodeAsync(string courseCode)
        {
            var lessons = await _context.Lessons
                .Where(l => l.Course.Code == courseCode)
                .Include(l => l.LessonParts)
                .OrderBy(l => l.OrderIndex)
                .ToListAsync();
            return lessons.Select(Map).ToList();
        }

        public async Task<LessonResponse?> GetByIdAsync(long id)
        {
            var lesson = await _context.Lessons
                .Include(l => l.LessonParts)
                .FirstOrDefaultAsync(l => l.Id == id);
            return lesson == null ? null : Map(lesson);
        }

        public async Task<LessonResponse> CreateAsync(LessonRequest request)
        {
            var lesson = new Lesson
            {
                CourseId = request.CourseId,
                LessonTitle = request.LessonTitle,
                Description = request.Description,
                OrderIndex = request.OrderIndex
            };
            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();
            return Map(lesson);
        }

        public async Task<LessonResponse> UpdateAsync(long id, LessonRequest request)
        {
            var lesson = await _context.Lessons.FindAsync(id)
                ?? throw new KeyNotFoundException($"Lesson {id} not found");
            lesson.LessonTitle = request.LessonTitle;
            lesson.Description = request.Description;
            lesson.OrderIndex = request.OrderIndex;
            await _context.SaveChangesAsync();
            return Map(lesson);
        }

        public async Task DeleteAsync(long id)
        {
            var lesson = await _context.Lessons.FindAsync(id)
                ?? throw new KeyNotFoundException();
            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
        }

        private LessonResponse Map(Lesson l) => new()
        {
            Id = l.Id,
            LessonTitle = l.LessonTitle,
            Description = l.Description,
            OrderIndex = l.OrderIndex,
            CourseId = l.CourseId,
            LessonParts = l.LessonParts?.Select(p => new LessonPartSimpleResponse
            {
                Id = p.Id,
                Title = p.Title,
                Type = p.Type?.ToString()
            }).ToList() ?? new()
        };
    }
}
