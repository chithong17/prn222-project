namespace Fapanese.Models.DTOs.Response
{
    public class UserResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public int Status { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? AvtUrl { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public List<string> Roles { get; set; } = new();
        public string? Expertise { get; set; }
        public string? Bio { get; set; }
        public string? StudentCode { get; set; }
        public string? Campus { get; set; }
    }




}

