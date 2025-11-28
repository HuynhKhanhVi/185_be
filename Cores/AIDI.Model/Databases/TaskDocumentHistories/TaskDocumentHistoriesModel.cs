using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskDocumentHistories
{
    public class TaskDocumentHistoriesModel
    {
        public string? ID { get; set; }
        public string? TaskDocumentID { get; set; }
        public string? Reason { get; set; }
        public int Status { get; set; }
    }
}
