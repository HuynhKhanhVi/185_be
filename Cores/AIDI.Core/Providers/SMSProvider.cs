using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using AIDI.Model.Config;

namespace AIDI.Core.Providers
{
    public interface ISMSProvider
    {
        bool SendSMS(string phone, string content);
    }

    public class SMSProvider : ISMSProvider
    {
        private readonly IAppSettings _appSettings;
        public SMSProvider(IAppSettings appSettings)
        {
            _appSettings = appSettings;
        }

        public bool SendSMS(string phone, string content)
        {
            string accountSid = _appSettings.TwilioACCOUNTSID;
            if (accountSid == null || accountSid.Length < 20)
            {
                return false;
            }

            string authToken = _appSettings.TwilioAUTHTOKEN;
            if (authToken == null || authToken.Length < 10)
            {
                return false;
            }

            string phonesend = _appSettings.TwilioPhone;
            if (phonesend == null || phonesend.Length < 10)
            {
                return false;
            }

            string areaCode = "+84";

            //TwilioClient.Init(accountSid, authToken);
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                                            //| SecurityProtocolType.Tls11
                                            | SecurityProtocolType.Tls12;

            //PhoneNumber from = new PhoneNumber(phonesend);
            //PhoneNumber to;
            //to = new PhoneNumber(areaCode + phone);

            //var result = MessageResource.Create(
            //    to: to,
            //    from: from,
            //    body: content);

            return true;
        }
    }
}
