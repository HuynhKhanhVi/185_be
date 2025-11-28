namespace AIDI.Define
{
    public class ApiServerContanst
    {
        public static string _DELETE = "/Delete";
        public static string _UPDATE = "/Update";
        public static string _CHANGE_PASSWORD = "/ChangePassword";
        public static string _FORGOT_PASSWOR = "/forgot-password";
        public static string _RESET_PASSWORD = "/reset-password";


        public static string USER = "api/User";

        public static string USER_DELETE = USER + _DELETE;
        public static string USER_UPDATE = USER + _UPDATE;
        public static string USER_CHANGE_PASSWORD = USER + _CHANGE_PASSWORD;
        public static string USER_FORGOT_PASSWORD = USER + _FORGOT_PASSWOR;
        public static string USER_RESET_PASSWORD = USER + _RESET_PASSWORD;
    }
}
