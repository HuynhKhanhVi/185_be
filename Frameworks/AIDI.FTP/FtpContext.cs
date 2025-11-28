using FluentFTP;
using System.IO;
using System.Threading.Tasks;

namespace AIDI.FTP
{
    public abstract class FtpContext : IRemoteFileSystemContext
    {
        protected IFtpClient FtpClient { get; set; }

        public void Connect()
        {
            FtpClient.Connect();
        }

        public void Disconnect()
        {
            FtpClient.Disconnect();
        }

        public void Dispose()
        {
            if (FtpClient != null && !FtpClient.IsDisposed)
            {
                FtpClient.Dispose();
            }
        }

        /*actions*/
        public bool FileExists(string filePath)
        {
            return FtpClient.FileExists(filePath);
        }

        public void DeleteFileIfExists(string filePath)
        {
            if (!FileExists(filePath))
            {
                FtpClient.DeleteFile(filePath);
            }
        }

        public void UploadFile(string localFilePath, string remoteFilePath)
        {
            FtpClient.UploadFile(localFilePath, remoteFilePath);
        }

        public async Task<FtpStatus> UploadAsync(Stream streamFile, string remoteFilePath)
        {
            try
            {
                //using (FileStream = new FileStream(path, FileMode.Append, FileAccess.Write))
                //{
                //    fileWriter = new StreamWriter(fileStream);
                //    fileWriter.AutoFlush = true;
                //    doubleWriter = new DoubleWriter(fileWriter, oldOut);
                //}

                FtpStatus ftpStatus = await FtpClient.UploadAsync(streamFile, remoteFilePath, FtpRemoteExists.Overwrite, true);
            }
            catch (FtpException ex)
            {
                throw;
            }

            return new FtpStatus();
        }

        public async Task<FtpStatus> UploadAsync(byte[] filedata, string remoteFilePath)
        {
            try
            {
                FtpStatus ftpStatus = await FtpClient.UploadAsync(filedata, remoteFilePath, FtpRemoteExists.Overwrite);

                return ftpStatus;
            }
            catch (FtpException ex)
            {
                throw ex;
            }
        }

        public bool DirectoryExists(string directoryPath)
        {
            return FtpClient.DirectoryExists(directoryPath);
        }

        public void CreateDirectoryIfNotExists(string directoryPath)
        {
            if (!DirectoryExists(directoryPath))
            {
                var tmp = FtpClient.CreateDirectory(directoryPath, true);
            }
        }

        public void DownloadFile(string localFilePath, string remoteFilePath)
        {
            FtpClient.DownloadFile(localFilePath, remoteFilePath);
        }

        public bool IsConnected()
        {
            return FtpClient.IsConnected;
        }

        public string GetWorkingDirectory()
        {
            return FtpClient.GetWorkingDirectory();
        }

        public void SetWorkingDirectory(string directoryPath)
        {
            FtpClient.SetWorkingDirectory(directoryPath);
        }

        public void SetRootAsWorkingDirectory()
        {
            SetWorkingDirectory("");
        }

        public abstract string ServerDetails();
    }
}
