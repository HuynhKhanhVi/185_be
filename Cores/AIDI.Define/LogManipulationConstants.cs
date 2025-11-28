using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class LogManipulationConstants
    {
        public static class Content
        {
            public class PlanTrip
            {
                public static string Delete(string userName, string id)
                {
                    return $"Tài khoản {userName} xóa kế hoạch {id}";
                }

                public static string Create(string userName, string id)
                {
                    return $"Tài khoản {userName} tạo kế hoạch {id}";
                }
            }

            public static string ChangePassword(string userName)
            {
                return $"Tài khoản {userName} đổi mật khẩu";
            }

            public static string UpdateInfo(string userName)
            {
                return $"Tài khoản {userName} cập nhật thông tin tài khoản";
            }
        }

        public static class Type
        {
            public class PlanTrip
            {
                public static string Delete = "DeletePlanTrip";

                public static string Create = "CreatePlanTrip";
            }

            public static string ChangePassword = "ChangePassword";
        }
    }
}
