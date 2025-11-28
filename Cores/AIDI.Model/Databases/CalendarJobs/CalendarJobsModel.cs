using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.CalendarJobs
{
    [Table("CalendarJobs")]
    public class CalendarJobsModel
    {
        public int ID { get; set; }
        public string CalendarID { get; set; }
        public string JobId { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
    }
}
