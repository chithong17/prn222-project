using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("invalidated_tokens")]
    public class InvalidatedToken
    {
        [Key]
        [MaxLength(255)]
        public string Id { get; set; } = string.Empty;

        [Column("expiry_time")]
        public DateTime ExpiryTime { get; set; }
    }
}
