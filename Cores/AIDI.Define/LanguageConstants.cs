using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class LanguageConstants
    {
        public static string KeyAppSettingLanguageFile = "Languages";

        public const string DefaultLanguage = "vn";

        public static string FolderLanguageFile = "languages";

        public static Dictionary<string, Dictionary<string, string>> LanguageFiles = new Dictionary<string, Dictionary<string, string>>();

        public static Dictionary<string, Dictionary<string, string>> LanguageDBs = new Dictionary<string, Dictionary<string, string>>();

        public static class Languages
        {
            public static string Vn = "vn";

            public static string En = "en";
        }

        public static class KeyFiles
        {
            public class Global
            {
                public const string DataInvalid = "Global.Invalid";

                public static string GetDataSuccessfully = "Global.GetDataSuccessfully";

                public static string GetDataFailure = "Global.GetDataFailure";

                public static string UploadFileFailure = "Global.UploadFile.Failure";
            }

            public class SendEmail
            {
                public const string SendFailure = "SendEmail.Failure";

                public const string SendSuccessfully = "SendEmail.Successfully";
            }

            public class ShareLink
            {
                public const string RefIDEmpty = "ShareLink.RefID.Empty";

                public const string CreateSuccessfully = "ShareLink.Create.Successfully";

                public const string CreateFailure = "ShareLink.Create.Failure";

                public const string TypeEmpty = "ShareLink.Type.Empty";

                public const string NotExist = "ShareLink.NotExist";

                public const string UpdateSuccessfully = "ShareLink.Update.Successfully";

                public const string UpdateFailure = "ShareLink.Update.Failure";

                public const string StatusInvalid = "ShareLink.Status.Invalid";

                public const string ChangeStatusFailure = "ShareLink.ChangeStatus.Failure";

                public const string ChangeStatusSuccessfully = "ShareLink.ChangeStatus.Successfully";
            }

            public class Monument
            {
                public const string RatingInvalid = "Monument.Rating.Invalid";

                public const string PublishContent = "Monument.Publish.Content";

                public const string Publish = "Monument.Publish";

                public const string PublishSuccessfully = "Monument.Publish.Successfully";

                public const string Verify = "Monument.Verify";

                public const string VerifyContent = "Monument.Request.Content";

                public const string Redo = "Monument.Redo";

                public const string RedoContent = "Monument.Redo.Content";

                public const string NotVerify = "Monument.NotVerify";

                public const string NotVerifyContent = "Monument.NotVerify.Content";

                public const string Request = "Monument.Request";

                public const string RequestContent = "Monument.Request.Content";

                public const string ReasonEmpty = "Monument.Reason.Empty";

                public const string RedoFailure = "Monument.Redo.Failure";

                public const string RedoSuccessfully = "Monument.Redo.Successfully";

                public const string NotRoleApprove = "Monument.NotRoleApprove";

                public const string NotRoleView = "Monument.NotRoleView";

                public const string NotStatusUpdate = "Monument.NotStatusUpdate";

                public const string NotStatusDelete = "Monument.NotStatusDelete";

                public const string NotRoleDelete = "Monument.NotRoleDelete";

                public const string NotRoleUpdate = "Monument.NotRoleUpdate";

                public const string SectionEmpty = "Monument.Section.Empty";

                public const string FileMapEmpty = "Momument.FileMap.Empty";

                public const string FileImageTechEmpty = "Monument.FileImageTech.Empty";

                public const string FileStructureEmpty = "Monument.FileStructure.Empty";

                public const string FileImageDetailEmpty = "Monument.FileImageDetail.Empty";

                public const string FileImageObjectEmpty = "Monument.FileImageObject.Empty";

                public const string FileImageAvatarEmpty = "Monument.FileImageAvatar.Empty";

                public const string FileVideoEmpty = "Monument.FileVideo.Empty";

                public const string FileModel3DEmpty = "Monument.FileModel3D.Empty";

                public const string DescriptionEmpty = "Monument.Description.Empty";

                public const string NotPermission = "Monument.NotPermission";

                public const string RequestFailure = "Monument.Request.Failure";

                public const string RequestSuccessfully = "Monument.Request.Successfully";

                public const string RefuseFailure = "Monument.Refuse.Failure";

                public const string RefuseSuccessfully = "Monument.Refuse.Successfully";

                public const string NotYetRequest = "Monument.NotYetRequest";

                public const string VerifySuccessfully = "Monument.Verify.Successfully";

                public const string VerifyFailure = "Monument.Verify.Failure";

                public const string NotDelete = "Monument.NotDelete";

                public const string DeleteSuccessfully = "Monument.Delete.Successfully";

                public const string DeleteFailure = "Monument.Delete.Failure";

                public const string NotUpdate = "Monument.NotUpdate";

                public const string UpdateSuccessfully = "Monument.Update.Successfully";

                public const string UpdateFailure = "Monument.Update.Failure";

                public const string CreateSuccessfully = "Monument.Create.Successfully";

                public const string CreateFailure = "Monument.Create.Failure";

                public const string NameEmpty = "Monument.Name.Empty";

                public const string RecognitionDecisionEmpty = "Monument.RecognitionDecision.Empty";

                public const string AddressEmpty = "Monument.Address.Empty";

                public const string YearOfConstructionEmpty = "Monument.YearOfConstruction.Empty";

                public const string RatingEmpty = "Monument.Rating.Empty";

                public const string LocationEmpty = "Monument.Location.Empty";

                public const string TypeOfMonumentEmpty = "Monument.TypeOfMonument.Empty";

                public const string PriorityModeEmpty = "Monument.PriorityMode.Empty";

                public const string FileAvatarEmpty = "Monument.FileAvatar.Empty";

                public const string FileRelicEmpty = "Monument.FileRelic.Empty";

                public const string FileArtifactEmpty = "Monument.FileArtifact.Empty";

                public const string FileTechnicalDrawingEmpty = "Monument.FileTechnicalDrawing.Empty";

                public const string FileZoningMapEmpty = "Monument.FileZoningMap.Empty";

                public const string NotExist = "Monument.NotExist";
            }

            public class Task
            {
                public const string NotRoleDelete = "Task.NotRoleDelete";

                public const string AbortSuccessfully = "Task.Abort.Successfully";

                public const string AbortFailure = "Task.Abort.Failure";

                public const string SuspendedSuccessfully = "Task.Suspended.Successfully";

                public const string SuspendedFailure = "Task.Suspended.Failure";

                public const string DeleteFailure = "Task.Delete.Failure";

                public const string TaskNotExist = "Task.Get.NotExist";

                public const string NotDelete = "Task.User.NotDelete";

                public const string NotExist = "Task.User.NotExist";

                public const string UserEmpty = "Task.User.Empty";

                public const string FileEmpty = "Task.File.Empty";

                public const string NameEmpty = "Task.Name.Empty";

                public const string Contentmpty = "Task.Content.Empty";

                public const string FromTimeEmpty = "Task.FromTime.Empty";

                public const string ToTimeEmpty = "Task.ToTime.Empty";

                public const string CreateFailure = "Task.Create.CreateFailure";

                public const string UpdateFailure = "Task.Update.UpdateFailure";

                public const string DeleteSuccessfully = "Task.Delete.Successfully";

                public const string CreateSuccessfully = "Task.Create.Successfully";

                public const string UpdateSuccessfully = "Task.Update.Successfully";

                public const string SmallCurrentTime = "Task.FromTime.SmallCurrentTime";

                public const string SmallFromTime = "Task.ToTime.SmallFromTime";

                public const string SeekApprovalSuccessfully = "Task.SeekApproval.Successfully";

                public const string SeekApprovalFailure = "Task.SeekApproval.Failure";

                public const string AcceptTaskFailure = "Task.AcceptTask.Failure";

                public const string AcceptTaskSuccessfully = "Task.AcceptTask.Successfully";

                public const string ExtendTaskFailure = "Task.Extend.Failure";

                public const string ExtendTaskExist = "Task.Extend.Exist";

                public const string ExtendTaskSuccessfully = "Task.Extend.Successfully";

                public const string ConfirmExtendTaskFailure = "Task.ConfirmExtend.Failure";

                public const string ConfirmExtendTaskSuccessfully = "Task.ConfirmExtend.Successfully";

                public const string ConfirmTaskFailure = "Task.Confirm.Failure";

                public const string ConfirmTaskSuccessfully = "Task.Confirm.Successfully";

                public const string CheckPercentTimeTask = "Task.CheckPercentTimeTask";

                public const string ChatTaskFailure = "Task.Chat.Failure";

                public const string ChatTaskSuccessfully = "Task.Chat.Successfully";

                public const string SeenChatTaskFailure = "Task.SeenChat.Failure";

                public const string SeenChatTaskSuccessfully = "Task.SeenChat.Successfully";

                public const string AssignTaskFailure = "Task.Assign.Failure";

                public const string AssignTaskSuccessfully = "Task.Assign.Successfully";

                public const string RevokeSuccessfully = "Task.Revoke.Successfully";

                public const string RevokeFailure = "Task.Revoke.Failure";

                public const string CreateDocumentSuccessfully = "Task.Document.Successfully";

                public const string CreateDocumentFailure = "Task.Document.Failure";

                public const string SeenTaskHistoryFailure = "Task.SeenHistory.Failure";

                public const string SeenTaskHistorySuccessfully = "Task.SeenHistory.Successfully";
            }

            public class Notifications
            {
                //Title
                public const string TaskOutOfDeadlineTitle = "Notifications.Title.TaskOutOfDeadline";
                public const string TaskWarningDeadlineTitle = "Notifications.Title.TaskWarningDeadline";
                public const string TaskAssignTitle = "Notifications.Title.TaskAssignTitle";
                public const string TaskAssignCheckTitle = "Notifications.Title.TaskAssignCheckTitle";
                public const string TaskConfirmTitle = "Notifications.Content.TaskConfirmTitle";
                public const string TaskSeekApprovalTitle = "Notifications.Title.TaskSeekApprovalTitle";
                public const string CalendarAssignTitle = "Notifications.Title.CalendarAssignTitle";
                public const string StorageShareTitle = "Notifications.Title.StorageShare";
                public const string RatingTitle = "Notifications.Title.RatingTitle";
                public const string MaintenanceExtendTitle = "Notifications.Title.MaintenanceExtendTitle";
                public const string ChatGroupAddMember = "Notifications.Title.ChatGroupAddMember";
                public const string DocumentPendings = "Notifications.Title.DocumentPendings";
                public const string FormHanddingTitle = "Notifications.Title.FormHandding";
                public const string FormHanddingConfirmTitle = "Notifications.Title.FormHanddingConfirm";
                public const string TaskDocumentSubmittedTitle = "Notifications.Title.TaskDocumentSubmittedTitle";
                public const string TaskDocumentConfirmTitle = "Notifications.Title.TaskDocumentConfirmTitle";
                public const string TaskExtendTitle = "Notifications.Title.TaskExtendTitle";
                public const string TaskExtendConfirmTitle = "Notifications.Title.TaskExtendConfirmTitle";
                public const string AccountTitle = "Notifications.Title.AccountTitle";


                //Content
                public const string TaskOutOfDeadline = "Notifications.Content.TaskOutOfDeadline";
                public const string TaskWarningDeadline = "Notifications.Content.TaskWarningDeadline";
                public const string TaskAssign = "Notifications.Content.TaskAssign";
                public const string TaskAssignCheck = "Notifications.Content.TaskAssignCheck";
                public const string TaskAssignDepartment = "Notifications.Content.TaskAssignDepartment";
                public const string TaskConfirm = "Notifications.Content.TaskConfirm";
                public const string TaskAssignReceive = "Notifications.Content.TaskAssignReceive";
                public const string TaskAssignReceiveV2 = "Notifications.Content.TaskAssignReceiveV2";
                public const string TaskReceive = "Notifications.Title.TaskReceive";
                public const string TaskSeekApproval = "Notifications.Content.TaskSeekApproval";
                public const string CalendarAssign = "Notifications.Content.CalendarAssign";
                public const string CalendarAssignV2 = "Notifications.Content.CalendarAssignV2";
                public const string CalendarUpdateContent = "Notifications.Content.CalendarUpdateContent";
                public const string CalendarDeleteContent = "Notifications.Content.CalendarDeleteContent";
                public const string CalendarChangeTimeContent = "Notifications.Content.CalendarChangeTimeContent";
                public const string CalendarCancelContent = "Notifications.Content.CalendarCancelContent";
                public const string CalendarUndoCancelContent = "Notifications.Content.CalendarUndoCancelContent";
                public const string CalendarAcceptContent = "Notifications.Content.CalendarAcceptContent";
                public const string CalendarRefuseContent = "Notifications.Content.CalendarRefuseContent";
                public const string CalendarRefuseNoReasonContent = "Notifications.Content.CalendarRefuseNoReasonContent";
                public const string CalendarNotifyComingEventContent = "Notifications.Content.CalendarNotifyComingEventContent";
                public const string CalendarNotifyStartEventContent = "Notifications.Content.CalendarNotifyStartEventContent";
                public const string CalendarNotifyStartEventCreatedByContent = "Notifications.Content.CalendarNotifyStartEventCreatedByContent";
                public const string StorageShareContent = "Notifications.Content.StorageShare";
                public const string RatingWarningContent = "Notifications.Content.RatingWarningContent";
                public const string RatingCreateContent = "Notifications.Content.RatingCreateContent";
                public const string RatingFinishedContent = "Notifications.Content.RatingFinishedContent";
                public const string MaintenanceExtendContent= "Notifications.Content.MaintenanceExtendContent";
                public const string MaintenanceUpcomingContent= "Notifications.Content.MaintenanceUpcomingContent";
                public const string MaintenanceFinishedContent= "Notifications.Content.MaintenanceFinishedContent";
                public const string MaintenanceEmergencyContent= "Notifications.Content.MaintenanceEmergencyContent";
                public const string TaskDocumentSubmitted = "Notifications.Content.TaskDocumentSubmitted";
                public const string TaskDocumentConfirm = "Notifications.Content.TaskDocumentConfirm";
                public const string TaskTaskExtend = "Notifications.Content.TaskExtend";
                public const string TaskExtendConfirm = "Notifications.Content.TaskExtendConfirm";
                public const string AccountContent = "Notifications.Content.AccountContent";

                public const string FormHandding = "Notifications.Content.FormHandding";
                public const string FormHanddingConfirm = "Notifications.Content.FormHanddingConfirm";

                public const string StorageTitle = "Notification.Title.Storage";

                public const string StorageContent = "Notification.Content.Storage";
            }

            public class TaskHistories
            {
                public const string ContentCreate = "TaskHistory.Content.Create";
                public const string ContentCreateTaskWork = "TaskHistory.Content.CreateTaskWork";
                public const string ContentUpdate = "TaskHistory.Content.Update";
                public const string ContentAbort = "TaskHistory.Content.Abort";
                public const string ContentDelete = "TaskHistory.Content.Delete";
                public const string ContentSeekApprovelTask = "TaskHistory.Content.SeekApprovalTask";
                public const string ContentSeekApprovelTaskWork = "TaskHistory.Content.SeekApprovalTaskWork";
                public const string ContentAcceptTask = "TaskHistory.Content.AcceptTask";
                public const string ContentAssignTask = "TaskHistory.Content.AssignTask";
                public const string ContentExtendTask = "TaskHistory.Content.ExtendTask";
                public const string ContentConfirmExtendTaskOK = "TaskHistory.Content.ConfirmExtendTaskOK";
                public const string ContentConfirmExtendTaskNotOK = "TaskHistory.Content.ConfirmExtendTaskNotOK";
                public const string ContentConfirmTaskOK = "TaskHistory.Content.ConfirmTaskOK";
                public const string ContentConfirmTaskNotOK = "TaskHistory.Content.ConfirmTaskNotOK";
                public const string ContentConfirmTaskReturn = "TaskHistory.Content.ConfirmTaskReturn";
                public const string ContentConfirmTaskWorkOK = "TaskHistory.Content.ConfirmTaskWorkOK";
                public const string ContentConfirmTaskWorkNotOK = "TaskHistory.Content.ConfirmTaskWorkNotOK";
                public const string ContentConfirmTaskWorkReturn = "TaskHistory.Content.ConfirmTaskWorkReturn";
                public const string ContentSuspended = "TaskHistory.Content.Suspended";
                public const string ContentRevoke = "TaskHistory.Content.Revoke";
            }

            public class Borrow
            {
                public const string RefusePaySuccessfully = "Borrow.RefusePay.Successfully";

                public const string RefusePayFailure = "Borrow.RefusePay.Failure";

                public const string BorrowAssetNotRequestPay = "Borrow.BorrowAsset.NotRequestPay";

                public const string RefuseContentEmpty = "Borrow.RefuseContent.Empty";

                public const string ApprovePayFailure = "Borrow.ApprovePay.Failure";

                public const string ApprovePaySuccessfully = "Borrow.ApprovePay.Successfully";

                public const string BorrowAssetNotVerify = "Borrow.BorrowAsset.NotVerify";

                public const string BorrowAssetNotExist = "Borrow.BorrowAsset.NotExist";

                public const string AssetNotUsingBorrow = "Borrow.Asset.NotUsingBorrow";

                public const string UserNotRolePay = "Borrow.User.NotRolePay";

                public const string PaySuccessfully = "Borrow.Pay.Successfully";

                public const string PayFailure = "Borrow.Pay.Failure";

                public const string ApproveBorrowSuccessfully = "Borrow.ApproveBorrow.Successfully";

                public const string ApproveBorrowFailure = "Borrow.ApproveBorrow.Failure";

                public const string RefuseBorrowSuccessfully = "Borrow.RefuseBorrow.Successfully";

                public const string RefuseBorrowFailure = "Borrow.RefuseBorrow.Failure";

                public const string RefuseSuccessfully = "Borrow.Refuse.Successfully";

                public const string RefuseFailure = "Borrow.Refuse.Failure";

                public const string UserNotRoleApprove = "Borrow.User.NotRoleApprove";

                public const string NotExist = "Borrow.NotExist";

                public const string ApproveSuccessfully = "Borrow.Approve.Successfully";

                public const string ApproveFailure = "Borrow.Approve.Failure";

                public const string DepartmentNotExist = "Borrow.Department.NotExist";

                public const string UserNotExist = "Borrow.User.NotExist";

                public const string TypeInvalid = "Borrow.Type.Invalid";

                public const string TypeEmpty = "Borrow.Type.Empty";

                public const string AssetUsingBorrow = "Borrow.Asset.UsingBorrow";

                public const string AssetNotExist = "Borrow.Asset.NotExist";

                public const string RequestSuccessfully = "Borrow.Request.Successfully";

                public const string RequestFailule = "Borrow.Request.Failure";

                public const string AssetEmpty = "Borrow.Asset.Empty";
            }

            public class Asset
            {
                public const string DepartmentNotExist = "Asset.Department.NotExist";

                public const string UserNotExist = "Asset.User.NotExist";

                public const string UserIDEmpty = "Asset.UserID.Empty";

                public const string TypeInvalid = "Asset.Type.Invalid";

                public const string TypeEmpty = "Asset.Type.Empty";

                public const string UsingBorrowNotUpdate = "Asset.UsingBorrowNotUpdate";

                public const string UsingBorrowNotDelete = "Asset.UsingBorrowNotDelete";

                public const string UpdateFailure = "Asset.Update.Failure";

                public const string UpdateSuccessfully = "Asset.Update.Successfully";

                public const string CreateFailure = "Asset.Create.Failure";

                public const string CreateSuccessfully = "Asset.Create.Successfully";

                public const string FileEmpty = "Asset.File.Empty";

                public const string AvatarEmpty = "Asset.Avatar.Empty";

                public const string NameEmpty = "Asset.Name.Empty";

                public const string StatusEmpty = "Asset.Status.Empty";

                public const string StateEmpty = "Asset.State.Empty";

                public const string CodeEmpty = "Asset.Code.Empty";

                public const string LocationEmpty = "Asset.Location.Empty";

                public const string DepartmentIDEmpty = "Asset.DepartmentID.Empty";

                public const string DeleteSuccessfully = "Asset.Delete.Successfully";

                public const string DeleteFailure = "Asset.Delete.Failure";

                public const string NotExist = "Asset.NotExist";
            }

            public class Calendar
            {
                public const string UserNotRole = "Calendar.User.NotRole";

                public const string InviteUserFromTimeOutOfDate = "Calendar.InviteUser.FromTimeOutOfDate";

                public const string FromTimeAcceptOutOfDate = "Calendar.FromTime.AcceptOutOfDate";

                public const string ToTimeSmallFromTime = "Calendar.ToTime.SmallFromTime";

                public const string FromTimeSmallCurrentTime = "Calendar.FromTime.SmallCurrentTime";

                public const string ToTimeAfterDay = "Calendar.ToTime.AfterDay";

                public const string ToTimeOutOfDate = "Calendar.ToTime.OutOfDate";

                public const string UpdateSuccessfully = "Calendar.Update.Successfully";

                public const string UpdateFailure = "Calendar.Update.Failure";

                public const string RefuseSuccessfully = "Calendar.Refuse.Successfully";

                public const string RefuseFailure = "Calendar.Refuse.Failure";

                public const string UserRefused = "Calendar.User.Refused";

                public const string RefuseContentEmpty = "Calendar.RefuseContent.Empty";

                public const string AcceptFailure = "Calendar.Accept.Failure";

                public const string AcceptSuccessfully = "Calendar.Accept.Successfully";

                public const string UserAccepted = "Calendar.User.Accepted";

                public const string UserNotExistCalendar = "Calendar.User.NotExistInCalendar";

                public const string NotExist = "Calendar.NotExist";

                public const string DeleteFailure = "Calendar.Delete.Failure";

                public const string DeleteSuccessfully = "Calendar.Delete.Successfully";

                public const string FileEmpty = "Calendar.File.Empty";

                public const string JoinIDEmpty = "Calendar.JoinID.Empty";

                public const string CreateSuccessfully = "Calendar.Create.Successfully";

                public const string CreateFailure = "Calendar.Create.Failure";

                public const string NameEmpty = "Calendar.Name.Empty";

                public const string TypeEmpty = "Calendar.Type.Empty";

                public const string TypeInvalid = "Calendar.Type.Invalid";

                public const string DescriptionEmpty = "Calendar.Description.Empty";

                public const string FromTimeEmpty = "Calendar.FromTime.Empty";

                public const string ToTimeEmpty = "Calendar.ToTime.Empty";

                public const string JoinTypeEmpty = "Calendar.JoinType.Empty";

                public const string JoinTypeInvalid = "Calendar.JoinType.Invalid";

                public const string FromTimeThanToTime = "Calendar.FromTimeToTime.Than";

                public const string FromEventTimeOutOfDate = "Calendar.FromTime.UpdateEventTimeOutOfDate";

                public const string FromTimeCannotUpdateEventTime = "Calendar.FromTime.CannotUpdateEventTime";

                public const string UpdateEventTimeFailure = "Calendar.UpdateEventTime.Failure";

                public const string UpdateEventTimeSuccessfully = "Calendar.UpdateEventTime.Successfully";

                public const string CalendarIsLocked = "Calendar.Lock";

                public const string CalendarNotCancel = "Calendar.NotCancel";

                public const string CalendarIsCanceled = "Calendar.CancelSuccessfully";

                public const string CancelReasonNotEmpty = "Calendar.CancelReason.Empty";

                public const string LockTimeExpired = "Calendar.LockTimeExpired";

                public const string NotFinishEvent = "Calendar.NotFinishEvent";

                public const string LockSuccessfully = "Calendar.LockSuccessfully";

                public const string LockFailure = "Calendar.Failure";

                public const string EventCanceled = "Calendar.Canceled";

                public const string OutOfTurn = "Calendar.OutOfTurn";

                public const string CannotUpdate = "Calendar.CannotUpdate";

                public const string CannotLock = "Calendar.CannotLock";

                public const string CannotCancel = "Calendar.CannotCancel";

                public const string CannotDelete = "Calendar.CannotDelete";

                public const string CanceledUndo = "Calendar.CanceledUndo";

                public const string NotCancelUndo = "Calendar.NotCancelUndo";

                public const string NotCancelFailure = "Calendar.NotCancelFailure";

            }

            public class File
            {
                public const string NotShare = "File.NotShare";

                public const string StorageNumberExist = "File.StorageNumber.Exist";

                public const string RiskRecoveryStatusEmpty = "File.RiskRecoveryStatus.Empty";

                public const string DescriptionEmpty = "File.Description.Empty";

                public const string TimeThreeDSmall = "File.TimeThreeDSmall";

                public const string TimeDocumentSmall = "File.TimeDocumentSmall";

                public const string TimeVideoSmall = "File.TimeVideoSmall";

                public const string TimeAudioSmall = "File.TimeAudioSmall";

                public const string TimeImageSmall = "File.TimeImageSmall";

                public const string CopyFileSuccessfully = "File.CopyFile.Successfully";

                public const string CopyFileFailure = "File.CopyFile.Failure";

                public const string Trashed = "File.Trashed";

                public const string IDEmpty = "File.ID.Empty";

                public const string IncorrectUserPassword = "File.IncorrectUserPassword";

                public const string AddFileToShareFolderFailure = "File.AddFileToShareFolder.Failure";

                public const string AddFileToShareFolderSuccessfully = "File.AddFileToShareFolder.Successfully";

                public const string FolderEmpty = "File.Folder.Empty";

                public const string ShareSuccessfully = "File.Share.Successfully";

                public const string ShareFailure = "File.Share.Failure";

                public const string NameExist = "File.Name.Exist";

                public const string NotExistFolder = "File.NotExistFolder";

                public const string NotExistFile = "File.NotExistFile";

                public const string UserNotRole = "File.User.NotRole";

                public const string FromTimeShareThanToTimeShare = "File.FromTimeShareToTimeShare.Than";

                public const string RestoreSuccessfully = "File.Restore.Successfully";

                public const string RestoreFailure = "File.Restore.Failure";

                public const string NotExist = "File.NotExist";

                public const string TransferFailure = "File.Transfer.Failure";

                public const string TransferSuccessfully = "File.Transfer.Successfully";

                public static string PasswordNotMatch = "File.Password.NotMatch";

                public static string PasswordEmpty = "File.Password.Empty";

                public const string PinFailure = "File.Pin.Failure";

                public const string PinSuccessfully = "File.Pin.Successfully";

                public const string IDsEmpty = "File.IDs.Empty";

                public const string AuthorEmpty = "File.Author.Empty";

                public const string DurationEmpty = "File.Duration.Empty";

                public const string FileEmpty = "File.File.Empty";

                public const string InformationSympolEmpty = "File.InformationSympol.Empty";

                public const string LanguageEmpty = "File.Language.Empty";

                public const string TimeEmpty = "File.Time.Empty";

                public const string UsageModeEmpty = "File.UsageModeEmpty.Empty";

                public const string LocationEmpty = "File.LocationEmpty.Empty";

                public const string StorageNumberEmpty = "File.StorageNumberEmpty.Empty";

                public const string QualityEmpty = "File.Quality.Empty";

                public const string OrganizationCodeEmpty = "File.OrganizationCode.Empty";

                public const string PhysicalStatusEmpty = "File.PhysicalStatus.Empty";

                public const string EventNameEmpty = "File.EventName.Empty";

                public const string TopicEmpty = "File.Topic.Empty";

                public const string FileInFolder = "File.InFolder";

                public const string FolderIDEmpty = "File.FolderID.Empty";

                public static string RenameSuccessfully = "File.Rename.Successfully";

                public static string RenameFailure = "File.Rename.Failure";

                public const string NameEmpty = "File.Name.Empty";

                public static string DeleteSuccessfully = "File.Delete.Successfully";

                public static string DeleteFailure = "File.Delete.Failure";

                public static string CreateFailure = "File.Create.Failure";

                public static string CreateSuccessfully = "File.Create.Successfully";

                public static string UpdateFailure = "File.Update.Failure";

                public static string UpdateSuccessfully = "File.Update.Successfully";
            }

            public class Folder
            {
                public const string NotShare = "Folder.NotShare";

                public const string TimeShareFromSmall = "Folder.TimeShareFromSmall";

                public const string TimeShareToSmall = "Folder.TimeShareToSmall";

                public const string TimeShareToSmallFrom = "Folder.TimeShareToSmallFrom";

                public const string AcceptCopyShareToPersonal = "Folder.AcceptCopyShareToPersonal";

                public const string Trashed = "Folder.Trashed";

                public const string NotChangeParent = "Folder.NotChangeParent";

                public const string NoNeedRequirePassword = "Folder.NoNeedRequirePassword";

                public const string IncorrectUserPassword = "Folder.IncorrectUserPassword";

                public const string NeedRequirePassword = "Folder.NeedRequirePassword";

                public const string UpdateFailure = "Folder.Update.Failure";

                public const string UpdateSuccessfully = "Folder.Update.Successfully";

                public const string ExpiredFolder = "Folder.Expired";

                public const string PasswordEmpty = "Folder.Password.Empty";

                public const string AccessFolderPasswordEmpty = "Folder.AccessFolder.Password.Empty";

                public const string IncorrectAccessFolderPassword = "Folder.IncorrectAccessFolder.Password";

                public const string UserNotRole = "Folder.User.NotRole";

                public const string TypeInvalid = "Folder.Type.Invalid";

                public const string RoleEmpty = "Folder.Role.Empty";

                public const string TypeRoleShareInvalid = "Folder.TypeRoleShare.Invalid";

                public const string TimeShareFromEmpty = "Folder.TimeShareFrom.Empty";

                public const string TimeShareToEmpty = "Folder.TimeShareTo.Empty";

                public const string TransferFailure = "Folder.Transfer.Failure";

                public const string TransferSuccessfully = "Folder.Transfer.Successfully";

                public const string ParentIDEmpty = "Folder.ParentID.Empty";

                public const string HaveChildren = "Folder.IDs.HaveChildren";

                public const string IDsEmpty = "Folder.IDs.Empty";

                public static string PinFailure = "Folder.Pin.Failure";

                public static string PinSuccessfully = "Folder.Pin.Successfully";

                public static string NotExist = "Folder.NotExist";

                public const string NameExist = "Folder.Name.Exist";

                public static string RenameSuccessfully = "Folder.Rename.Successfully";

                public static string RenameFailure = "Folder.Rename.Failure";

                public const string NameEmpty = "Folder.Name.Empty";

                public static string DeleteSuccessfully = "Folder.Delete.Successfully";

                public static string DeleteFailure = "Folder.Delete.Failure";

                public static string CreateFailure = "Folder.Create.Failure";

                public static string CreateSuccessfully = "Folder.Create.Successfully";
            }

            public class User
            {
                public static string NotFound = "User.UserNotFound";
            }

            public class UpdateInfo
            {
                public static string Successfully = "UpdateInfo.Successfully";

                public static string Failure = "UpdateInfo.Failure";

                public static string EmptyAddress = "UpdateInfo.EmptyAddress";

                public static string EmptyFullName = "UpdateInfo.EmptyFullName";

                public static string EmptyPhoneNumber = "UpdateInfo.EmptyPhoneNumber";

                public static string EmptyEmail = "UpdateInfo.EmptyEmail";

                public static string UserNotFound = "UpdateInfo.UserNotFound";
            }

            public class ChangePassword
            {
                public static string Successfully = "ChangePassword.Successfully";

                public static string Failure = "ChangePassword.Failure";

                public static string EmptyPasswordNew = "ChangePassword.EmptyPasswordNew";

                public static string EmptyPasswordNewAgain = "ChangePassword.EmptyPasswordNewAgain";

                public static string EmptyPasswordOld = "ChangePassword.EmptyPasswordOld";

                public static string UserNotFound = "ChangePassword.UserNotFound";

                public static string PasswordOldNotMatch = "ChangePassword.PasswordOldNotMatch";
            }

            public class Staff
            {
                public static string NotExist = "Staff.NotExist";

                public static string ExistUsername = "Staff.UserName.Exist";

                public static string EmptyFirstName = "Staff.FirstName.Empty";

                public static string EmptyLastName = "Staff.LastName.Empty";

                public static string EmptyPhoneNumber = "Staff.PhoneNumber.Empty";

                public static string EmptyEmail = "Staff.Email.Empty";

                public static string EmptyAvatar = "Staff.Avatar.Empty";

                public static string EmptyProvince = "Staff.Province.Empty";

                public static string EmptyDistrict = "Staff.District.Empty";

                public static string EmptyWard = "Staff.Ward.Empty";

                public static string EmptyAddress = "Staff.Address.Empty";

                public static string EmptyPosition = "Staff.Position.Empty";

                public static string EmptyPositionJob = "Staff.Position.Job.Empty";

                public static string EmptyPositionOrganization = "Staff.Position.Organization.Empty";

                public static string EmptyPositionDepartment = "Staff.Position.Department.Empty";

                public static string EmptyUserName = "Staff.UserName.Empty";

                public static string EmptyPassword = "Staff.Password.Empty";

                public static string InvalidPhoneNumber = "Staff.PhoneNumber.Invalid";

                public static string InvalidEmail = "Staff.Email.Invalid";

                public static string NotExistProvince = "Staff.Province.NotExist";

                public static string NotExistDistrict = "Staff.District.NotExist";

                public static string NotExistWard = "Staff.Ward.NotExist";

                public static string CreateSuccessfully = "Staff.CreateSuccessfully";

                public static string CreateFailure = "Staff.CreateFailure";

                public static string UpdateSuccessfully = "Staff.UpdateSuccessfully";

                public static string UpdateFailure = "Staff.UpdateFailure";

                public static string EmptyAvatarFile = "Staff.Avatar.File.Empty";

                public static string EmptyStampFile = "Staff.Stamp.File.Empty";

                public static string EmptySignFile = "Staff.Sign.File.Empty";

                public static string DeleteSuccessfully = "Staff.DeleteSuccessfully";

                public static string DeleteFailure = "Staff.DeleteFailure";

                public static string ExistEmail = "Staff.Email.Exist";

                public static string ExistPhoneNumber = "Staff.PhoneNumber.Exist";
            }

            public class SignIn
            {
                public static string Successfully = "SignIn.Successfully";

                public static string Failure = "SignIn.Failure";

                public static string EmptyUsername = "SignIn.EmptyUserName";

                public static string EmptyPassword = "SignIn.Password";

                public static string UserNotFound = "SignIn.UserNotFound";

                public static string WrongPassword = "SignIn.WrongPassword";

                public static string Block = "SignIn.Block";

                public static string BlockTemporary = "SignIn.BlockTemporary";
            }

            public class SignOut
            {
                public static string Successfully = "SignOut.Successfully";

                public static string Failure = "SignOut.Failure";

                public static string EmptyUsername = "SignOut.EmptyUserName";

                public static string EmptyPassword = "SignOut.Password";

                public static string EmptyEmail = "SignOut.EmptyEmail";

                public static string EmptyAddress = "SignOut.EmptyAddress";

                public static string EmptyPhoneNumber = "SignOut.EmptyPhoneNumber";

                public static string UserExist = "SignOut.UserExist";

                public static string PasswordAgainNotMatchPassword = "SignOut.PasswordAgainNotMatchPassword";
            }

            public class PlanTrip
            {
                public static string NotFound = "PlanTrip.NotFound";
            }

            public class InsertPlanTrip
            {
                public static string Successfully = "PlanTrip.Insert.Successfully";

                public static string Failure = "PlanTrip.Insert.Failure";

                public static string EmptyPlanTripStep = "PlanTrip.EmptyPlanTripStep";

                public static string EmptyTitle = "PlanTrip.EmptyTitle";

                public static string EmptyPlanTripDetail = "PlanTrip.EmptyPlanTripDetail";
            }

            public class DeletePlanTrip
            {
                public static string Successfully = "PlanTrip.Delete.Successfully";

                public static string Failure = "PlanTrip.Delete.Failure";
            }

            public class Rate
            {
                public class Criteria
                {
                    public static string CriteriaNotFound = "Rate.Criteria.Notfound";

                    public static string CriteriaFailure = "Rate.Criteria.Failure";

                    public static string CriteriaChangeSuccessfully = "Rate.Criteria.ChangeSuccessfully";
                }

                public class AwardTitles
                {
                    public const string NameEmpty = "Rate.AwardTitles.NameEmpty";

                    public const string DescriptionEmpty = "Rate.AwardTitles.DescriptionEmpty";

                    public const string CodeEmpty = "Rate.AwardTitles.CodeEmpty";

                    public const string NameHasAlready = "Rate.AwardTitles.NameHasAlready";

                    public const string CodeHasAlready = "Rate.AwardTitles.CodeHasAlready";

                    public const string CreatedFailure = "Rate.AwardTitles.CreatedFailure";

                    public const string CreatedSuccessfully = "Rate.AwardTitles.CreatedSuccessfully";

                    public const string RankingAwardTitlesNotFound = "Rate.AwardTitles.NotFound";

                    public const string UpdatedSuccessfully = "Rate.AwardTitles.UpdatedSuccessfully";

                    public const string UpdatedFailure = "Rate.AwardTitles.UpdatedFailure";

                    public const string DeletedFailure = "Rate.AwardTitles.DeletedFailure";

                    public const string DeletedSuccessfully = "Rate.AwardTitles.DeletedSuccessfully";

                    public static string ChangeSuccessfully = "Rate.AwardTitles.ChangeSuccessfully";

                    public const string ChangeFailure = "Rate.AwardTitles.ChangeFailure";

                    public const string UserNotRole = "Rate.AwardTitles.NotRole";

                    public const string CannotDelete = "Rate.AwardTitles.CannotDelete";

                }

                public const string NameEmpty = "Rate.NameEmpty";

                public const string PrimaryEmpty = "Rate.PrimaryEmpty";

                public const string FromTimeEmpty = "Rate.FromTimeEmpty";

                public const string ToTimeEmpty = "Rate.ToTimeEmpty";

                public const string AwardEmptyPersonal = "Rate.AwardEmptyPersonal";

                public const string AwardEmptyDepartment = "Rate.AwardEmptyDepartment";

                public const string AwardCriteriaEmpty = "Rate.AwardCriteriaEmpty";

                public const string CodeEmpty = "Rate.CodeEmpty";

                public const string HasNameExist = "Rate.HasNameExist";

                public const string HasPrimaryExist = "Rate.HasPrimaryExist";

                public const string HasCodeExist = "Rate.HasCodeExist";

                public const string CodeExist = "Rate.HasCodeExist";

                public const string CannotPrimary = "Rate.CannotPrimary";

                public const string CreateFailure = "Rate.CreateFailure";

                public const string CreateSuccessfully = "Rate.CreateSuccessfully";

                public const string NotFoundAward = "Rate.NotFoundAward";

                public const string CriteriaNotFoundAward = "Rate.CriteriaNotFoundAward";

                public const string RateNotFound = "Rate.RateNotFound";

                public const string UserNotRole = "Rate.UserNotRole";

                public const string ChangeFailure = "Rate.ChangeFailure";

                public const string ChangeSuccessfully = "Rate.ChangeSuccessfully";

                public const string CannotDelete = "Rate.CannotDelete";

                public const string CannotUpdate = "Rate.CannotUpdate";

                public const string DeleteFailure = "Rate.DeleteFailure";

                public const string DeleteSuccessfully = "Rate.DeleteSuccessfully";

                public const string CannotChangeStatus = "Rate.CannotChangeStatus";

                public const string UpdateFailure = "Rate.UpdateFailure";

                public const string FromTimeNotCurrent = "Rate.FromTimeNotCurrent";

                public const string ToTimeNotLargeCurrent = "Rate.ToTimeNotLargeCurrent";

                public const string ToTimeMoreThanFromTime = "Rate.ToTimeMoreThanFromTime";

                public const string UpdateSuccessfully = "Rate.UpdateSuccessFully";

                public const string FinalSuccessfully = "Rate.FinalSuccessfully";

                public const string FinalFailure = "Rate.FinalFailure";

                public const string Closed = "Rate.Closed";

                public const string ChangeFrameSuccessfully = "Rate.ChangeFrameSuccessfully";

                public const string ChangeFrameFailure = "Rate.ChangeFrameFailure";

                public const string NotPrimary = "Rate.NotPrimary";

                public const string NotClosed = "Rate.NotClosed";

                public const string ExpriedIsFrameVisible = "Rate.ExpriedIsFrameVisible";

                public const string NotCurrentYear = "Rate.NotCurrentYear";

            }

            public class Settings
            {
                public const string NotFound = "Settings.NotFound";

                public const string ChangeStatusSuccessFully = "Settings.ChangeStatusSuccessFully";

                public const string ChangeStatusFailure = "Settings.ChangeStatusFailure";

                public const string UpdateSuccessFully = "Settings.UpdateSuccessFully";

                public const string UpdateFailure = "Settings.UpdateFailure";
            }

            public class Maintenances
            {
                public const string NotFound = "Maintenances.NotFound";
                public const string SettingSuccessfully = "Maintenances.SettingSuccessfully";
                public const string SettingFailure = "Maintenances.SettingFailure";
                public const string HasActiveRecord = "Maintenances.HasActiveRecord";
                public const string StartTimeMoreThanEndTime = "Maintenances.StartTimeMoreThanEndTime";
                public const string HasRecordExist = "Maintenances.HasRecordExist";
                public const string StartEndTimeRequired = "Maintenances.StartEndTimeRequired";
                public const string EndTimeMustBeGreaterNow = "Maintenances.EndTimeMustBeGreaterNow";
                public const string HasScheduledActive = "Maintenances.HasScheduledActive";
                public const string StartTimeMoreThanNow = "Maintenances.StartTimeMoreThanNow";
                public const string UpdateSuccessfully = "Maintenances.UpdateSuccessfully";
                public const string UpdateFailure = "Maintenances.UpdateFailure";
                public const string CannotUpdateFinished = "Maintenances.CannotUpdateFinished";
                public const string NotUserRole = "Maintenances.NotUserRole";
                public const string FinishSuccessfully = "Maintenances.FinishSuccessfully";
                public const string FinishFailure = "Maintenances.FinishFailure";
                public const string ExtendSuccessfully = "Maintenances.ExtendSuccessfully";
                public const string ExtendFailure = "Maintenances.ExtendFailure";
                public const string TurnOnUserSuccessfully = "Maintenances.TurnOnUserSuccessfully";
                public const string TurnOnUserFailure = "Maintenances.TurnOnUserFailure";
                public const string UserListEmpty = "Maintenances.UserListEmpty";
                public const string DeletedUserSuccessfully = "Maintenances.DeletedUserSuccessfully";
                public const string DeletedUserFailure = "Maintenances.DeletedUserFailure";
                public const string AllowedSuccessfully = "Maintenances.AllowedSuccessfully";
                public const string AllowedFailure = "Maintenances.AllowedFailure";
                public const string StartTimeTooSoon = "Maintenances.StartTimeTooSoon";
            }

            public class Websites
            {
                public class Menu
                {
                    public const string CreatedSuccessfully = "Websites.Menu.CreatedSuccessfully";
                    public const string CreatedFailure = "Websites.Menu.CreatedFailure";
                    public const string UpdatedSuccessfully = "Websites.Menu.UpdatedSuccessfully";
                    public const string UpdatedFailure = "Websites.Menu.UpdatedFailure";
                    public const string NotFound = "Websites.Menu.NotFound";
                    public const string ActiveSuccessfully = "Websites.Menu.ActiveSuccessfully";
                    public const string ActiveFailure = "Websites.Menu.ActiveFailure";
                    public const string DeleteFailure = "Websites.Menu.DeleteFailure";
                    public const string DeleteSuccessfully = "Websites.Menu.DeleteSuccessfully";
                }

                public class Contact
                {
                    public const string DeleteFailure = "Websites.Contact.DeleteFailure";
                    public const string NotFound = "Websites.Contact.NotFound";
                    public const string DeleteSuccessfully = "Websites.Contact.DeleteSuccessfully";
                    public const string SolutionSuccessfully = "Websites.Contact.SolutionSuccessfully";
                    public const string SolutionFailure = "Websites.Contact.SolutionFailure";
                    public const string IDEmpty = "Websites.Contact.IDEmpty";
                    public const string SolutionEmpty = "Websites.Contact.SolutionEmpty";
                    public const string SpamSuccessfully = "Websites.Contact.SpamSuccessfully";
                    public const string SpamFailure = "Websites.Contact.SpamFailure";
                }

                public class HomePage
                {
                    public const string UpdatedSuccessfully = "Websites.HomePage.UpdatedSuccessfully";
                    public const string NotFound = "Websites.HomePage.NotFound";
                    public const string UpdatedFailure = "Websites.HomePage.UpdatedFailure";
                    public const string SectionsEmpty = "Websites.HomePage.SectionsEmpty";
                    public const string SectionInvalid = "Websites.HomePage.SectionInvalid";
                }

                public class IntroductionPage
                {
                    public const string UpdatedSuccessfully = "Websites.IntroductionPage.UpdatedSuccessfully";
                    public const string NotFound = "Websites.IntroductionPage.NotFound";
                    public const string UpdatedFailure = "Websites.IntroductionPage.UpdatedFailure";
                    public const string SectionsEmpty = "Websites.IntroductionPage.SectionsEmpty";
                    public const string SectionInvalid = "Websites.IntroductionPage.SectionInvalid";
                }

                public class ConfigPage
                {
                    public const string UpdatedSuccessfully = "Websites.ConfigPage.UpdatedSuccessfully";
                    public const string NotFound = "Websites.ConfigPage.NotFound";
                    public const string UpdatedFailure = "Websites.ConfigPage.UpdatedFailure";
                    public const string SectionsEmpty = "Websites.ConfigPage.SectionsEmpty";
                    public const string SectionInvalid = "Websites.ConfigPage.SectionInvalid";
                }
            }

            public class ForgotPassword
            {
                public const string NotExistEmail = "ForgotPassword.NotExistEmail";
                public const string EmailEmpty = "ForgotPassword.EmailEmpty";
                public const string SendRequestSuccessfully = "ForgotPassword.SendRequestSuccessfully";
                public const string SendRequestFailure = "ForgotPassword.SendRequestFailure";
            }
        }

        public static class KeyDBs
        {

        }
    }
}
