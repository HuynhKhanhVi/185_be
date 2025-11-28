using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Archives
{
    public class DeptsModel
    {
        public string ID { get; set; }
        public string Name { get; set; }

        //public string DocumentName { get; set; }
        //public string TaskDocumentID { get; set; }
        //public string DocumentContent { get; set; }
        //public string File { get; set; }
        //public DateTime DocumentCreatedDate { get; set; }
        //public string? DocumentCreatedBy { get; set; }
        //public string? DocumentTaskID { get; set; }
        //public DateTime? DocumentModifiedDate { get; set; }
        //public bool DocumentIsDeleted { get; set; }
        //public int DocumentStatus { get; set; }
        //public bool IsNeedSign { get; set; }
        //public string DocumentCode { get; set; }
        //public string DocumentNumber { get; set; }
        //public string? DocumentTypeID { get; set; }
        //public string DocumentAssociated { get; set; }
        //public string DocumentSuperseded { get; set; }
        //public DateTime? DocumentFromTime { get; set; }
        //public DateTime? DocumentToTime { get; set; }
        //public bool Pin { get; set; }
        //public string Classification { get; set; }
        //public string UrgencyLevel { get; set; }
        //public bool IsTimeLimit { get; set; }
        //public string TaskID { get; set; }
        //public string TaskName { get; set; }
        //public DateTime? TaskFromTime { get; set; }
        //public DateTime? TaskToTime { get; set; }
        //public string TaskContent { get; set; }
        //public bool TaskIsDeleted { get; set; }
        //public int TaskStatus { get; set; }
        //public DateTime TaskCreatedDate { get; set; }
        //public string? TaskCreatedBy { get; set; }
        //public DateTime? TaskModifiedDate { get; set; }
        //public string? TaskModifiedBy { get; set; }
        //public string TaskCode { get; set; }
        //public string? ParentID { get; set; }
        //public bool IsLate { get; set; }
        //public string dispatchName { get; set; }
        //public string FileName { get; set; }
        //public string Size { get; set; }
        //public string Extension { get; set; }
        //public string CreatedBy { get; set; }
        //public string CreatedName { get; set; }
        //public string PhongBan { get; set; }
        //public bool IsInternal { get; set; }
        //public bool IsDepartmentGo { get; set; }
        //public bool IsDepartmentArrives { get; set; }
        //public bool IsAllDepartments { get; set; }
        //public string OrganizationName { get; set; }
        //public string OrganizationAddress { get; set; }
    }

    public class ArchivesModel
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string DocumentName { get; set; }
        public string TaskDocumentID { get; set; }
        public string DocumentID { get; set; }
        public string DocumentContent { get; set; }
        public string File { get; set; }
        public DateTime DocumentCreatedDate { get; set; }
        public string? DocumentCreatedBy { get; set; }
        public string? DocumentTaskID { get; set; }
        public DateTime? DocumentModifiedDate { get; set; }
        public bool DocumentIsDeleted { get; set; }
        public int DocumentStatus { get; set; }
        public bool IsNeedSign { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentNumber { get; set; }
        public string? DocumentTypeID { get; set; }
        public string DocumentAssociated { get; set; }
        public string DocumentSuperseded { get; set; }
        public DateTime? DocumentFromTime { get; set; }
        public DateTime? DocumentToTime { get; set; }
        public bool Pin { get; set; }
        public string Classification { get; set; }
        public string UrgencyLevel { get; set; }
        public bool IsTimeLimit { get; set; }
        public string TaskID { get; set; }
        public string TaskName { get; set; }
        public DateTime? TaskFromTime { get; set; }
        public DateTime? TaskToTime { get; set; }
        public string TaskContent { get; set; }
        public bool TaskIsDeleted { get; set; }
        public int TaskStatus { get; set; }
        public DateTime TaskCreatedDate { get; set; }
        public string? TaskCreatedBy { get; set; }
        public DateTime? TaskModifiedDate { get; set; }
        public string? TaskModifiedBy { get; set; }
        public string TaskCode { get; set; }
        public string? ParentID { get; set; }
        public bool IsLate { get; set; }
        public string dispatchName { get; set; }
        public string FileName { get; set; }
        public string Size { get; set; }
        public string Extension { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedName { get; set; }
        public string PhongBan { get; set; }
        public bool IsInternal { get; set; }
        public bool IsDepartmentGo { get; set; }
        public bool IsDepartmentArrives { get; set; }
        public bool IsAllDepartments { get; set; }
        public string OrganizationName { get; set; }
        public string DeptProcessingID { get; set; }
        public string FilesJson { get; set; }
        public string DepartmentsJson { get; set; }
        public string Description { get; set; }
        public string RelatedID { get; set; }
        public string SupersededID { get; set; }
    }
}
