using System;

namespace AIDI.JS.Maintenances
{
    public class MaintenanceViewJS
    {
        public string ID { get; set; }
        public string MaintainerName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public int TotalSeconds { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
