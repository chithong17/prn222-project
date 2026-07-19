using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    [Table("permissions")]
    public class Permission
    {
        [Key]
        [MaxLength(50)]
        public string PermName { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        // Navigation
        public ICollection<Role> Roles { get; set; } = new HashSet<Role>();
    }
}
