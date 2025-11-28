using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class BorrowAssetConstants
    {
        public enum Statues
        {
            Requested = 0,
            Verified = 1,
            Refuse = 2,
            RequestPay = 3,
            Paid = 4,
            RefusePay = 5
        }
    }
}
