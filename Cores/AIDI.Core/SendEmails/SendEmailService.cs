using AIDI.Core.Providers;
using AIDI.Core.Utils;
using AIDI.JS.CloudCDNs;
using AIDI.JS.SendEmails;
using AIDI.Model.Config;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.Model.Systems.SendEmails;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.SendEmails
{
    public interface ISendEmailService
    {
        public Task<ResponseSendEmailModel> SendEmail(SendEmailJS sendEmailJS);
    }

    public class SendEmailService : ISendEmailService
    {
        private readonly IAppSettings _iAppSettings;
        private readonly IHttpContextAccessor _iHttpContextAccessor;

        public SendEmailService(IAppSettings iAppSettings, IHttpContextAccessor iHttpContextAccessor)
        {
            _iAppSettings = iAppSettings;
            _iHttpContextAccessor = iHttpContextAccessor;
        }

        public async Task<ResponseSendEmailModel> SendEmail(SendEmailJS sendEmailJS)
        {
            try
            {
                List<string> sendEmails = _iAppSettings.SendEmails;

                string token = _iHttpContextAccessor.HttpContext?.Request.Headers["Authorization"]
                            .ToString().Replace("Bearer ", "");

                ResponseSendEmailModel responseSendEmailModel = null;

                string result = null;

                for (int i = 0; i < sendEmails.Count; i++)
                {
                    try
                    {
                        using MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();

                        if (sendEmailJS.IsPostFile)
                        {
                            if (sendEmailJS.Files != null && sendEmailJS.Files.Count > 0)
                            {
                                foreach (IFormFile file in sendEmailJS.Files)
                                {
                                    await using Stream stream = file.OpenReadStream();

                                    StreamContent streamContent = new StreamContent(stream);

                                    streamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                                    multipartFormDataContent.Add(streamContent, "files", file.FileName); // Lưu ý name="files"
                                }
                            }
                        }
                        else
                        {
                            if (sendEmailJS.PathFiles != null && sendEmailJS.PathFiles.Count > 0)
                            {
                                string pathFilesJson = JsonConvert.SerializeObject(sendEmailJS.PathFiles);

                                multipartFormDataContent.Add(new StringContent(pathFilesJson), "PathFiles");
                            }
                        }

                        if (sendEmailJS.Tos != null && sendEmailJS.Tos.Count > 0)
                        {
                            foreach (string to in sendEmailJS.Tos)
                            {
                                multipartFormDataContent.Add(new StringContent(to), "Tos");
                            }
                        }

                        if (sendEmailJS.CCs != null && sendEmailJS.CCs.Count > 0)
                        {
                            foreach (string cc in sendEmailJS.CCs)
                            {
                                multipartFormDataContent.Add(new StringContent(cc), "CCs");
                            }
                        }

                        if (sendEmailJS.BCCs != null && sendEmailJS.BCCs.Count > 0)
                        {
                            foreach (string bcc in sendEmailJS.BCCs)
                            {
                                multipartFormDataContent.Add(new StringContent(bcc), "BCCs");
                            }
                        }

                        multipartFormDataContent.Add(new StringContent(sendEmailJS.Subject ?? ""), "Subject");
                        multipartFormDataContent.Add(new StringContent(sendEmailJS.Content ?? ""), "Content");
                        multipartFormDataContent.Add(new StringContent((sendEmailJS.From ?? "")), "From");
                        multipartFormDataContent.Add(new StringContent((sendEmailJS.IsBodyHTML).ToString()), "IsBodyHTML");

                        HttpClientHandler httpClientHandler = new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
                        };

                        using HttpClient httpClient = new HttpClient(httpClientHandler);

                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sendEmailJS.Token);

                        HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(sendEmails[i] + "/api/Email/SendEmail", multipartFormDataContent);

                        if (httpResponseMessage != null && httpResponseMessage.IsSuccessStatusCode)
                        {
                            Console.WriteLine("✅ Gửi thư thành công!");

                            result = await httpResponseMessage.Content.ReadAsStringAsync();

                            if (!string.IsNullOrEmpty(result))
                            {
                                responseSendEmailModel = JsonConvert.DeserializeObject<ResponseSendEmailModel>(result);

                                if (responseSendEmailModel != null)
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            string error = await httpResponseMessage.Content.ReadAsStringAsync();

                            Console.WriteLine("❌ Lỗi gửi thư: " + error);
                        }
                    }
                    catch { }
                }

                return responseSendEmailModel;
            }
            catch (Exception ex)
            {

            }

            return null;
        }
    }
}
