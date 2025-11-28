namespace AIDI.Define
{
    public class TaskConstants
    {
        public enum Statuses
        {
            //New = 0,
            //Executing = 1,
            //Verifing = 2,
            //Completed = 3,
            //Aborted = 4,
            //Reverted = 5,

            Creating = 0, // Tạo mới
            NotReceived = 1, // Chưa nhận
            InProgress = 2, // Đang thực hiện
            PendingApproval = 3, // Chờ phê duyệt
            Completed = 4, // Đã hoàn thành
            Suspended = 5, // Tạm dừng
            Cancelled = 6, // Hủy
            Revoke = 7, // Thu hồi
        }
    }

    public class TaskUserConstants
    {
        public enum Types
        {
            Department = 0,
            User = 1
        }

        public enum Status
        {
            NotReceived = 0, // Chưa nhận
            Received = 1, // Đã nhận
            Completed = 2, // Đã hoàn thành
        }
    }

    public class TaskHistoryContants
    {
        public enum StatusTaskHistory
        {
            Task = 0,
            TaskWork = 1,
            TaskChat = 2,
        }

        public enum TypeTaskHistory
        {
            TaskCRUD = 1,
            TaskAction,
            TaskStatusChange,
            TaskWorkCRUD,
            TaskWorkAction,
            TaskWorkStatusChange,
            TaskChat,
            UploadFile,
        }
    }

    public class TaskResultConstants
    {
        // Xài chung cho TaskConfirm và TaskUserCheck và TaskDocumentConfirm
        public enum Statuses
        {
            Pending = 0, // Mới tạo (chờ duyệt)
            NotConfirmed = 1, // Không duyệt
            Return = 2, // Trả lại
            Completed = 3 // Duyệt hoàn thành
        }
    }

    public class TaskDocumentConstants
    {
        //0: đang tạo, 1: trình duyệt, 2: Đã duyệt, 3: Đã ban hành, 4: Đã hủy
        public enum Statuses
        {
            Draft = 0,        // Đang tạo
            Submitted = 1,    // Trình duyệt
            Approved = 2,     // Đã duyệt
            Signed = 3,       // Đã ban hành
            Cancelled = 4,     // Đã hủy
            AwaitingSign = 5, // Chờ ký duyệt
            PayAgain = 6, // trả làm lại
        }

        public enum TypeFile
        {
            Local = 0, // Tài liệu
            Shared = 1,     // Tệp tin
            OnlyOffice = 2,    // Hình ảnh
            
        }

        public enum TypeConfirm
        {
            Confirm = 1, // Duyệt
            Return = 2, // Trả lại
            Sign = 3, // Trình ký duyệt
        }
    }
}
