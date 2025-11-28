using FluentFTP;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AIDI.FTP
{
    public interface IRemoteFileSystemContext : IFileSystem, IDisposable
    {
        bool IsConnected();

        void Connect();

        void Disconnect();

        string GetWorkingDirectory();

        void SetWorkingDirectory(string path);

        void SetRootAsWorkingDirectory();

        // void CreateDirectoryIfNotExists(string directoryPath);

        void UploadFile(string localFilePath, string remoteFilePath);

        Task<FtpStatus> UploadAsync(Stream streamFile, string remoteFilePath);

        Task<FtpStatus> UploadAsync(byte[] filedata, string remoteFilePath);

        void DownloadFile(string localFilePath, string remoteFilePath);

        string ServerDetails();
    }
}
