using AutoMapper;
using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CourseService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<CourseResponse>> GetAllAsync()
        {
            var courses = await _context.Courses
                .Include(c => c.Lessons)
                .Include(c => c.Overviews)
                .AsSplitQuery()
                .ToListAsync();

            return courses.Select(c => new CourseResponse
            {
                Id = c.Id,
                CourseName = c.CourseName,
                Description = c.Description,
                ImgUrl = c.ImgUrl,
                Price = c.Price,
                Level = c.Level,
                Code = c.Code,
                Title = c.Title,
                Duration = c.Duration,
                LessonCount = c.Lessons.Count,
                OverviewCount = c.Overviews.Count
            }).ToList();
        }

        public async Task<CourseResponse?> GetByIdAsync(long id)
        {
            var c = await _context.Courses
                .Include(x => x.Lessons)
                .Include(x => x.Overviews)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return null;
            return MapToResponse(c);
        }

        public async Task<CourseResponse?> GetByCodeAsync(string code)
        {
            var c = await _context.Courses
                .Include(x => x.Lessons)
                .Include(x => x.Overviews)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Code == code);
            if (c == null) return null;
            return MapToResponse(c);
        }

        public async Task<CourseResponse> CreateAsync(CourseRequest request)
        {
            var course = new Course
            {
                CourseName = request.CourseName,
                Description = request.Description,
                ImgUrl = request.ImgUrl,
                Price = request.Price,
                Level = request.Level,
                Code = request.Code,
                Title = request.Title,
                Duration = request.Duration
            };
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return MapToResponse(course);
        }

        public async Task<CourseResponse> UpdateAsync(long id, CourseRequest request)
        {
            var course = await _context.Courses.FindAsync(id)
                ?? throw new KeyNotFoundException($"Course {id} not found");
            course.CourseName = request.CourseName;
            course.Description = request.Description;
            course.ImgUrl = request.ImgUrl;
            course.Price = request.Price;
            course.Level = request.Level;
            course.Code = request.Code;
            course.Title = request.Title;
            course.Duration = request.Duration;
            await _context.SaveChangesAsync();
            return MapToResponse(course);
        }

        public async Task DeleteAsync(long id)
        {
            var course = await _context.Courses.FindAsync(id)
                ?? throw new KeyNotFoundException($"Course {id} not found");
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }

        private CourseResponse MapToResponse(Course c) => new()
        {
            Id = c.Id,
            CourseName = c.CourseName,
            Description = c.Description,
            ImgUrl = c.ImgUrl,
            Price = c.Price,
            Level = c.Level,
            Code = c.Code,
            Title = c.Title,
            Duration = c.Duration,
            LessonCount = c.Lessons?.Count ?? 0,
            OverviewCount = c.Overviews?.Count ?? 0
        };
    }
}
