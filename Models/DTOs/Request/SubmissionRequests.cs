using System.ComponentModel.DataAnnotations;

namespace Fapanese.Models.DTOs.Request
{
    /// <summary>
    /// DTO cho việc nộp bài tập/material
    /// </summary>
    //public class MaterialSubmissionRequest
    //{
    //    [Required]
    //    public long MaterialId { get; set; }

    //    [Required]
    //    public Guid StudentId { get; set; }

    //    public string? SubmissionContent { get; set; }
    //    public string? SubmissionUrl { get; set; }
    //    public string? Notes { get; set; }
    //}

    /// <summary>
    /// DTO cho việc chấm điểm bài nộp
    /// </summary>
    //public class MaterialSubmissionGradeRequest
    //{
    //    [Required]
    //    public long SubmissionId { get; set; }

    //    [Range(0, 100, ErrorMessage = "Điểm phải từ 0 đến 100")]
    //    public int Grade { get; set; }

    //    public string? Feedback { get; set; }
    //}

    /// <summary>
    /// DTO cho việc cập nhật deadline của material
    /// </summary>
    //public class UpdateDeadlineRequest
    //{
    //    [Required]
    //    public long MaterialId { get; set; }

    //    [Required]
    //    public long ClassId { get; set; }

    //    [Required]
    //    public DateTime Deadline { get; set; }
    //}

    /// <summary>
    /// DTO cho việc assign material cho class
    /// </summary>
    public class AssignMaterialToClassRequest
    {
        [Required]
        public long MaterialId { get; set; }
        
        [Required]
        public long ClassId { get; set; }
        
        public DateTime? Deadline { get; set; }
    }
}
