namespace Fapanese.Models.DTOs.Response
{
    public class ApiResponse<T>
    {
        public int Code { get; set; } = 1000;
        public string? Message { get; set; }
        public T? Result { get; set; }

        // Primary factory methods
        public static ApiResponse<T> Success(T result, string? message = null) =>
            new() { Code = 1000, Result = result, Message = message };

        public static ApiResponse<T> Error(int code, string message) =>
            new() { Code = code, Message = message };

        // Aliases used by StudentService and other services
        public static ApiResponse<T> SuccessResponse(T result, string? message = null) =>
            Success(result, message);

        public static ApiResponse<T> ErrorResponse(string message) =>
            Error(9999, message);
    }
}
