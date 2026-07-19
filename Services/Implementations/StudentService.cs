using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<StudentService> _logger;

        public StudentService(
            ApplicationDbContext context,
            IEmailService emailService,
            ILogger<StudentService> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<ApiResponse<CreateStudentAccountResponse>> CreateStudentAsync(CreateStudentRequest request)
        {
            try
            {
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (existingUser != null)
                    return ApiResponse<CreateStudentAccountResponse>.ErrorResponse("Email đã tồn tại trong hệ thống");

                var tempPassword = GenerateTemporaryPassword();
                var user = new User
                {
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword, 10),
                    Status = 1
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var student = new Student
                {
                    Id = user.Id,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    StudentCode = request.StudentCode ?? GenerateStudentCode()
                };
                _context.Students.Add(student);
                _context.UserRoles.Add(new UserRole { UserId = user.Id, RoleName = "STUDENT" });
                await _context.SaveChangesAsync();

                bool emailSent = false;
                try
                {
                    await _emailService.SendWelcomeEmailAsync(request.Email, request.FirstName ?? request.Email, tempPassword);
                    emailSent = true;
                }
                catch (Exception ex) { _logger.LogWarning(ex, "Không thể gửi email cho {Email}", request.Email); }

                var response = new CreateStudentAccountResponse
                {
                    StudentId = student.Id,
                    Email = user.Email,
                    FullName = $"{student.FirstName} {student.LastName}".Trim(),
                    TemporaryPassword = tempPassword,
                    EmailSent = emailSent
                };
                return ApiResponse<CreateStudentAccountResponse>.SuccessResponse(response, "Tạo tài khoản sinh viên thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo sinh viên");
                return ApiResponse<CreateStudentAccountResponse>.ErrorResponse("Đã xảy ra lỗi khi tạo sinh viên");
            }
        }

        public async Task<ApiResponse<StudentResponse>> GetStudentByIdAsync(Guid studentId)
        {
            try
            {
                var student = await _context.Students
                    .Include(s => s.User)
                    .Include(s => s.StudentClasses).ThenInclude(sc => sc.ClassCourse).ThenInclude(cc => cc.Course)
                    .FirstOrDefaultAsync(s => s.Id == studentId);
                if (student == null) return ApiResponse<StudentResponse>.ErrorResponse("Không tìm thấy sinh viên");
                return ApiResponse<StudentResponse>.SuccessResponse(MapToStudentResponse(student));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy sinh viên {Id}", studentId);
                return ApiResponse<StudentResponse>.ErrorResponse("Lỗi khi lấy thông tin sinh viên");
            }
        }

        public async Task<ApiResponse<StudentResponse>> GetStudentByEmailAsync(string email)
        {
            try
            {
                var student = await _context.Students
                    .Include(s => s.User)
                    .Include(s => s.StudentClasses).ThenInclude(sc => sc.ClassCourse)
                    .FirstOrDefaultAsync(s => s.User.Email == email);
                if (student == null) return ApiResponse<StudentResponse>.ErrorResponse("Không tìm thấy sinh viên");
                return ApiResponse<StudentResponse>.SuccessResponse(MapToStudentResponse(student));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy sinh viên theo email {Email}", email);
                return ApiResponse<StudentResponse>.ErrorResponse("Lỗi khi lấy thông tin sinh viên");
            }
        }

        public async Task<ApiResponse<List<StudentResponse>>> GetAllStudentsAsync()
        {
            try
            {
                var students = await _context.Students
                    .Include(s => s.User)
                    .Include(s => s.StudentClasses).ThenInclude(sc => sc.ClassCourse)
                    .ToListAsync();
                return ApiResponse<List<StudentResponse>>.SuccessResponse(students.Select(MapToStudentResponse).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy danh sách sinh viên");
                return ApiResponse<List<StudentResponse>>.ErrorResponse("Lỗi khi lấy danh sách sinh viên");
            }
        }

        public async Task<ApiResponse<StudentResponse>> UpdateStudentAsync(Guid studentId, UpdateStudentRequest request)
        {
            try
            {
                var student = await _context.Students.FindAsync(studentId);
                if (student == null) return ApiResponse<StudentResponse>.ErrorResponse("Không tìm thấy sinh viên");
                if (!string.IsNullOrEmpty(request.FirstName)) student.FirstName = request.FirstName;
                if (!string.IsNullOrEmpty(request.LastName)) student.LastName = request.LastName;
                if (!string.IsNullOrEmpty(request.AvatarUrl)) student.AvtUrl = request.AvatarUrl;
                await _context.SaveChangesAsync();
                return ApiResponse<StudentResponse>.SuccessResponse(MapToStudentResponse(student), "Cập nhật thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật sinh viên {Id}", studentId);
                return ApiResponse<StudentResponse>.ErrorResponse("Lỗi khi cập nhật thông tin sinh viên");
            }
        }

        public async Task<ApiResponse<bool>> DeleteStudentAsync(Guid studentId)
        {
            try
            {
                var student = await _context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == studentId);
                if (student == null) return ApiResponse<bool>.ErrorResponse("Không tìm thấy sinh viên");
                _context.Students.Remove(student);
                _context.Users.Remove(student.User);
                await _context.SaveChangesAsync();
                return ApiResponse<bool>.SuccessResponse(true, "Xóa sinh viên thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xóa sinh viên {Id}", studentId);
                return ApiResponse<bool>.ErrorResponse("Lỗi khi xóa sinh viên");
            }
        }

        public async Task<ApiResponse<List<StudentClassResponse>>> GetClassesByStudentAsync(Guid studentId)
        {
            try
            {
                var classes = await _context.StudentClasses
                    .Include(sc => sc.ClassCourse).ThenInclude(cc => cc.Course)
                    .Include(sc => sc.ClassCourse).ThenInclude(cc => cc.Lecturer)
                    .Include(sc => sc.ClassCourse).ThenInclude(cc => cc.Schedules)
                    .Where(sc => sc.StudentId == studentId)
                    .ToListAsync();
                var result = classes.Select(sc => new StudentClassResponse
                {
                    StudentId = sc.StudentId,
                    ClassCourseId = sc.ClassCourseId,
                    ClassName = sc.ClassCourse.ClassName,
                    Semester = sc.ClassCourse.Semester,
                    CourseName = sc.ClassCourse.Course?.CourseName,
                    LecturerName = sc.ClassCourse.Lecturer != null
                        ? $"{sc.ClassCourse.Lecturer.FirstName} {sc.ClassCourse.Lecturer.LastName}".Trim()
                        : null,
                    GoogleMeetLink = sc.ClassCourse.GoogleMeetLink,
                    Schedules = MapSchedules(sc.ClassCourse.Schedules),
                    Schedule = BuildScheduleLabel(sc.ClassCourse.Schedules, sc.ClassCourse.Schedule),
                    StudyTime = BuildStudyTimeLabel(sc.ClassCourse.Schedules, sc.ClassCourse.StudyTime),
                    EnrollDate = sc.EnrollDate
                }).ToList();
                return ApiResponse<List<StudentClassResponse>>.SuccessResponse(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy lớp của sinh viên {Id}", studentId);
                return ApiResponse<List<StudentClassResponse>>.ErrorResponse("Lỗi khi lấy danh sách lớp");
            }
        }

        public async Task<ApiResponse<bool>> EnrollStudentInClassAsync(Guid studentId, long classId)
        {
            try
            {
                var studentExists = await _context.Students.AnyAsync(s => s.Id == studentId);
                var classExists = await _context.ClassCourses.AnyAsync(c => c.Id == classId);
                if (!studentExists || !classExists)
                    return ApiResponse<bool>.ErrorResponse("Sinh viên hoặc lớp học không tồn tại");
                if (await _context.StudentClasses.AnyAsync(sc => sc.StudentId == studentId && sc.ClassCourseId == classId))
                    return ApiResponse<bool>.ErrorResponse("Sinh viên đã đăng ký lớp này");
                _context.StudentClasses.Add(new StudentClass { StudentId = studentId, ClassCourseId = classId, EnrollDate = DateTime.UtcNow });
                await _context.SaveChangesAsync();
                return ApiResponse<bool>.SuccessResponse(true, "Đăng ký lớp học thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi đăng ký sinh viên vào lớp");
                return ApiResponse<bool>.ErrorResponse("Lỗi khi đăng ký lớp học");
            }
        }

        public async Task<ApiResponse<bool>> RemoveStudentFromClassAsync(Guid studentId, long classId)
        {
            try
            {
                var enrollment = await _context.StudentClasses
                    .FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.ClassCourseId == classId);
                if (enrollment == null) return ApiResponse<bool>.ErrorResponse("Không tìm thấy đăng ký");
                _context.StudentClasses.Remove(enrollment);
                await _context.SaveChangesAsync();
                return ApiResponse<bool>.SuccessResponse(true, "Xóa sinh viên khỏi lớp thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xóa sinh viên khỏi lớp");
                return ApiResponse<bool>.ErrorResponse("Lỗi khi xóa sinh viên khỏi lớp");
            }
        }

        public async Task<ApiResponse<object>> GetStudentStatisticsAsync(Guid studentId)
        {
            try
            {
                var totalClasses = await _context.StudentClasses.CountAsync(sc => sc.StudentId == studentId);
                var totalSubmissions = await _context.MaterialSubmissions.CountAsync(ms => ms.StudentId == studentId);
                var gradedSubmissions = await _context.MaterialSubmissions
                    .Where(ms => ms.StudentId == studentId && ms.Score.HasValue).ToListAsync();
                var averageScore = gradedSubmissions.Any() ? gradedSubmissions.Average(ms => ms.Score ?? 0) : 0;
                return ApiResponse<object>.SuccessResponse(new
                {
                    TotalClasses = totalClasses,
                    TotalSubmissions = totalSubmissions,
                    GradedSubmissions = gradedSubmissions.Count,
                    AverageScore = Math.Round(averageScore, 2)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thống kê sinh viên {Id}", studentId);
                return ApiResponse<object>.ErrorResponse("Lỗi khi lấy thống kê");
            }
        }

        public async Task<ApiResponse<List<MaterialSubmissionResponse>>> GetStudentSubmissionsAsync(Guid studentId)
        {
            try
            {
                var submissions = await _context.MaterialSubmissions
                    .Include(ms => ms.Material)
                    .Where(ms => ms.StudentId == studentId)
                    .OrderByDescending(ms => ms.SubmittedAt)
                    .Select(ms => new MaterialSubmissionResponse
                    {
                        Id = ms.Id,
                        MaterialId = ms.MaterialId,
                        MaterialTitle = ms.Material.Title,
                        StudentId = ms.StudentId,
                        ClassCourseId = ms.ClassCourseId,
                        SubmittedAt = ms.SubmittedAt,
                        FileUrl = ms.FileUrl,
                        SubmissionText = ms.SubmissionText,
                        SubmissionLink = ms.SubmissionLink,
                        Score = ms.Score,
                        Feedback = ms.Feedback,
                        Status = ms.Status.ToString()
                    }).ToListAsync();
                return ApiResponse<List<MaterialSubmissionResponse>>.SuccessResponse(submissions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy bài nộp của sinh viên {Id}", studentId);
                return ApiResponse<List<MaterialSubmissionResponse>>.ErrorResponse("Lỗi khi lấy danh sách bài nộp");
            }
        }

        private StudentResponse MapToStudentResponse(Student student) => new()
        {
            Id = student.Id,
            Email = student.User?.Email ?? "",
            FullName = $"{student.FirstName} {student.LastName}".Trim(),
            StudentCode = student.StudentCode,
            AvatarUrl = student.AvtUrl,
            CreatedAt = student.User?.CreatedAt ?? DateTime.UtcNow,
            Classes = student.StudentClasses?.Select(sc => new StudentClassResponse
            {
                StudentId = sc.StudentId,
                ClassCourseId = sc.ClassCourseId,
                ClassName = sc.ClassCourse?.ClassName ?? "",
                EnrollDate = sc.EnrollDate
            }).ToList()
        };

        private static string GenerateTemporaryPassword()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";
            var rng = new Random();
            return new string(Enumerable.Repeat(chars, 12).Select(s => s[rng.Next(s.Length)]).ToArray());
        }

        private static string GenerateStudentCode() => $"ST{DateTime.Now:yyyyMMddHHmmss}";

        private static List<ClassScheduleResponse> MapSchedules(IEnumerable<ClassSchedule>? schedules)
            => schedules?
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
                .Select(s => new ClassScheduleResponse
                {
                    Id = s.Id,
                    DayOfWeek = s.DayOfWeek,
                    DayLabel = DayLabel(s.DayOfWeek),
                    StartTime = FormatTime(s.StartTime),
                    EndTime = FormatTime(s.EndTime),
                    TimeRange = $"{FormatTime(s.StartTime)} - {FormatTime(s.EndTime)}",
                    Note = s.Note
                })
                .ToList() ?? new();

        private static string? BuildScheduleLabel(IEnumerable<ClassSchedule>? schedules, string? fallback)
        {
            var mapped = MapSchedules(schedules);
            return mapped.Count == 0 ? fallback : string.Join(", ", mapped.Select(s => s.DayLabel).Distinct());
        }

        private static string? BuildStudyTimeLabel(IEnumerable<ClassSchedule>? schedules, string? fallback)
        {
            var mapped = MapSchedules(schedules);
            return mapped.Count == 0 ? fallback : string.Join(", ", mapped.Select(s => s.TimeRange).Distinct());
        }

        private static string DayLabel(int dayOfWeek) => dayOfWeek switch
        {
            1 => "Thứ 2",
            2 => "Thứ 3",
            3 => "Thứ 4",
            4 => "Thứ 5",
            5 => "Thứ 6",
            6 => "Thứ 7",
            7 => "Chủ nhật",
            _ => "---"
        };

        private static string FormatTime(TimeSpan value) => value.ToString(@"hh\:mm");
    }
}
