using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Forms
{
    public class GetListFormsJS
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Type { get; set; }
        public string Search { get; set; }
        public string OrderBy { get; set; }
        public int Status { get; set; }
    }

    public class CreateFormJS
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int Personnal { get; set; }
        public int Status { get; set; }
        public string Form { get; set; }
        public int Type { get; set; }
        public string CreateBy { get; set; }
        public List<CreateFormUserJS> FormUsers { get; set; }
    }

    public class CreateFormUserJS
    {
        public string ID { get; set; }
        public string FormID { get; set; }
        public string UserID { get; set; }
        public string DepartmentID { get; set; }
    }

    public class GetListFormHanddingJS
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Type { get; set; }
        public string Search { get; set; }
        public int? Status { get; set; }
        public string OrderBy { get; set; }
        public string UserID { get; set; }
    }

    public class CreateFormHanddingJS
    {
        public string ID { get; set; }
        public string FormID { get; set; }
        public string DepartmentID { get; set; }
        public string UserID { get; set; }
        public string CreatedBy { get; set; }
        public int Status { get; set; }
        public string Form { get; set; }
        public List<FormHanddingResultJS> FormHanddingResults { get; set; }
}

    public class FormHanddingResultJS
    {
        public string ID { get; set; }
        public string FormID { get; set; }
        public string FormHanddingID { get; set; }
        public string UserID { get; set; }
        public string DerpartmentID { get; set; }
    }

    public class FormHanddingConfirmJS
    {
        public string FormHanddingID { get; set; }
        public bool IsResult { get; set; }
        public string Reason { get; set; }
        public string UserID { get; set; }
    }

    public class CountFormHanddingJS
    {
        public int Draft { get; set; }
        public int Sent { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
        public int Total { get; set; }
    }
}
