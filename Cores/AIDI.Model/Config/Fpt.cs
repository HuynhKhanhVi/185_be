using System;
using System.Collections.Generic;
using System.Text;

namespace AIDI.Model.Config
{
    public interface IFtp
    {
        string ftpHost { get; set; }
        string ftpUrl { get; set; }
        int ftpPort { get; set; }
        string ftpUser { get; set; }
        string ftpPass { get; set; }
    }
    public class Ftp : IFtp
    {
        public string ftpHost { get; set; }
        public string ftpUrl { get; set; }
        public int ftpPort { get; set; }
        public string ftpUser { get; set; }
        public string ftpPass { get; set; }
    }
}
