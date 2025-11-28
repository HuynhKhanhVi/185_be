using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.FormHanddingResults
{
    public class FormHanddingResultModel
    {
        public string ID { get; set; }
        public string FormID { get; set; }
        public string FormHanddingID { get; set; }
        public string UserID { get; set; }
        public bool? IsResult { get; set; }
        public string Reason { get; set; }
        public DateTime? ConfirmDate { get; set; }
        public string DerpartmentID { get; set; }
    }
}
