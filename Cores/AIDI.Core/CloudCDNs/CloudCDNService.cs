using AIDI.JS.CloudCDNs;
using AIDI.JS.Files;
using AIDI.Model.Config;
using AIDI.Model.Systems.CloudCDNs;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Cms;
using SendGrid.Helpers.Mail.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.CloudCDNs
{
    public interface ICloudCDNService
    {
        public Task<ResponseUploadFileModel> UploadFile(UploadFileJS uploadFileJS);

        public Task<ResponseDeleteFileModel> DeleteFile(JS.CloudCDNs.DeleteFileJS deleteFileJS);

        Task<List<ResponseUploadFileModel>> UploadFiles(List<UploadFileJS> uploadFiles);

        public Task<ResponseCreateFileModel> CreateFile(CreateFileCloudJS createFileCloudJS);

        public Task<ResponseCloneFileModel> CloneFile(CloneFileJS cloneFileJS);
    }

    public class CloudCDNService : ICloudCDNService
    {
        private readonly IAppSettings _iAppSettings;
        private readonly IHttpContextAccessor _iHttpContextAccessor;

        public CloudCDNService(IAppSettings iAppSettings, IHttpContextAccessor iHttpContextAccessor) 
        {
            _iAppSettings = iAppSettings;
            _iHttpContextAccessor = iHttpContextAccessor;
        }

        public async Task<ResponseCloneFileModel> CloneFile(CloneFileJS cloneFileJS)
        {
            try
            {
                List<string> cloudCDNs = _iAppSettings.CloudCDNs;

                string token = _iHttpContextAccessor.HttpContext?.Request.Headers["Authorization"]
                            .ToString().Replace("Bearer ", "");

                ResponseCloneFileModel responseCloneFileModel = null;

                string result = null;

                for (int i = 0; i < cloudCDNs.Count; i++)
                {
                    try
                    {
                        string json = JsonConvert.SerializeObject(cloneFileJS);

                        StringContent stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                        HttpClientHandler httpClientHandler = new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
                        };

                        using HttpClient httpClient = new HttpClient(httpClientHandler);

                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", cloneFileJS.Token);

                        HttpRequestMessage httpRequestMessage = new HttpRequestMessage
                        {
                            Method = HttpMethod.Post,
                            RequestUri = new Uri(cloudCDNs[i] + "/api/File/Clone"),
                            Content = stringContent // Dữ liệu JSON ở body
                        };

                        HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);

                        if (httpResponseMessage != null && httpResponseMessage.IsSuccessStatusCode)
                        {
                            Console.WriteLine("✅ Sao chép tệp tin Cloud CDN thành công!");

                            result = await httpResponseMessage.Content.ReadAsStringAsync();

                            if (!string.IsNullOrEmpty(result))
                            {
                                responseCloneFileModel = JsonConvert.DeserializeObject<ResponseCloneFileModel>(result);

                                if (responseCloneFileModel != null)
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            string error = await httpResponseMessage.Content.ReadAsStringAsync();

                            Console.WriteLine("❌ Lỗi sao chép tệp tin Cloud CDN: " + error);
                        }
                    }
                    catch { }
                }

                return responseCloneFileModel;
            }
            catch (Exception ex)
            {

            }

            return null;
        }

        public async Task<ResponseCreateFileModel> CreateFile(CreateFileCloudJS createFileCloudJS)
        {
            try
            {
                List<string> cloudCDNs = _iAppSettings.CloudCDNs;

                string token = _iHttpContextAccessor.HttpContext?.Request.Headers["Authorization"]
                            .ToString().Replace("Bearer ", "");

                ResponseCreateFileModel responsCreateFileModel = null;

                string result = null;

                for (int i = 0; i < cloudCDNs.Count; i++)
                {
                    try
                    {
                        string json = JsonConvert.SerializeObject(createFileCloudJS); 

                        StringContent stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                        HttpClientHandler httpClientHandler = new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
                        };

                        using HttpClient httpClient = new HttpClient(httpClientHandler);

                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", createFileCloudJS.Token);

                        HttpRequestMessage httpRequestMessage = new HttpRequestMessage
                        {
                            Method = HttpMethod.Post,
                            RequestUri = new Uri(cloudCDNs[i] + "/api/File/Create"),
                            Content = stringContent // Dữ liệu JSON ở body
                        };

                        HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);

                        if (httpResponseMessage != null && httpResponseMessage.IsSuccessStatusCode)
                        {
                            Console.WriteLine("✅ Tạo tệp tin Cloud CDN thành công!");

                            result = await httpResponseMessage.Content.ReadAsStringAsync();

                            if (!string.IsNullOrEmpty(result))
                            {
                                responsCreateFileModel = JsonConvert.DeserializeObject<ResponseCreateFileModel>(result);

                                if (responsCreateFileModel != null)
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            string error = await httpResponseMessage.Content.ReadAsStringAsync();

                            Console.WriteLine("❌ Lỗi tạo tệp tin Cloud CDN: " + error);
                        }
                    }
                    catch { }
                }

                return responsCreateFileModel;
            }
            catch (Exception ex)
            {

            }

            return null;
        }

        public async Task<ResponseDeleteFileModel> DeleteFile(JS.CloudCDNs.DeleteFileJS deleteFileJS)
        {
            try
            {
                List<string> cloudCDNs = _iAppSettings.CloudCDNs;

                string token = _iHttpContextAccessor.HttpContext?.Request.Headers["Authorization"]
                            .ToString().Replace("Bearer ", "");

                ResponseDeleteFileModel responseDeleteFile = null;

                string result = null;

                for (int i = 0; i < cloudCDNs.Count; i++)
                {
                    try
                    {
                        string json = JsonConvert.SerializeObject(deleteFileJS); // deleteFileJS là object chứa PathFiles và Token
                        StringContent stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                        HttpClientHandler httpClientHandler = new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
                        };

                        using HttpClient httpClient = new HttpClient(httpClientHandler);

                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", deleteFileJS.Token);

                        HttpRequestMessage httpRequestMessage = new HttpRequestMessage
                        {
                            Method = HttpMethod.Delete,
                            RequestUri = new Uri(cloudCDNs[i] + "/api/File/Delete"),
                            Content = stringContent // Dữ liệu JSON ở body
                        };

                        HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);

                        if (httpResponseMessage != null && httpResponseMessage.IsSuccessStatusCode)
                        {
                            Console.WriteLine("✅ Xóa tệp tin Cloud CDN thành công!");

                            result = await httpResponseMessage.Content.ReadAsStringAsync();

                            if (!string.IsNullOrEmpty(result))
                            {
                                responseDeleteFile = JsonConvert.DeserializeObject<ResponseDeleteFileModel>(result);

                                if (responseDeleteFile != null)
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            string error = await httpResponseMessage.Content.ReadAsStringAsync();

                            Console.WriteLine("❌ Lỗi xóa tệp tin Cloud CDN: " + error);
                        }
                    }
                    catch { }
                }

                return responseDeleteFile;
            }
            catch (Exception ex)
            {

            }

            return null;
        }

        public async Task<ResponseUploadFileModel> UploadFile(UploadFileJS uploadFileJS)
        {
            try
            {
                List<string> cloudCDNs = _iAppSettings.CloudCDNs;

                string token = _iHttpContextAccessor.HttpContext?.Request.Headers["Authorization"]
                            .ToString().Replace("Bearer ", "");

                ResponseUploadFileModel responseUploadFile = null;

                string result = null; 

                for (int i = 0; i < cloudCDNs.Count; i++)
                {
                    try
                    {
                        using MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();

                        await using System.IO.Stream stream = uploadFileJS.File.OpenReadStream();

                        StreamContent streamContent = new StreamContent(stream);

                        streamContent.Headers.ContentType = new MediaTypeHeaderValue(uploadFileJS.File.ContentType);

                        multipartFormDataContent.Add(streamContent, "file", uploadFileJS.File.FileName);

                        multipartFormDataContent.Add(new StringContent(uploadFileJS.UserID ?? ""), "UserID");
                        multipartFormDataContent.Add(new StringContent(uploadFileJS.Folder ?? ""), "Folder");
                        multipartFormDataContent.Add(new StringContent((uploadFileJS.IsPrivate ?? false).ToString()), "IsPrivate");
                        multipartFormDataContent.Add(new StringContent((uploadFileJS.Type).ToString()), "Type");

                        HttpClientHandler httpClientHandler = new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
                        };

                        using HttpClient httpClient = new HttpClient(httpClientHandler);

                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", uploadFileJS.Token);

                        HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(cloudCDNs[i] + "/api/File/Upload", multipartFormDataContent);

                        if (httpResponseMessage != null && httpResponseMessage.IsSuccessStatusCode)
                        {
                            Console.WriteLine("✅ Upload Cloud CDN thành công!");

                            result = await httpResponseMessage.Content.ReadAsStringAsync();

                            if (!string.IsNullOrEmpty(result))
                            {
                                responseUploadFile = JsonConvert.DeserializeObject<ResponseUploadFileModel>(result);

                                if (responseUploadFile != null)
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            string error = await httpResponseMessage.Content.ReadAsStringAsync();

                            Console.WriteLine("❌ Lỗi upload Cloud CDN: " + error);
                        }
                    }
                    catch { }
                }

                return responseUploadFile;
            }
            catch (Exception ex)
            {

            }

            return null;
        }

        public async Task<List<ResponseUploadFileModel>> UploadFiles(List<UploadFileJS> uploadFiles)
        {
            var results = new List<ResponseUploadFileModel>();
            List<string> cloudCDNs = _iAppSettings.CloudCDNs;
            string token = _iHttpContextAccessor.HttpContext?.Request.Headers["Authorization"]
                        .ToString().Replace("Bearer ", "");

            // Mỗi file sẽ upload lên từng CDN, nhưng chỉ gọi DB 1 lần ở cuối (giả sử DB lưu kết quả sau khi upload xong hết)
            foreach (var uploadFileJS in uploadFiles)
            {
                ResponseUploadFileModel responseUploadFile = null;
                string result = null;

                for (int i = 0; i < cloudCDNs.Count; i++)
                {
                    try
                    {
                        using MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();
                        await using Stream stream = uploadFileJS.File.OpenReadStream();
                        StreamContent streamContent = new StreamContent(stream);
                        streamContent.Headers.ContentType = new MediaTypeHeaderValue(uploadFileJS.File.ContentType);
                        multipartFormDataContent.Add(streamContent, "file", uploadFileJS.File.FileName);

                        multipartFormDataContent.Add(new StringContent(uploadFileJS.UserID ?? ""), "UserID");
                        multipartFormDataContent.Add(new StringContent(uploadFileJS.Folder ?? ""), "Folder");
                        multipartFormDataContent.Add(new StringContent((uploadFileJS.IsPrivate ?? false).ToString()), "IsPrivate");
                        multipartFormDataContent.Add(new StringContent((uploadFileJS.Type).ToString()), "Type");

                        HttpClientHandler httpClientHandler = new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
                        };

                        using HttpClient httpClient = new HttpClient(httpClientHandler);
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", uploadFileJS.Token);

                        HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(cloudCDNs[i] + "/api/File/Upload", multipartFormDataContent);

                        if (httpResponseMessage != null && httpResponseMessage.IsSuccessStatusCode)
                        {
                            Console.WriteLine("✅ Upload Cloud CDN thành công!");
                            result = await httpResponseMessage.Content.ReadAsStringAsync();
                            if (!string.IsNullOrEmpty(result))
                            {
                                responseUploadFile = JsonConvert.DeserializeObject<ResponseUploadFileModel>(result);
                                if (responseUploadFile != null)
                                {
                                    results.Add(responseUploadFile);
                                    break;
                                }
                            }
                        }
                        else
                        {
                            string error = await httpResponseMessage.Content.ReadAsStringAsync();
                            Console.WriteLine("❌ Lỗi upload Cloud CDN: " + error);
                        }
                    }
                    catch { }
                }
            }
            return results;
        }
    }
}
