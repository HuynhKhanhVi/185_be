using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.CloudCDNs;
using AIDI.JS.SendEmails;
using AIDI.Model.Systems.CloudCDNs;
using FluentFTP.Helpers;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using MySqlX.XDevAPI.Relational;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AIDI.Core.Utils
{
    public static class FileUtil
    {
        public static FileConstants.Types GetFileType(string fileExtension)
        {
            if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == fileExtension) != null)
            {
                return FileConstants.Types.Video;
            }
            else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == fileExtension) != null)
            {
                return FileConstants.Types.Document;
            }
            else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == fileExtension) != null)
            {
                return FileConstants.Types.Sound;
            }
            else if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == fileExtension) != null)
            {
                return FileConstants.Types.Image;
            }
            else if (Constants.EXTENSION_FILE_3DS.FirstOrDefault(p => p == fileExtension) != null)
            {
                return FileConstants.Types.ThreeD;
            }

            return FileConstants.Types.None;
        }

        public static (long Start, long End)? ParseRangeHeader(string rangeHeader, long fileLength)
        {
            // Xử lý định dạng Range: bytes=0-1023
            string[] rangeValues = rangeHeader.Replace("bytes=", "").Split('-');

            long start = long.Parse(rangeValues[0]);

            long end = (rangeValues.Length > 1 && !string.IsNullOrEmpty(rangeValues[1])) ? long.Parse(rangeValues[1]) : fileLength - 1;

            if (end >= fileLength || start >= fileLength)
            {
                end = fileLength - 1;
            }

            return (start, end);
        }

        public static string GetContentType(string pathFile)
        {
            Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider fileExtensionContentTypeProvide = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();

            if (!fileExtensionContentTypeProvide.TryGetContentType(pathFile, out var contentType))
            {
                contentType = "application/octet-stream"; // default
            }

            return contentType;
        }

        public static UploadFileJS GetUploadFileModelToken(this HttpContext httpContext)
        {
            string token = httpContext?.Request.Headers["Authorization"]
    .ToString().Replace("Bearer ", "");

            return new UploadFileJS
            {
                Token = token
            };
        }

        public static CloneFileJS GetCloneFileModelToken(this HttpContext httpContext)
        {
            string token = httpContext?.Request.Headers["Authorization"]
    .ToString().Replace("Bearer ", "");

            return new CloneFileJS
            {
                Token = token
            };
        }

        public static CreateFileCloudJS GetCreateFileModelToken(this HttpContext httpContext)
        {
            string token = httpContext?.Request.Headers["Authorization"]
    .ToString().Replace("Bearer ", "");

            return new CreateFileCloudJS
            {
                Token = token
            };
        }

        public static SendEmailJS GetSendEmailModelToken(this HttpContext httpContext)
        {
            string token = httpContext?.Request.Headers["Authorization"]
    .ToString().Replace("Bearer ", "");

            return new SendEmailJS
            {
                Token = token
            };
        }

        public static async Task<Tuple<int, string>> GetThumbnailVideo(IFormFile iformFile, string rootTempFolder, string rootOutputFolder, string outputFolder, string ffmpegPath, string timestampCut = "00:00:01")
        {
            Tuple<int, string> result = null;

            string combineFolder = Path.Combine(rootOutputFolder, outputFolder);

            if (!Directory.Exists(combineFolder))
            {
                Directory.CreateDirectory(combineFolder);
            }

            DateTime now = DateTime.Now;

            string tempPathVideo = Path.Combine(rootTempFolder, $"{Guid.NewGuid()}{Path.GetExtension(iformFile.FileName)}");

            string fileName = iformFile.FileName;

            fileName = Path.GetFileNameWithoutExtension(fileName);

            fileName = fileName.RegexReplaceSpaceToUnderscore();

            string aliasFileName = now.ToString("yyyy_MM_dd_HH_mm_ss");

            string newFileName = $"{fileName}_thumbnail_{aliasFileName}.jpg";

            string outputImagePath = Path.Combine(combineFolder, newFileName);

            using (FileStream fileStream = new FileStream(tempPathVideo, FileMode.Create))
            {
                await iformFile.CopyToAsync(fileStream);
            }

            string arguments = $"-ss {timestampCut} -i \"{tempPathVideo}\" -vframes 1 -q:v 2 \"{outputImagePath}\"";

            ProcessStartInfo processStartInfo = new ProcessStartInfo
            {
                FileName = ffmpegPath,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using Process process = new Process { StartInfo = processStartInfo };

            if (process == null)
            {
                result = new Tuple<int, string>(-1, null);

                return result;
            }

            process.Start();

            string stdError = await process.StandardError.ReadToEndAsync();
            string stdOut = await process.StandardOutput.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                result = new Tuple<int, string>(-2, stdError);

                return result;
            }

            try
            {
                File.Delete(tempPathVideo);
            }
            catch { }

            result = new Tuple<int, string>(0, outputFolder + "/" + newFileName);

            return result;
        }

        public async static Task<Tuple<int, string>> GetThumbnail3D(IFormFile iformFile, string rootOutputFolder, string outputFolder, string pathFile3D, string blenderPath, string scriptGlbToThumbnail)
        {
            Tuple<int, string> result = null;

            string combineFolder = Path.Combine(rootOutputFolder, outputFolder);

            if (!Directory.Exists(combineFolder))
            {
                Directory.CreateDirectory(combineFolder);
            }

            DateTime now = DateTime.Now;

            string fileName = iformFile.FileName;

            fileName = Path.GetFileNameWithoutExtension(fileName);

            fileName = fileName.RegexReplaceSpaceToUnderscore();

            string aliasFileName = now.ToString("yyyy_MM_dd_HH_mm_ss");

            string newFileName = $"{fileName}_thumbnail_{aliasFileName}.jpg";

            string outputImagePath = Path.Combine(combineFolder, newFileName);

            Console.WriteLine(scriptGlbToThumbnail);
            Console.WriteLine(pathFile3D);
            Console.WriteLine(outputImagePath);

            string arguments = $"--background --python \"{scriptGlbToThumbnail}\" -- \"{pathFile3D}\" \"{outputImagePath}\"";

            ProcessStartInfo processStartInfo = new ProcessStartInfo
            {
                FileName = blenderPath,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using Process process = new Process { StartInfo = processStartInfo };

            if (process == null)
            {
                result = new Tuple<int, string>(-1, null);

                return result;
            }

            process.Start();

            string stdError = await process.StandardError.ReadToEndAsync();
            string stdOut = await process.StandardOutput.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                result = new Tuple<int, string>(-2, stdError);

                return result;
            }

            result = new Tuple<int, string>(0, outputFolder + "/" + newFileName);

            return result;
        }

        public static Tuple<string, string> SaveFileImage(IFormFile file, string rootFolder, string folder)
        {
            if (file != null)
            {
                string combineFolder = Path.Combine(rootFolder, folder);

                if (!Directory.Exists(combineFolder))
                {
                    Directory.CreateDirectory(combineFolder);
                }

                DateTime now = DateTime.Now;

                string fileName = file.FileName;

                string extension = Path.GetExtension(fileName);

                fileName = Path.GetFileNameWithoutExtension(fileName);

                fileName = fileName.RegexReplaceSpaceToUnderscore();

                string aliasFileName = now.ToString("yyyy_MM_dd_HH_mm_ss");

                string newFileName = $"{fileName}_{aliasFileName}{extension}";

                string filePath = Path.Combine(combineFolder, newFileName);

                FileStreamOptions fileStreamOptions = new FileStreamOptions
                {
                    Mode = FileMode.Create,
                    Access = FileAccess.Write,
                    Share = FileShare.None,
                    BufferSize = 8 * 1024 * 1024, // 4MB buffer (tùy máy, có thể tăng đến 8MB hoặc 16MB nếu RAM dư)
                    Options = FileOptions.Asynchronous | FileOptions.SequentialScan
                };

                using (Stream stream = new FileStream(filePath, fileStreamOptions))
                {
                    file.CopyTo(stream);
                }

                return new Tuple<string, string>(folder + "/" + newFileName, newFileName);
            }
            else
            {
                return null;
            }
        }

        public static bool CheckValidImage(IFormFile file)
        {
            if (file == null)
            {
                return false;
            }

            string extensionFile = Path.GetExtension(file.FileName);

            if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) == null)
            {
                return false;
            }

            return true;
        }

        public static bool CheckValidImageAvatar(IFormFile file)
        {
            if (file == null)
            {
                return false;
            }

            string extensionFile = Path.GetExtension(file.FileName);

            if (Constants.EXTENSION_FILE_IMAGES_AVATAR.FirstOrDefault(p => p == extensionFile) == null)
            {
                return false;
            }

            return true;
        }

        public static string GetExtension(IFormFile file)
        {
            string extensionFile = Path.GetExtension(file.FileName);

            return extensionFile.Replace(".", "");
        }

        public static bool CheckValidImage(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return false;
            }

            string extensionFile = Path.GetExtension(fileName);

            if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) == null)
            {
                return false;
            }

            return true;
        }

        public static double GetSizeMB(IFormFile file)
        {
            if (file == null)
            {
                return 0;
            }

            return GetSizeMB(file.Length);
        }

        public static long GetSizeKB(IFormFile file)
        {
            if (file == null)
            {
                return 0;
            }

            return GetSizeKB(file.Length);
        }

        public static long GetSizeKB(long sizeByte)
        {
            return sizeByte / 1024;
        }

        public static long GetSizeMB(long sizeByte)
        {
            return sizeByte / 1048576;
        }

        public static bool CheckSizeFileStorage(IFormFile file)
        {
            if (file == null)
            {
                return false;
            }

            double sizeFile = GetSizeMB(file);

            return sizeFile <= ConfigConstants.File.MAX_SIZE_FILE_IMAGE_MB;
        }

        public static bool CheckSizeImage(IFormFile file)
        {
            if (file == null)
            {
                return false;
            }

            double sizeFile = GetSizeMB(file);

            return sizeFile <= ConfigConstants.File.MAX_SIZE_FILE_IMAGE_MB;
        }

        public static bool CheckSizeSound(IFormFile file)
        {
            if (file == null)
            {
                return false;
            }

            double sizeFile = GetSizeMB(file);

            return sizeFile <= ConfigConstants.File.MAX_SIZE_FILE_SOUND_MB;
        }

        public static bool CheckSizeVideo(IFormFile file)
        {
            if (file == null)
            {
                return false;
            }

            double sizeFile = GetSizeMB(file);

            return sizeFile <= ConfigConstants.File.MAX_SIZE_FILE_VIDEO_MB;
        }

        public static bool CheckSizeDocument(IFormFile file)
        {
            if (file == null)
            {
                return false;
            }

            double sizeFile = GetSizeMB(file);

            return sizeFile <= ConfigConstants.File.MAX_SIZE_FILE_DOCUMENT_MB;
        }

        public static bool CheckSize3D(IFormFile file)
        {
            if (file == null)
            {
                return false;
            }

            double sizeFile = GetSizeMB(file);

            return sizeFile <= ConfigConstants.File.MAX_SIZE_FILE_3D_MB;
        }

        public static bool CheckSizeZip(IFormFile file)
        {
            if (file == null)
            {
                return false;
            }

            double sizeFile = GetSizeMB(file);

            return sizeFile <= ConfigConstants.File.MAX_SIZE_FILE_ZIP;
        }

        public static string CheckValidateAllFile(List<IFormFile> files)
        {
            if (files == null || files.Count <= 0)
            {
                return LanguageConstants.KeyFiles.Calendar.FileEmpty;
            }
            else
            {
                string extensionFile = "";

                for (int i = 0; i < files.Count(); i++)
                {
                    extensionFile = Path.GetExtension(files[i].FileName);

                    if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                    {
                        if (!FileUtil.CheckSizeImage(files[i]))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                            return message;
                        }
                    }
                    else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                    {
                        if (!FileUtil.CheckSizeSound(files[i]))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                            return message;
                        }
                    }
                    else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                    {
                        if (!FileUtil.CheckSizeVideo(files[i]))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                            return message;
                        }
                    }
                    else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                    {
                        if (!FileUtil.CheckSizeDocument(files[i]))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                            return message;
                        }
                    }
                    else
                    {
                        string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                        return message;
                    }
                }

                return "Sucess";
            }  
        }
    }
}
