using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.IdentityServer4.Models
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    [Table("Users")]
    public class ApplicationUser : IdentityUser<string>
    {
        public string CustomerID { get; set; }

        public string RoleID { get; set; }

        public string NationID { get; set; }

        public string FullName { get; set; }

        //public string UserName { get; set; }

        //public string PasswordHash { get; set; }

        public Nullable<bool> IsCustomer { get; set; }

        public Nullable<System.DateTime> LastLogin { get; set; }

        public byte Status { get; set; }

        public string VerifyiedCode { get; set; }
        public Nullable<System.DateTime> VerifyiedDate { get; set; }

        public string ReasonLock { get; set; }
        public string ReasonLockEN { get; set; }

        public Nullable<System.DateTime> BannedFrom { get; set; }
        public Nullable<System.DateTime> BannedTo { get; set; }
        public Nullable<System.DateTime> LockedDate { get; set; }

        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }

        public string LockedBy { get; set; }
        public Nullable<bool> IsOnline { get; set; }
    }
}
