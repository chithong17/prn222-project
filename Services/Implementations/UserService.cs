using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserService> _logger;

        public UserService(ApplicationDbContext context, ILogger<UserService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<UserResponse> RegisterAsync(UserRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                throw new InvalidOperationException("Email đã tồn tại");

            var requestedRoles = (request.Roles?.Any() == true ? request.Roles : new List<string> { "STUDENT" })!;
            var rolesToAssign = requestedRoles
                .Select(NormalizeRoleName)
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Distinct()
                .ToList();

            if (rolesToAssign.Count == 0)
                rolesToAssign.Add("STUDENT");

            var user = new User
            {
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, 10),
                Status = rolesToAssign.Contains("LECTURER") ? 2 : 3
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Gán roles

            foreach (var roleName in rolesToAssign)
            {
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == roleName);
                if (role != null)
                    _context.UserRoles.Add(new UserRole { UserId = user.Id, RoleName = roleName });
            }

            // Tạo profile tương ứng
            if (rolesToAssign.Contains("STUDENT"))
            {
                _context.Students.Add(new Student
                {
                    Id = user.Id,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    AvtUrl = request.AvtUrl,
                    DateOfBirth = request.DateOfBirth,
                    StudentCode = request.StudentCode
                });
            }
            else if (rolesToAssign.Contains("LECTURER"))
            {
                _context.Lecturers.Add(new Lecturer
                {
                    Id = user.Id,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    AvtUrl = request.AvtUrl,
                    Expertise = request.Expertise,
                    Bio = request.Bio,
                    DateOfBirth = request.DateOfBirth
                });
            }

            await _context.SaveChangesAsync();

            return await BuildResponseAsync(user);
        }

        private static string NormalizeRoleName(string? roleName)
        {
            var normalized = (roleName ?? "").Trim().ToUpperInvariant();
            return normalized.StartsWith("ROLE_") ? normalized[5..] : normalized;
        }

        public async Task<UserResponse> GetByIdAsync(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .FirstOrDefaultAsync(u => u.Id == id)
                ?? throw new KeyNotFoundException("User không tìm thấy");
            return await BuildResponseAsync(user);
        }

        public async Task<UserResponse> GetByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .FirstOrDefaultAsync(u => u.Email == email)
                ?? throw new KeyNotFoundException("User không tìm thấy");
            return await BuildResponseAsync(user);
        }

        public async Task<List<UserResponse>> GetAllAsync()
        {
            var users = await _context.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .ToListAsync();

            var result = new List<UserResponse>();
            foreach (var u in users)
                result.Add(await BuildResponseAsync(u));
            return result;
        }

        public async Task<UserResponse> UpdateAsync(Guid id, UserRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .FirstOrDefaultAsync(u => u.Id == id)
                ?? throw new KeyNotFoundException("User không tìm thấy");

            if (user.Student != null)
            {
                user.Student.FirstName   = request.FirstName;
                user.Student.LastName    = request.LastName;
                user.Student.AvtUrl      = request.AvtUrl;
                user.Student.DateOfBirth = request.DateOfBirth;
                if (request.Campus != null) user.Student.Campus = request.Campus;
            }
            else if (user.Teacher != null)
            {
                user.Teacher.FirstName   = request.FirstName;
                user.Teacher.LastName    = request.LastName;
                user.Teacher.AvtUrl      = request.AvtUrl;
                user.Teacher.Expertise   = request.Expertise;
                user.Teacher.Bio         = request.Bio;
            }

            await _context.SaveChangesAsync();
            return await BuildResponseAsync(user);
        }

        public async Task<UserResponse> UpdateProfileAsync(Guid id, UpdateProfileRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .FirstOrDefaultAsync(u => u.Id == id)
                ?? throw new KeyNotFoundException("User không tìm thấy");

            // Parse DateOfBirth string
            DateOnly? dob = null;
            if (!string.IsNullOrWhiteSpace(request.DateOfBirth)
                && DateOnly.TryParse(request.DateOfBirth, out var parsedDob))
                dob = parsedDob;

            if (user.Student != null)
            {
                if (request.FirstName != null) user.Student.FirstName = request.FirstName;
                if (request.LastName  != null) user.Student.LastName  = request.LastName;
                if (request.AvtUrl    != null) user.Student.AvtUrl    = request.AvtUrl;
                if (dob.HasValue)              user.Student.DateOfBirth = dob;
                if (request.Campus    != null) user.Student.Campus    = request.Campus;
            }
            else if (user.Teacher != null)
            {
                if (request.FirstName != null) user.Teacher.FirstName = request.FirstName;
                if (request.LastName  != null) user.Teacher.LastName  = request.LastName;
                if (request.AvtUrl    != null) user.Teacher.AvtUrl    = request.AvtUrl;
                if (dob.HasValue)              user.Teacher.DateOfBirth = dob;
                if (request.Expertise != null) user.Teacher.Expertise = request.Expertise;
                if (request.Bio       != null) user.Teacher.Bio       = request.Bio;
            }

            await _context.SaveChangesAsync();
            return await BuildResponseAsync(user);
        }

        public async Task DeleteAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id)
                ?? throw new KeyNotFoundException("User không tìm thấy");
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(string email, int status)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email)
                ?? throw new KeyNotFoundException("User không tìm thấy");
            user.Status = status;
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusUserAfterVerifyOtpAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email)
                ?? throw new KeyNotFoundException("User không tìm thấy");
            if (user.Status == 0)
            {
                var isLecturer = await _context.UserRoles.AnyAsync(ur =>
                    ur.UserId == user.Id && (ur.RoleName == "LECTURER" || ur.RoleName == "ROLE_LECTURER"));
                user.Status = isLecturer ? 2 : 3;
            }
            await _context.SaveChangesAsync();
        }

        public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
        {
            var user = await _context.Users.FindAsync(userId)
                ?? throw new KeyNotFoundException("User không tìm thấy");
            if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, user.PasswordHash))
                throw new UnauthorizedAccessException("Mật khẩu cũ không đúng");
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword, 10);
            await _context.SaveChangesAsync();
        }

        public async Task<UserResponse> UpdateAvatarAsync(Guid id, string avtUrl)
        {
            var user = await _context.Users
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .FirstOrDefaultAsync(u => u.Id == id)
                ?? throw new KeyNotFoundException("User không tìm thấy");

            if (user.Student != null) user.Student.AvtUrl = avtUrl;
            else if (user.Teacher != null) user.Teacher.AvtUrl = avtUrl;

            await _context.SaveChangesAsync();
            return await BuildResponseAsync(user);
        }

        private async Task<UserResponse> BuildResponseAsync(User user)
        {
            // Reload with includes if needed
            if (user.UserRoles == null || !user.UserRoles.Any())
            {
                user = await _context.Users
                    .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                    .Include(u => u.Student)
                    .Include(u => u.Teacher)
                    .FirstAsync(u => u.Id == user.Id);
            }

            return new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                Status = user.Status,
                Roles = user.UserRoles?
                    .Select(ur => ur.RoleName?.Trim().ToUpperInvariant())
                    .Where(role => !string.IsNullOrWhiteSpace(role))
                    .Select(role => role!)
                    .ToList() ?? new(),
                FirstName = user.Student?.FirstName ?? user.Teacher?.FirstName,
                LastName = user.Student?.LastName ?? user.Teacher?.LastName,
                AvtUrl = user.Student?.AvtUrl ?? user.Teacher?.AvtUrl,
                DateOfBirth = user.Student?.DateOfBirth ?? user.Teacher?.DateOfBirth,
                Campus = user.Student?.Campus,
                Expertise = user.Teacher?.Expertise,
                Bio = user.Teacher?.Bio,
                StudentCode = user.Student?.StudentCode
            };
        }
    }
}
