using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using AIDI.FTP;
using AIDI.Model.Config;
using System.Net;
using AIDI.Model.Systems.UploadFile;
using static AIDI.Define.Constants;
using AIDI.Core.Utils;

namespace AIDI.Core.Providers
{
    public interface IFileProvider
    {
        Task<string> UploadFileAsync(IEnumerable<IFormFile> files, string pathRoot, bool isRandomFileName = false, bool isExtraDomainName = false);

        Task<UploadFileResponseModel> UploadFile2Async(IEnumerable<IFormFile> files, string pathRoot, bool isRandomFileName = false, bool isExtraDomainName = false);

        UploadFileResponseModel SaveFile2(IEnumerable<IFormFile> files, string pathRoot, bool isRandomFileName = false, bool isExtraDomainName = false);

        string SaveFile(IEnumerable<IFormFile> files, string pathRoot, bool isRandomFileName = false, bool isExtraDomainName = false);
        /// <summary>
        /// convert to WebP
        /// </summary>
        /// <param name="file"></param>
        /// <param name="pathRoot"></param>
        /// <returns></returns>
        // Task<string> UploadFileAsync(string file, string pathRoot);

        void Delete(string filename, string pathRoot);

        void Delete(string fileOld, string fileNew, string pathRoot);
    }

    public class FileProvider : IFileProvider
    {
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IFtp _ftp;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUrlUtil _urlUtil;

        public FileProvider(IHostingEnvironment hostingEnvironment, IFtp ftp, IHttpContextAccessor httpContextAccessor, IUrlUtil urlUtil)
        {
            _hostingEnvironment = hostingEnvironment;
            _ftp = ftp;
            _httpContextAccessor = httpContextAccessor;
            _urlUtil = urlUtil;
        }

        public async Task<string> UploadFileAsync(IEnumerable<IFormFile> files, string pathRoot, bool isRandomFileName = false, bool isExtraDomainName = false)
        {
            string path = "";
            string result = "";
            string filename = "";

            if (files == null)
            {
                return "";
            }

            var lsFiles = files.ToList();

            if (lsFiles.Count > 0)
            {
                RemoteSystemSetting remoteSystemSetting =
                    new RemoteSystemSetting
                    {
                        Host = _ftp.ftpUrl,
                        Port = _ftp.ftpPort,
                        UserName = _ftp.ftpUser,
                        Password = _ftp.ftpPass
                    };

                IRemoteFileSystemContext remote = new FtpProvider(remoteSystemSetting);

                var ftpRoot = _ftp.ftpUrl + ":" + _ftp.ftpPort;

                remote.Connect();

                if (!remote.IsConnected())
                {
                    return "Không thể kết nối đến server lưu trữ file";
                }

                remote.SetRootAsWorkingDirectory();

                foreach (var file in lsFiles)
                {
                    if (file.Length > 0)
                    {
                        byte[] buffer;

                        using (var ms = new MemoryStream())
                        {
                            file.CopyTo(ms);

                            var fileBytes = ms.ToArray();

                            buffer = ms.GetBuffer();
                        }

                        path = "/" + pathRoot;

                        remote.CreateDirectoryIfNotExists(path);

                        remote.SetWorkingDirectory(path);

                        string contentType = file.ContentType.Split('/')[1];

                        filename = DateTime.Now.ToString("yyy-MM-dd-hh-mm-ss-fff");

                        if (isRandomFileName)
                        {
                            filename += "_" + Guid.NewGuid().ToString();
                        }

                        filename += "." + contentType;

                        FluentFTP.FtpStatus tmp = await remote.UploadAsync(buffer, path + "/" + filename);

                        if (tmp != FluentFTP.FtpStatus.Success)
                        {
                            return "không thể lưu file";
                        }

                        if (isExtraDomainName)
                        {
                            filename = _ftp.ftpHost + path + "/" + filename;
                        }

                        result += filename + ";";
                    }
                }

                remote.Disconnect();

                result = result.TrimEnd(';');
            }

            return result;
        }

