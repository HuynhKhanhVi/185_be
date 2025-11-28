using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Dashboards
{
    [Table("SettingDashboards")]
    public class SettingDashboardsModel
    {
        [Key]
        public string ID { get; set; }
        public string Label {  get; set; }
        public string GridCols { get; set; }
        public int OrderIndex { get; set; }

        [NotMapped]
        public string Items { get; set; }
    }
}
