using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Settings
{
    [Table("SettingsNotification")]
    public class SettingsNotification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Key { get; set; }

        [Required]
        public string Value { get; set; } // JSON string

        [Required]
        [MaxLength(20)]
        public string Type { get; set; } // number, array, bool

        [MaxLength(255)]
        public string? Description { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        public bool IsActive { get; set; }

        public string ContentType { get; set; }

        public string Title { get; set; }

        public string TimeType { get; set; }
    }
}
