using AIDI.Define;
using AIDI.JS.CloudCDNs;
using AIDI.JS.OnlyOffices;
using AIDI.Model.Systems.PushNotifications;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.OnlyOffices
{
    public interface IOnlyOfficeService
    {
        public Task<bool> ReceiveCallback(OnlyOfficeReceiveCallBackJS onlyOfficeReceiveCallBackJS);
    }

    public class OnlyOfficeService : IOnlyOfficeService
    {
        private readonly IWebHostEnvironment _iWebHostEnvironment;

        public OnlyOfficeService(IWebHostEnvironment iWebHostEnvironment)
        {
            _iWebHostEnvironment = iWebHostEnvironment;
        }

        [HttpPost("ReceiveCallback")]
        public async Task<bool> ReceiveCallback(OnlyOfficeReceiveCallBackJS onlyOfficeReceiveCallBackJS)
        {
            if (onlyOfficeReceiveCallBackJS.Status == (int)OnlyOfficeConstants.Statuses.ForceSave)
            {
                if (!string.IsNullOrEmpty(onlyOfficeReceiveCallBackJS.Url))
                {
                    HttpClientHandler httpClientHandler = new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                    };

                    using HttpClient httpClient = new HttpClient(httpClientHandler);

                    httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("ONLYOFFICE", "1.0"));

                    byte[] fileBytes = await httpClient.GetByteArrayAsync(onlyOfficeReceiveCallBackJS.Url);

                    byte[] fileByte2s = fileBytes.ToArray();

                    string rootFolder = AppDomain.CurrentDomain.BaseDirectory;

                    string onlyOfficeFolder = Path.Combine(rootFolder, OnlyOfficeConstants.RootFolder);

                    DateTime now = DateTime.Now;

                    string onlyOfficeFolderUniqueKey = Path.Combine(onlyOfficeFolder, now.ToString("yyyy/MM/dd"), onlyOfficeReceiveCallBackJS.Key);

                    string onlyOfficeFolderUniqueKeyFile = Path.Combine(onlyOfficeFolderUniqueKey, OnlyOfficeConstants.FileFolder);

                    if (!Directory.Exists(onlyOfficeFolderUniqueKeyFile))
                    {
                        Directory.CreateDirectory(onlyOfficeFolderUniqueKeyFile);
                    }

                    string fileName = Path.Combine(onlyOfficeFolderUniqueKeyFile, $"{onlyOfficeReceiveCallBackJS.Key}_{new Random().Next(0, 100).ToString()}_{now.ToString("yyyy_MM_dd_HH_mm_ss")}.{onlyOfficeReceiveCallBackJS.FileType}");

                    string fileNameJson = Path.Combine(onlyOfficeFolderUniqueKey, $"{onlyOfficeReceiveCallBackJS.Key}.json");

                    string saveFilePath = Path.Combine(onlyOfficeFolderUniqueKey, fileName);

                    onlyOfficeReceiveCallBackJS.FilePath = saveFilePath;

                    string json = JsonConvert.SerializeObject(onlyOfficeReceiveCallBackJS);

                    await System.IO.File.WriteAllBytesAsync(saveFilePath, fileBytes);

                    System.IO.File.WriteAllTextAsync(fileNameJson, json);

                    List<FileInfo> files = Directory.GetFiles(onlyOfficeFolderUniqueKeyFile, $"*.{onlyOfficeReceiveCallBackJS.FileType}", SearchOption.TopDirectoryOnly).Select(f => new FileInfo(f))
                     .OrderByDescending(f => f.CreationTime)
                     .ToList();

                    if (files.Count > 1)
                    {
                        FileInfo newestFile = files.First();

                        foreach (FileInfo file in files.Skip(1))
                        {
                            try
                            {
                                file.Delete();

                                Console.WriteLine($"🗑 Đã xoá: {file.Name}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"❌ Lỗi khi xoá {file.Name}: {ex.Message}");
                            }
                        }

                        Console.WriteLine($"✅ Đã giữ lại file mới nhất: {newestFile.Name}");
                    }

                    string savePath = onlyOfficeReceiveCallBackJS.SavePath;

                    if (!string.IsNullOrEmpty(savePath))
                    {
                        string origialFolder = (onlyOfficeReceiveCallBackJS.IsPrivate ?? false) ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                        string rootPath = Path.Combine(origialFolder, (onlyOfficeReceiveCallBackJS.IsPrivate ?? false) ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic);

                        string savePathOld = Path.Combine(rootPath, savePath);

                        System.IO.File.WriteAllBytesAsync(savePathOld, fileByte2s);
                    }

                    Console.WriteLine($"✅ Tệp tin OnlyOffice đã được lưu tại: {saveFilePath}");

                    return true;
                }
            }

            return false;
        }
    }
}
