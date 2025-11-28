using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class CheckDataMessageConstants
    {
        public static class Global
        {
            public static string FILE_EXTENSION_INVALID()
            {
                return $"File invalid";
            }

            public static string FILE_3D_SIZE_MB_INVALID()
            {
                return $"File size is less than {ConfigConstants.File.MAX_SIZE_FILE_3D_MB.ToString()}MB";
            }

            public static string FILE_SOUND_SIZE_MB_INVALID()
            {
                return $"File size is less than {ConfigConstants.File.MAX_SIZE_FILE_SOUND_MB.ToString()}MB";
            }

            public static string FILE_DOCUMENT_SIZE_MB_INVALID()
            {
                return $"File size is less than {ConfigConstants.File.MAX_SIZE_FILE_DOCUMENT_MB.ToString()}MB";
            }

            public static string FILE_VIDEO_SIZE_MB_INVALID()
            {
                return $"File size is less than {ConfigConstants.File.MAX_SIZE_FILE_VIDEO_MB.ToString()}MB";
            }

            public static string FILE_IMAGE_SIZE_MB_INVALID()
            {
                return $"File size is less than {ConfigConstants.File.MAX_SIZE_FILE_IMAGE_MB.ToString()}MB";
            }

            public static string FILE_IMAGE_EXTENSION_INVALID()
            {
                return $"File extension is contain {string.Join(", ", Constants.EXTENSION_FILE_IMAGES)}";
            }

            public static string FILE_IMAGE_EXTENSION_AVATAR_INVALID()
            {
                return $"File extension is contain {string.Join(", ", Constants.EXTENSION_FILE_IMAGES_AVATAR)}";
            }

            public static string FILE_ZIP_SIZE_MB_INVALID()
            {
                return $"File size is less than {ConfigConstants.File.MAX_SIZE_FILE_ZIP.ToString()}MB";
            }

            public static string USERNAME_INVALID()
            {
                string message = "Username must be include";

                List<string> invalids = new List<string>();

                if (ConfigConstants.Password.NUMBER_MIN_LENGTH > 0)
                {
                    invalids.Add($"min length than or equal {ConfigConstants.UserName.MIN_LENGTH.ToString()}");
                }

                if (invalids.Count > 0)
                {
                    message += ": " + string.Join(", ", invalids);
                }

                return message;
            }

            public static string PASSWORD_INVALID()
            {
                string message = "Password must be include";

                List<string> invalids = new List<string>();

                if (ConfigConstants.Password.NUMBER_MIN_LENGTH > 0)
                {
                    invalids.Add($"min length than or equal {ConfigConstants.Password.NUMBER_MIN_LENGTH.ToString()}");
                }

                if (ConfigConstants.Password.WORD_UPPER_MIN_LENGTH > 0)
                {
                    invalids.Add($"min {ConfigConstants.Password.WORD_UPPER_MIN_LENGTH.ToString()} word upper");
                }

                if (ConfigConstants.Password.WORD_LOWER_MIN_LENGTH > 0)
                {
                    invalids.Add($"min {ConfigConstants.Password.WORD_LOWER_MIN_LENGTH.ToString()} word lower");
                }

                if (ConfigConstants.Password.SPECIAL_CHARACTER_MIN_LENGTH > 0)
                {
                    invalids.Add($"min {ConfigConstants.Password.NUMBER_MIN_LENGTH.ToString()} special character");
                }

                if (invalids.Count > 0)
                {
                    message += ": " + string.Join(", ", invalids);
                }

                return message;
            }
        }
    }
}
