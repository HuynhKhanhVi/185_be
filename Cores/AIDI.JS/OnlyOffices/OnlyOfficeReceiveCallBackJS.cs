using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AIDI.JS.OnlyOffices
{
    public class OnlyOfficeReceiveCallBackJS
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("lastsave")]
        public DateTime? LastSave { get; set; }

        [JsonProperty("filetype")]
        public string FileType { get; set; }

        [JsonProperty("filePath")]
        public string FilePath { get; set; }

        [JsonProperty("savePath")]
        public string SavePath { get; set; }

        [JsonProperty("isPrivate")]
        public bool? IsPrivate { get; set; }
    }
}
