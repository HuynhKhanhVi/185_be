using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Settings
{
    [Table("Settings")]
    public class SettingModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public int? LockUpdateCalendarAfterDays { get; set; }

        public int? DistanceFromTimeToTimeCalendarMinute { get; set; }

        public int? AllowInviteUserCalendarBeforeDays { get; set; }
    }
}
