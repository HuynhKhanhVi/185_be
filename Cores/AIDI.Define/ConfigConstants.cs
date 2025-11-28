using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class ConfigConstants
    {
        public class Configs
        {
            public static int KeepAliveTimeoutMinute = 60;

            public static int RequestHeadersTimeoutMinute = 60;

            public static int TimeoutMinute = 60;

            public const int RequestTimeoutMinute = 60;
        }

        public class Files
        {
            public static string FolderUploadPrivate = "uploadPrivates";

            public static string FolderUploadPublic = "uploads";
        }

        public class SendCode
        {
            public static int LengthGmailCodeDeleteFolder = 6;
        }

        public class Language
        {
            public static string TranslateKeyHeader = "language_translate";
        }

        public class HeaderRequest
        {
            public static string DeviceIDKey = "device_id";

            public static string DeviceNameKey = "device_name";

            public static string SystemVersionKey = "system_version";

            public static string SystemOSKey = "system_os";

            public static string BuildIDKey = "build_id";

            public static string AppVersionKey = "app_version";
        }

        public class User
        {
            public static int EXPIRED_LOGIN_DAY = 7;

            public static CacheTimes CacheRefreshToken = CacheTimes.OneWeek;

            public static int CacheBlock = 60 * 15;

            public static int MaxTimeWrongPassword = 5;

            public static int BlockTemporaryMinuteWrongPassword = 30;
        }

        public static string[] VIETNAMESE_SIGNS = new string[]
        {

            "aAeEoOuUiIdDyY",
            "áàạảãâấầậẩẫăắằặẳẵ",
            "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
            "éèẹẻẽêếềệểễ",
            "ÉÈẸẺẼÊẾỀỆỂỄ",
            "óòọỏõôốồộổỗơớờợởỡ",
            "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
            "úùụủũưứừựửữ",
            "ÚÙỤỦŨƯỨỪỰỬỮ",
            "íìịỉĩ",
            "ÍÌỊỈĨ",
            "đ",
            "Đ",
            "ýỳỵỷỹ",
            "ÝỲỴỶỸ"
        };

        public class File
        {
            public static long MAX_SIZE_FILE_IMAGE_MB = 500;

            public static long MAX_SIZE_FILE_SOUND_MB = 500;

            public static long MAX_SIZE_FILE_VIDEO_MB = 1000;

            public static long MAX_SIZE_FILE_DOCUMENT_MB = 500;

            public const long MAX_SIZE_FILE_3D_MB = 5000;

            public const long MAX_SIZE_FILE_ZIP = 5000;

        }

        public class UserName
        {
            public static int MIN_LENGTH = 6;
        }

        public class Password
        {
            public static int MIN_LENGTH = 6;

            public static int NUMBER_MIN_LENGTH = 0;

            public static int WORD_UPPER_MIN_LENGTH = 0;

            public static int WORD_LOWER_MIN_LENGTH = 0;

            public static int SPECIAL_CHARACTER_MIN_LENGTH = 0;
        }

        public static string KEY_CRYPTO = "DepartmentOfCulture";

        public static readonly string ALIAS_LOG_SERVER_ERROR = "log_server_error";

        public static readonly string ALIAS_LOG_REQUEST = "log_request";

        public static readonly string PUSH_NOTIFICATION_FCM_API = "https://fcm.googleapis.com/fcm/send";

        public static readonly string FIND_TAX_CODE_API = "https://tracuumst.com/tim-kiem?q={taxCode}&s=auto";

        public static readonly string FIND_TAX_CODE_API_2 = "http://vacom.vn/Ma-so-thue-doanh-nghiep";

        public static readonly string USER_GOOGLE_API = "https://www.googleapis.com/oauth2/v1/userinfo?access_token={accessToken}";

        public class UserClaim
        {
            public static string Id = "1";
        }

        public static int USER_CODE_LENGTH = 5;
    }
}
