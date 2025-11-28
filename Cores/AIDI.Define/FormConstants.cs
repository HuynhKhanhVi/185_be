using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class FormConstants
    {
        //1: Tat cả, 2:Ca nhan, 3: Phong ban
        public enum Personnal
        {
            All = 0,
            Personal = 1,
            Departmental = 2,
        }

        //1: Bao cao cong viec, 2: Y kien de xuat, 3: Don tu khac
        public enum Type
        {
            TaskReport = 1,
            Idea,
            OtherRequest
        }

        // 1: Nháp, 2: Có hiệu lực, 3:Đã hủy
        public enum Status
        {
            Draft = 1,
            Active = 2,
            Cancelled = 3
        }
    }

    //1: Đơn nháp, 2: Đã gửi, 3: Đã duyệt, 4: Từ chối
    public class FormHangdingConstants
    {
        public enum Status
        {
            Draft = 1,
            Sent = 2,
            Approved = 3,
            Rejected = 4
        }
    }
}