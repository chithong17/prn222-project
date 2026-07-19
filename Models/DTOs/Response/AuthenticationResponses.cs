namespace Fapanese.Models.DTOs.Response
{
    public class AuthenticationResponse
    {
        public string Token { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public bool Authenticated { get; set; }
        public UserResponse? User { get; set; }
    }

    public class VerifyOtpResponse
    {
        public bool IsSuccess { get; set; }
        public string? Email { get; set; }
        public string? Message { get; set; }
    }

    public class EmailResponse
    {
        public string? Email { get; set; }
        public string? Message { get; set; }
    }

    public class IntrospectResponse
    {
        public bool Valid { get; set; }
    }
}
