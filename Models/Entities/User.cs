using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // -1: bị từ chối
        //  0: đki chưa xác thực email
        //  1: đã xác thực email chưa active
        //  2: đã xác thực đã active chờ admin duyệt (Lecturer)
        //  3: đã active, hoạt động bình thường
        [Required]
        [Column("status")]
        public int Status { get; set; } = 0;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Lecturer? Teacher { get; set; }
        public Student? Student { get; set; }
        public ICollection<UserRole> UserRoles { get; set; } = new HashSet<UserRole>();
    }
}
