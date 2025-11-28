using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.SystemConfigs
{
    [Table("SystemConfig")]
    public class SystemConfigModel
    {
        public int ID { get; set; } = 1;
        public bool IsDirectorCreatedSubTask { get; set; } = true; // Giám đốc có thể tạo công việc con
        public float PercentReturnTask { get; set; } // Tỷ lệ thời gian còn lại công việc để trả lại công việc
        public bool IsPercentReturnTask { get; set; } = true;
    }
}
