using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Users
{
    // [JsonConstructor]
    public class AuthenticateRequest
    {
        [Required]
        public string UserName { get; set; }

        public string Password { get; set; }

        public string Ip { get; set; }

        public string DeviceId { get; set; }

        public string DeviceName { get; set; }

        public string Os { get; set; }

        public string GoogleAccessToken { get; set; }
    }
}
