using AIDI.Define;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Logs.LogServers
{
    public class LogServerService
    {
        public static void LogError(string message)
        {
            try
            {
                DateTime currentDateTime = DateTime.Now;

                string pathFolderLogServer = PathConstant.FOLDER_LOG_SERVER + "/" + PathConstant.FOLDER_LOG_SERVER_ERROR;

                string year = currentDateTime.Year.ToString();
                string month = currentDateTime.Month.ToString();
                string day = currentDateTime.Day.ToString();
                string hour = currentDateTime.Hour.ToString();
                string minute = currentDateTime.Minute.ToString();
                string second = currentDateTime.Second.ToString();

                month = month.Length == 1 ? "0" + month : month;
                day = day.Length == 1 ? "0" + day : day;
                hour = hour.Length == 1 ? "0" + hour : hour;
                minute = minute.Length == 1 ? "0" + minute : minute;
                second = second.Length == 1 ? "0" + second : second;

                pathFolderLogServer = Path.Combine(AppContext.BaseDirectory, pathFolderLogServer + $"{year}/{month}");

                if (!Directory.Exists(pathFolderLogServer))
                {
                    Directory.CreateDirectory(pathFolderLogServer);
                }

                string pathFile = pathFolderLogServer + "/" + $"{day}_{ConfigConstants.ALIAS_LOG_SERVER_ERROR}.txt";

                using (FileStream fileStream = new FileStream(pathFile, FileMode.Append))
                {
                    using (StreamWriter streamWriter = new StreamWriter(fileStream))
                    {
                        streamWriter.WriteLine(($"[{year}/{month}/{day} {hour}:{minute}:{second}] -> " + message));

                        streamWriter.Close();
                    }

                    fileStream.Close();
                }
            }
            catch
            {

            }
        }

        public static void LogInfo(string message)
        {
            try
            {
                DateTime currentDateTime = DateTime.Now;

                string pathFolderLogServer = PathConstant.FOLDER_LOG_SERVER + "/" + PathConstant.FOLDER_LOG_SERVER_INFO;

                if (!Directory.Exists(pathFolderLogServer))
                {
                    Directory.CreateDirectory(pathFolderLogServer);
                }

                string year = currentDateTime.Year.ToString();
                string month = currentDateTime.Month.ToString();
                string day = currentDateTime.Day.ToString();
                string hour = currentDateTime.Hour.ToString();
                string minute = currentDateTime.Minute.ToString();
                string second = currentDateTime.Second.ToString();

                month = month.Length == 1 ? "0" + month : month;
                day = day.Length == 1 ? "0" + day : day;
                hour = hour.Length == 1 ? "0" + hour : hour;
                minute = minute.Length == 1 ? "0" + minute : minute;
                second = second.Length == 1 ? "0" + second : second;

                string pathFile = pathFolderLogServer + "/" + $"{day}_{month}_{year}_{ConfigConstants.ALIAS_LOG_SERVER_ERROR}.txt";

                using (FileStream fileStream = new FileStream(pathFile, FileMode.Append))
                {
                    using (StreamWriter streamWriter = new StreamWriter(fileStream))
                    {
                        streamWriter.WriteLine(($"{hour}:{minute}:{second} {day}/{month}/{year} -> " + message));

                        streamWriter.Close();
                    }

                    fileStream.Close();
                }
            }
            catch
            {

            }
        }
    }
}
