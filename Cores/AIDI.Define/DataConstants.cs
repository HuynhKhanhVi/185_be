using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class DataConstants
    {
        public enum SMS_PROVIDERS
        {
            Twilio = 0
        }

        public enum PAYMENT_METHODS
        {
            Credit = 0,
            Bank = 1
        }

        public enum GATEWAY_PARTNERS
        {
            Stripe = 0
        }
    }
}
