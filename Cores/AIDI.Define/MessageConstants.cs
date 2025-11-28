using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class MessageConstants
    {
        public enum IsReads
        {
            NotSeen = 0,
            Seen = 1
        }

        public enum IsDeals
        {
            No = 0,
            Yes = 1
        }

        public enum Statues
        {
            Waiting = 0,
            Refuse = 1,
            Argee = 2,
            Cancel = 3,
            CancelTrip = 4,
            CancelSchedule = 5,
            RefuseCancelTrip = 6,
            ArgeeCancelTrip = 7,
            RefuseCancelSchedule = 8,
            ArgeeCancelSchedule = 9
        }

        public enum Types
        {
            Movement = 0,
            GoTogether = 1,
            Delivery = 2
        }

        public enum IsShows
        {
            No = 0,
            Yes = 1
        }

        public enum IsContents
        {
            BoxChat = 0,
            Content = 1
        }
    }
}
