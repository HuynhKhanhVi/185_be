using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace AIDI.JS.Tasks
{
    public class CreateTaskDocumentJS
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Content { get; set; }
        public string TaskID { get; set; }
        public string TaskWorkID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? Status { get; set; }
        public string DocumentID { get; set; }
        public string CreatedBy { get; set; }
        public string DocumentNumber { get; set; }
        public string DocumentTypeID { get; set; }
        public string Classification { get; set; }
        public string UrgencyLevel { get; set; }
        //public string DocumentAssociated { get; set; }
        //public string DocumentSuperseded { get; set; }
        public DateTime? FromTime { get; set; }
        public DateTime? ToTime { get; set; }
        public bool IsTimeLimit { get; set; }
        public bool Pin { get; set; }
        public string Departments { get; set; }
        public bool IsInternal { get; set; }
        public bool IsDepartmentGo { get; set; }
        public bool IsDepartmentArrives { get; set; }
        public bool IsAllDepartments { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationAddress { get; set; }
        public string RelatedID { get; set; }
        public string SupersededID { get; set; }




        public List<IFormFile> Files { get; set; }
        public List<TaskFileShares> FilesShare { get; set; }
        public string FileCreate { get; set; } // This is used to create a file in the task document
    }

    public class UpdateTaskDocumentJS: CreateTaskDocumentJS
    {
        public string ListDeletedFile { get; set; }

        public string ListDeletedFileShare { get; set; }
    }
    public class ConfirmTaskDocumentJS
    {
        public string ID { get; set; }
        public int Type { get; set; }
        public string Reason { get; set; }
        public string TaskWorkID { get; set; }
        public string TaskID { get; set; }
    }
}
