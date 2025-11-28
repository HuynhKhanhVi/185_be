using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Dashboards
{
    [Table("SettingDashboardItems")]
    public class SettingDashboardItemsModel
    {
        [Key]
        public string ID { get; set; }
        public string Label { get; set; }
        public string ComponentKey { get; set; }
        public string SettingID { get; set; }
        public int OrderIndex { get; set; }
        public string ColSpan { get; set; }
    }
}
