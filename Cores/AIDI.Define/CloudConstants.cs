using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class CloudConstants
    {
        public enum Types
        {
            Docx = 0,
            Xlsx = 1,
            Pptx = 2
        }

        public static string[] validExtensions = new string[]
        {
            ".docx",
            ".xlsx",
            ".pptx"
        };

        public enum DownloadTypes
        {
            Single,
            Zip
        }

        public enum UploadTypes
        {
            None = 0,
            Sign = 1,
            Stamp = 2,
        }
    }
}
