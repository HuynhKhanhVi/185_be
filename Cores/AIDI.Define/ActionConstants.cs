using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class ActionConstants
    {
        public class User
        {
            public static string ChangePassword = "ChangePassword";

            public static string UpdateInfo = "ChangePassword";
        }

        public class Task
        {
            public static string Abort = "Abort";
        }

        public class File
        {
            public static string Rename = "Rename";

            public static string Restore = "Restore";

            public static string Pin = "Pin";

            public static string Transfer = "Transfer";

            public static string Share = "Share";

            public static string AddFileToShareFolder = "AddFileToShareFolder";

            public static string Trash = "Trash";

            public static string CopyFile = "CopyFile";
        }

        public class Folder
        {
            public static string Rename = "Rename";

            public static string Pin = "Pin";

            public static string Transfer = "Transfer";

            public static string Trash = "Trash";
        }

        public class Calendar
        {
            public static string Accept = "Accept";

            public static string Refuse = "Refuse";

            public static string UpdateEventTime = "UpdateEventTime";

            public static string Cancel = "Cancel";

            public static string Lock = "Lock";

            public static string CancelUndo = "CancelUndo";

        }

        public class Monument
        {
            public static string Verify = "Verify";

            public static string Refuse = "Refuse";
        }

        public const string Create = "Create";

        public const string Update = "Update";

        public const string Get = "Get";

        public const string Add = "Add";

        public const string Edit = "Edit";

        public const string View = "View";

        public const string Delete = "Delete";

        public const string Verify = "Verify";

        public const string Refuse = "Refuse";

        public const string SeekApproval = "SeekApproval";

        public const string AcceptTask = "AcceptTask";

        public const string Extend = "Extend";

        public const string Confirm = "Confirm";

        public const string Assign = "Assign";
    }
}
