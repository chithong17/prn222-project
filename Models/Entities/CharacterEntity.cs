using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fapanese.Models.Entities
{
    /// <summary>Hiragana/Katakana character reference table</summary>
    [Table("character_entity")]
    public class CharacterEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [MaxLength(10)]
        public string? Character { get; set; }

        [MaxLength(50)]
        public string? Romaji { get; set; }

        [MaxLength(50)]
        public string? CharType { get; set; }
    }
}
