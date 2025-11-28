using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class ChatUserConstants
    {
        public enum Role
        {
            Leader = 1, //trưởng nhóm
            ViceLeader, //Phó nhóm
            Member // Thành viên
        }

    }

    public class ChatConstants
    {
        public enum Type
        {
            Private = 1,
            Group, //chat nhóm
        }
    }

    public class ChatMessageConstants
    {
        public enum MessageType
        {
            Text = 1,
            ImageOrVideo,
            Link,
            File,
            Event,
            Unsend,
            Pin,
            Unpin
        }

        public enum EventType
        {
            //1: Ghi chú, 2: Bình chọn, 3: Nhắc hẹn
            Note = 1,
            Vote,
            Remind,
        }
    }

    public class ChatAwaitConfirmConstants
    {
        public enum Status
        {
            Waiting = 1,
            Accepted,
            Rejected
        }
    }

    public class ChatRemindConstants
    {
        public enum RepeatType
        {
            NotRepeat = 1,
            Daily,
            Weekly,
            Monthly
        }
    }
}