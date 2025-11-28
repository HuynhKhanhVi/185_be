using AIDI.Model.Config;
using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Users
{
    [Table("Users")]
    public partial class User : IdentityUser<string>
    {
        public User()
        {
            Id = Guid.NewGuid().ToString();
        }

        //[Key]
        //[Required]
        //public string Id { get; set; }

        public string CustomerID { get; set; }

        public string RoleID { get; set; }

        public string NationID { get; set; }

        public string FullName { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public bool? IsCustomer { get; set; }

        public DateTime? LastLogin { get; set; }

        public byte Status { get; set; }

        public string VerifyiedCode { get; set; }
        public DateTime? VerifyiedDate { get; set; }

        public string ReasonLock { get; set; }
        public string ReasonLockEN { get; set; }

        public DateTime? BannedFrom { get; set; }
        public DateTime? BannedTo { get; set; }
        public DateTime? LockedDate { get; set; }

        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }

        public string LockedBy { get; set; }
        public bool? IsOnline { get; set; }

        public string StripeCustomerID { get; set; }
    }
}