        public void Delete(string fileNames, string pathRoot)
        {
            try
            {
                if (!string.IsNullOrEmpty(fileNames))
                {
                    string[] _fileNames = fileNames.Split(';');

                    //RemoteSystemSetting remoteSystemSetting =
                    //        new RemoteSystemSetting
                    //        {
                    //            Host = _ftp.ftpUrl,
                    //            Port = _ftp.ftpPort,
                    //            UserName = _ftp.ftpUser,
                    //            Password = _ftp.ftpPass
                    //        };
                    //IRemoteFileSystemContext remote = new FtpProvider(remoteSystemSetting);

                    // var ftpRoot = _ftp.ftpUrl + ":" + _ftp.ftpPort;

                    // remote.Connect();

                    // remote.SetWorkingDirectory(pathRoot);

                    string[] splitFileName;
                    string fileName = "";

                    for (int i = 0; i < _fileNames.Length; i++)
                    {
                        splitFileName = _fileNames[i].Split('/');

                        if (splitFileName.Length > 0)
                        {
                            fileName = splitFileName[splitFileName.Length - 1];

                            if (!string.IsNullOrEmpty(fileName))
                            {
                                // remote.DeleteFileIfExists(pathRoot + "/" + fileName);

                                FtpWebRequest ftpWebRequest = (FtpWebRequest)WebRequest.Create(_ftp.ftpUrl + ":" + _ftp.ftpPort.ToString() + "/" + pathRoot + "/" + fileName);

                                ftpWebRequest.Method = WebRequestMethods.Ftp.DeleteFile;

                                ftpWebRequest.Credentials = new NetworkCredential(_ftp.ftpUser, _ftp.ftpPass);

                                using (FtpWebResponse ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse())
                                {
                                    string response = ftpWebResponse.StatusDescription;

                                    ftpWebResponse.Close();
                                }

                                ftpWebRequest.Abort();
                            }
                        }
                    }
                }
            }
            catch
            {

            }
        }

        public void Delete(string fileOld, string fileNew, string pathRoot)
        {
            try
            {
                string[] arrIo = (fileOld ?? "").Split(";");

                string[] arrIn = (fileNew ?? "").Split(";");

                string delete = string.Join(";", arrIo.Where(x => !arrIn.Any(y => y == x)).ToArray()) ?? "";

                Delete(delete, pathRoot);
            }
            catch { }
        }

        public async Task<UploadFileResponseModel> UploadFile2Async(IEnumerable<IFormFile> files, string pathRoot, bool isRandomFileName, bool isExtraDomainName)
        {
            UploadFileResponseModel uploadFileResponseModel = new UploadFileResponseModel();

            try
            {
                string path = "";
                string filename = "";
                List<string> pathFiles = new List<string>();
                List<string> pathDomainFiles = new List<string>();

                if (files == null)
                {
                    uploadFileResponseModel.Status = -1;

                    uploadFileResponseModel.Message = "Tệp tin không hợp lệ";

                    return uploadFileResponseModel;
                }

                List<IFormFile> listFile = files.ToList();

                if (listFile.Count > 0)
                {
                    RemoteSystemSetting remoteSystemSetting =
                        new RemoteSystemSetting
                        {
                            Host = _ftp.ftpUrl,
                            Port = _ftp.ftpPort,
                            UserName = _ftp.ftpUser,
                            Password = _ftp.ftpPass
                        };

                    IRemoteFileSystemContext remoteFileSystemContext = new FtpProvider(remoteSystemSetting);

                    remoteFileSystemContext.Connect();

                    if (!remoteFileSystemContext.IsConnected())
                    {
                        uploadFileResponseModel.Status = -2;

                        uploadFileResponseModel.Message = "Không thể kết nối đến máy chủ lưu trữ tệp tin";

                        return uploadFileResponseModel;
                    }

                    remoteFileSystemContext.SetRootAsWorkingDirectory();

                    foreach (IFormFile file in listFile)
                    {
                        if (file.Length > 0)
                        {
                            byte[] buffer;

                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                file.CopyTo(memoryStream);

                                byte[] fileBytes = memoryStream.ToArray();

                                buffer = memoryStream.GetBuffer();
                            }

                            path = "/" + pathRoot;

                            remoteFileSystemContext.CreateDirectoryIfNotExists(path);

                            remoteFileSystemContext.SetWorkingDirectory(path);

                            string contentType = file.ContentType.Split('/')[1];

                            filename = DateTime.Now.ToString("yyy-MM-dd-hh-mm-ss-fff");

                            if (isRandomFileName)
                            {
                                filename += "_" + Guid.NewGuid().ToString();
                            }

                            filename += "." + contentType;

                            FluentFTP.FtpStatus ftpStatus = await remoteFileSystemContext.UploadAsync(buffer, path + "/" + filename);

                            if (ftpStatus != FluentFTP.FtpStatus.Success)
                            {
                                uploadFileResponseModel.Status = -3;

                                uploadFileResponseModel.Message = "Không thể lưu tệp tin";

                                return uploadFileResponseModel;
                            }

                            pathFiles.Add(filename);

                            if (isExtraDomainName)
                            {
                                filename = _ftp.ftpHost + path + "/" + filename;

                                pathDomainFiles.Add(filename);
                            }
                        }
                    }

                    uploadFileResponseModel.Message = "Tải tệp tin thành công";

                    uploadFileResponseModel.Status = 0;

                    uploadFileResponseModel.PathFiles = pathFiles;

                    uploadFileResponseModel.PathDomainFiles = pathDomainFiles;

                    remoteFileSystemContext.Disconnect();
                }
                else
                {
                    uploadFileResponseModel.Status = -4;

                    uploadFileResponseModel.Message = "Không có tệp tin để đẩy lên";
                }

                return uploadFileResponseModel;
            }
            catch (Exception ex)
            {
                uploadFileResponseModel.Status = -99;

                uploadFileResponseModel.Message = ex.Message;

                return uploadFileResponseModel;
            }
        }

