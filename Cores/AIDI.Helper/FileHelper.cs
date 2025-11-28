using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Helper
{
    public class FileHelper
    {
        public static double GetSizeMB(IFormFile file)
        {
            if (file == null)
            {
                return 0;
            }

            return GetSizeMB(file.Length) / 1048576.0;
        }

        public static double GetSizeMB(double sizeKB)
        {
            return sizeKB / 1048576.0;
        }

        public static bool CheckValidSizeMB1(double sizeMB, double maxSizeMB)
        {
            if (sizeMB > maxSizeMB)
            {
                return false;
            }

            return true;
        }

        public static bool CheckValidSizeMB2(double sizeKB, double maxSizeMB)
        {
            if (GetSizeMB(sizeKB) > maxSizeMB)
            {
                return false;
            }

            return true;
        }

        public static bool CheckValidSizeMB3(IFormFile file, double maxSizeMB)
        {
            if (file == null)
            {
                return false;
            }

            if (GetSizeMB(file) > maxSizeMB)
            {
                return false;
            }

            return true;
        }
    }
}
