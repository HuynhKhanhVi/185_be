using AIDI.Model.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Twilio.Types;
using Twilio;
using AIDI.Model.Systems.Twilios;
using Twilio.Rest.Api.V2010.Account;

namespace AIDI.Core.Providers
{
    public interface ITwilioProvider
    {
        TwilloResponseModel SendSMS(string phoneNumberTo, string content, string twilloAccountSID, string twilloAuthToken, string twilloPhone);
    }

    public class TwilioProvider : ITwilioProvider
    {
        private readonly IAppSettings _appSettings;

        public TwilioProvider(IAppSettings appSettings)
        {
            _appSettings = appSettings;
        }

        public TwilloResponseModel SendSMS(string phoneNumberTo, string content, string twilloAccountSID, string twilloAuthToken, string twilloPhone)
        {
            TwilloResponseModel twilloResponseModel = new TwilloResponseModel();

            twilloResponseModel.IsSuccess = false;

            try
            {
                string accountSID = twilloAccountSID;

                if (accountSID == null || accountSID.Length < 20)
                {
                    return twilloResponseModel;
                }

                string authToken = twilloAuthToken;

                if (authToken == null || authToken.Length < 10)
                {
                    return twilloResponseModel;
                }

                string phoneNumberFrom = twilloPhone;

                if (phoneNumberFrom == null || phoneNumberFrom.Length < 10)
                {
                    return twilloResponseModel;
                }

                //TwilioClient.Init(accountSID, authToken);

                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls //| SecurityProtocolType.Tls11
                //                                | SecurityProtocolType.Tls12;

                //PhoneNumber twilioPhoneNumberFrom = new PhoneNumber(phoneNumberFrom);

                //PhoneNumber twilioPhoneNumberTo = new PhoneNumber(phoneNumberTo);

                //MessageResource messageResource = MessageResource.Create(
                //    to: twilioPhoneNumberTo,
                //    from: twilioPhoneNumberFrom,
                //    body: content);

                //twilloResponseModel.IsSuccess = (messageResource.ErrorCode != null || !string.IsNullOrEmpty(messageResource.ErrorMessage)) ? false : true;

                //twilloResponseModel.MessageResource = messageResource;

                return twilloResponseModel;
            }
            catch
            {
                return twilloResponseModel;
            }
        }
    }
}
