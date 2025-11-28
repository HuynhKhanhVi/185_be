using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class TransactionLogConstants
    {
        public enum Statuses
        {
            WaitingHandle = 0,
            Successfully = 1,
            Failure = 2
        }

        public enum TransactionTypes
        {
            CashInAccount = 0,
            CashOutPostScheduleFindCustomer = 1,
            CashOutPostScheduleFindDriver = 2,
            BuyPackage = 3,
            PostScheduleAd = 4,
            PutPostScheduleAd = 5,
            CashOutDeposit = 6,
            RefundDeposit = 7
        }
    }
}
