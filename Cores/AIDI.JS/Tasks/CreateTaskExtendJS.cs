using System;

namespace AIDI.JS.Tasks
{
    public class CreateTaskExtendJS
    {
        public string ID { get; set; }
        public string TaskID { get; set; }
        public string TaskWorkID { get; set; }
        public string Content { get; set; }
        public DateTime TimeExtend { get; set; }
        public string UserExtend { get; set; }
    }

    public class ConfirmTaskExtentJS
    {
        public string TaskID { get; set; }
        public string TaskWorkID { get; set; }
        public bool IsResult { get; set; }
        public string ContentConfirm { get; set; }
        public DateTime? TimeConfirm { get; set; }
        public string UserConfirm { get; set; }
        public bool IsTaskWork { get; set; } = false;
    }
}
