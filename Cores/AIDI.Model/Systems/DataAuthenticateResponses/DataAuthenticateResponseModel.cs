using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.DataAuthenticateResponses
{
    public class DataAuthenticateResponseModel
    {
        public string Id { get; set; }

        public string UserName { get; set; }

        public string FullName { get; set; }

        public string Token { get; set; }

        public byte Status { get; set; }

        public bool IsAdmin { get; set; }

        public string Claims { get; set; }

        // [JsonIgnore]
        public string RefreshTokens { get; set; }

        public string CustomerId { get; set; }
    }
}
