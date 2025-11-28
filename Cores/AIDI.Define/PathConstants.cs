using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class PathConstant
    {
        public static string FOLDER_LOG_SERVER = "logServers";

        public static string FOLDER_LOG_SERVER_ERROR = "logErrors";

        public static string FOLDER_LOG_SERVER_INFO = "logInfos";

        public static string FOLDER_UPLOAD = "uploads";

        public static string FOLDER_LOG_REQUEST = "logRequests";

        public class Asset
        {
            public static string Default = "assets";

            public static string File = FOLDER_UPLOAD + "/" + Default + "/" + "{0}" + "/files";

            public static string Avatar = FOLDER_UPLOAD + "/" + Default + "/" + "{0}" + "/avatars";
        }

        public class Chat {
            public static string Default = "chats";
            public static string Avatar = Default + "/" + "{0}" + "/avatars";
            public static string File = Default + "/" + "{0}" + "/files";
        }

        public class Staff
        {
            public static string Default = "staffs";

            public static string Avatar = Default + "/" + "{0}" + "/avatars";

            public static string Sign =  Default + "/" + "{0}" + "/signs";

            public static string Stamp =  Default + "/" + "{0}" + "/stamps";
        }

        public class Calendar
        {
            public static string Default = "calendars";

            public static string File = Default + "/" + "{0}" + "/files";
        }

        public class Storage
        {
            public static string Default = "storages";

            public static string File = Default + "/" + "{0}/{1}/{2}/{3}";
        }

        public class Task
        {
            public static string Default = "tasks";

            public static string File = Default + "/" + "{0}" + "/files";

        }

        public class TaskDocument
        {
            public static string Default = "taskDocuments";

            public static string File = Default + "/" + "{0}" + "/files";
        }

        public class Monument
        {
            public static string Default = "monuments";

            public static string FileRecognitionDecision = Default + "/" + "{0}" + "/recognitionDecisions";

            public static string FileRating = Default + "/" + "{0}" + "/ratings";

            public static string ImageAvatar = Default + "/" + "{0}" + "/avatars";

            public static string ImageAvatar2 = Default + "/" + "{0}" + "/avatar2s";

            public static string ImageObject = Default + "/" + "{0}" + "/objects";

            public static string ImageDetail = Default + "/" + "{0}" + "/details";

            public static string FileVideo = Default + "/" + "{0}" + "/videos";

            public static string FileModel3D = Default + "/" + "{0}" + "/3ds";

            public static string FileStructure = Default + "/" + "{0}" + "/structures";

            public static string ImageTech = Default + "/" + "{0}" + "/techs";

            public static string FileMap = Default + "/" + "{0}" + "/maps";

            public static string ImageSection = Default + "/" + "{0}" + "/sections";
        }

        public class Emails
        {
            public static string Default = "emails";

            public static string filesEmail = FOLDER_UPLOAD + "/" + Default + "/" + "{0}";
        }

        public class Documents
        {
            public static string Default = "documents";
            public static string File = Default + "/" + "{0}" + "/files";
        }

        public class Websites
        {
            public static string Default = "websites";
            public static string File = Default;
        }

        public class News
        {
            public static string Default = "News";
            public static string File = Default;
        }

        public class Forms
        {
            public static string Default = "forms";
            public static string File = Default + "/" + "{0}" + "/files";
        }

        public class FormsHandding
        {
            public static string Default = "formhanddings";
            public static string File = Default + "/" + "{0}" + "/files";
        }
    }
}