        public UploadFileResponseModel SaveFile2(IEnumerable<IFormFile> files, string pathRoot, bool isRandomFileName = false, bool isExtraDomainName = false)
        {
            UploadFileResponseModel uploadFileResponseModel = new UploadFileResponseModel();

            try
            {
                string folerPath = System.IO.Path.Combine(_hostingEnvironment.WebRootPath, pathRoot);

                if (!Directory.Exists(folerPath))
                {
                    Directory.CreateDirectory(folerPath);
                }

                string filePath = "";
                string contentType = "";
                string filename = "";
                List<string> pathFiles = new List<string>();
                List<string> pathDomainFiles = new List<string>();

                foreach (IFormFile file in files)
                {
                    contentType = file.ContentType.Split('/')[1];

                    filename = DateTime.Now.ToString("yyy-MM-dd-hh-mm-ss-fff");

                    if (isRandomFileName)
                    {
                        filename += "_" + Guid.NewGuid().ToString();
                    }

                    filename += "." + contentType;

                    filePath = System.IO.Path.Combine(folerPath, filename);

                    using (FileStream fileStream = System.IO.File.Create(filePath))
                    {
                        file.CopyTo(fileStream);

                        pathFiles.Add(filename);

                        if (isExtraDomainName)
                        {
                            filename = _urlUtil.GetCurrentDomain() + "/" + pathRoot + "/" + filename;

                            pathDomainFiles.Add(filename);
                        }
                    }
                }

                uploadFileResponseModel.Status = 0;

                uploadFileResponseModel.Message = "Tải tệp tin thành công";

                uploadFileResponseModel.PathFiles = pathFiles;

                return uploadFileResponseModel;
            }
            catch (Exception ex)
            {
                uploadFileResponseModel.Status = -99;

                uploadFileResponseModel.Message = ex.Message;

                return uploadFileResponseModel;
            }
        }

        string IFileProvider.SaveFile(IEnumerable<IFormFile> files, string pathRoot, bool isRandomFileName, bool isExtraDomainName)
        {
            try
            {
                string folerPath = System.IO.Path.Combine(_hostingEnvironment.WebRootPath, pathRoot);

                if (!Directory.Exists(folerPath))
                {
                    Directory.CreateDirectory(folerPath);
                }

                string filePath = "";
                string contentType = "";
                string filename = "";
                List<string> results = new List<string>();

                foreach (IFormFile file in files)
                {
                    contentType = file.ContentType.Split('/')[1];

                    filename = DateTime.Now.ToString("yyy-MM-dd-hh-mm-ss-fff");

                    if (isRandomFileName)
                    {
                        filename += "_" + Guid.NewGuid().ToString();
                    }

                    filename += "." + contentType;

                    filePath = System.IO.Path.Combine(folerPath, filename);

                    using (FileStream fileStream = System.IO.File.Create(filePath))
                    {
                        file.CopyTo(fileStream);

                        if (isExtraDomainName)
                        {
                            filename = _urlUtil.GetCurrentDomain() + "/" + pathRoot + "/" + filename;
                        }

                        results.Add(filename);
                    }
                }

                return string.Join(";", results);
            }
            catch
            {
                return "";
            }
        }
    }
}
