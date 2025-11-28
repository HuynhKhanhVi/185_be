using System;

namespace AIDI.JS.Maintenances
{
    public class MaintenanceCreateRequestJS
    {
        public string Description { get; set; }
        public int MaintenanceType { get; set; }
        public DateTime? StartTime { get; set; } = DateTime.Now;
        public DateTime? EndTime { get; set; }
    }
}
    