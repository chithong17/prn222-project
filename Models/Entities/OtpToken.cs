using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("otp_tokens")]
    public class OtpToken
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [MaxLength(255)]
        public string? Email { get; set; }

        [MaxLength(10)]
        public string? OtpCode { get; set; }

        public DateTime? ExpiryTime { get; set; }

        public bool Used { get; set; } = false;
    }
}
