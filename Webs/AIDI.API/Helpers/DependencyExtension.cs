using AIDI.Core.Authorize;
using AIDI.Core.Caches;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogLogins;
using AIDI.Core.OnlyOffices;
using AIDI.Core.Providers;
using AIDI.Core.SendEmails;
using AIDI.Core.Services;
using AIDI.Core.Services.Archives;
using AIDI.Core.Services.Assets;
using AIDI.Core.Services.Backups;
using AIDI.Core.Services.CalendarFiles;
using AIDI.Core.Services.CalendarJobs;
using AIDI.Core.Services.CalendarJoins;
using AIDI.Core.Services.Calendars;
using AIDI.Core.Services.ChatAwaitConfirms;
using AIDI.Core.Services.ChatFiles;
using AIDI.Core.Services.ChatLink;
using AIDI.Core.Services.ChatMessage;
using AIDI.Core.Services.ChatNotes;
using AIDI.Core.Services.ChatPins;
using AIDI.Core.Services.ChatRemind;
using AIDI.Core.Services.ChatRemindJobs;
using AIDI.Core.Services.ChatRemindUsers;
using AIDI.Core.Services.Chats;
using AIDI.Core.Services.ChatSeen;
using AIDI.Core.Services.ChatUser;
using AIDI.Core.Services.ChatVoteOptions;
using AIDI.Core.Services.ChatVoteResult;
using AIDI.Core.Services.ChatVotes;
using AIDI.Core.Services.ConfigPageSections;
using AIDI.Core.Services.Dashboards;
using AIDI.Core.Services.Departments;
using AIDI.Core.Services.DocumentService;
using AIDI.Core.Services.Emails;
using AIDI.Core.Services.EvaluationCriterias;
using AIDI.Core.Services.Fields;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.FormHandlingResults;
using AIDI.Core.Services.FormHandlings;
using AIDI.Core.Services.Forms;
using AIDI.Core.Services.FormUsers;
using AIDI.Core.Services.HomePageSections;
using AIDI.Core.Services.IntroductionPageSections;
using AIDI.Core.Services.LogSendEmails;
using AIDI.Core.Services.Maintenances;
using AIDI.Core.Services.MonumentFiles;
using AIDI.Core.Services.MonumentHistories;
//using AIDI.Core.Services.MonumentHistories;
using AIDI.Core.Services.Monuments;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.Permissions;
using AIDI.Core.Services.Provinces;
using AIDI.Core.Services.PushNotifications;
using AIDI.Core.Services.RankingAwardTitles;
using AIDI.Core.Services.RatingAwardTitleCriterias;
using AIDI.Core.Services.RatingAwardTitles;
using AIDI.Core.Services.RatingDeptFromPersonalRules;
using AIDI.Core.Services.RatingJobs;
using AIDI.Core.Services.RatingParticipants;
using AIDI.Core.Services.RatingParticipantsExclude;
using AIDI.Core.Services.RatingResults;
using AIDI.Core.Services.Ratings;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.Settings;
using AIDI.Core.Services.SettingSendEmails;
using AIDI.Core.Services.ShareLinks;
using AIDI.Core.Services.StaffFiles;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.StorageFrame;
using AIDI.Core.Services.SystemConfigs;
using AIDI.Core.Services.TaskConfirms;
using AIDI.Core.Services.TaskDepartmentService;
using AIDI.Core.Services.TaskDocumentConfirms;
using AIDI.Core.Services.TaskDocumentFiles;
using AIDI.Core.Services.TaskDocumentHistories;
using AIDI.Core.Services.TaskDocuments;
using AIDI.Core.Services.TaskExtend;
using AIDI.Core.Services.TaskFiles;
using AIDI.Core.Services.TaskHistoryService;
using AIDI.Core.Services.TaskJobs;
using AIDI.Core.Services.TaskLevers;
using AIDI.Core.Services.TaskResults;
using AIDI.Core.Services.TaskUserChecks;
using AIDI.Core.Services.TaskUserService;
using AIDI.Core.Services.TaskWork;
using AIDI.Core.Services.TemplateEmails;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.Services.Users;
using AIDI.Core.Services.Websites;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using Backup.Services;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AIDI.API.Helpers
{
    public static class DependencyExtension
    {
        public static void IncludeDependencyExtension(this IServiceCollection services, IConfiguration configuration)
        {
            #region Services
            services.AddScoped<IAIDIContext, AIDIContext>();

            services.AddScoped<ICacheService, CacheService>();

            services.AddScoped<IUserService, UserService>();

            services.AddScoped<ILogLoginService, LogLoginService>();

            services.AddScoped<IPushNotificationService, PushNotificationService>();

            services.AddScoped<ILogActionService, LogActionService>();
            services.AddScoped<IArchiveService, ArchiveService>();

            services.AddScoped<IUserConcurrentlyService, UserConcurrentlyService>();

            LanguageService.ConfigureDB(configuration.GetSection("AppSettings"));

            services.AddScoped<IProvinceService, ProvinceService>();

            services.AddScoped<IDistrictService, DistrictService>();

            services.AddScoped<IWardService, WardService>();

            services.AddScoped<IStaffService, StaffService>();

            services.AddScoped<IFolderService, FolderService>();

            services.AddScoped<AIDI.Core.Services.Folders.IFileService, AIDI.Core.Services.Folders.FileService>();

            services.AddScoped<IEmailsService, EmailsService>();

            services.AddScoped<ISendCodeService, SendCodeService>();

            services.AddScoped<ITemplateService, TemplateService>();

            services.AddScoped<IFileDataService, FileDataService>();

            services.AddScoped<IFolderRoleService, FolderRoleService>();

            services.AddScoped<IFieldService, FieldService>();

            services.AddScoped<ICalendarService, CalendarService>();

            services.AddScoped<ICalendarFileService, CalendarFileService>();

            services.AddScoped<ICalendarJoinService, CalendarJoinService>();

            services.AddScoped<IAssetService, AssetService>();

            services.AddScoped<IAssetFileService, AssetFileService>();

            services.AddScoped<IDepartmentService, DepartmentService>();

            services.AddScoped<IBorrowService, BorrowService>();

            services.AddScoped<IBorrowAssetService, BorrowAssetService>();

            services.AddScoped<IBorrowAssetHistoryService, BorrowAssetHistoryService>();

            services.AddScoped<ISettingService, SettingService>();

            services.AddScoped<ITaskService, TaskService>();

            services.AddScoped<ITaskUserService, TaskUserService>();

            services.AddScoped<ITaskChatService, TaskChatService>();

            services.AddScoped<ITaskHistoryService, TaskHistoryService>();

            services.AddScoped<ITaskFileService, TaskFileService>();

            services.AddScoped<IFileShareService, FileShareService>();

            services.AddScoped<IAlertService, AlertService>();

            services.AddScoped<ITaskDepartmentService, TaskDepartmentService>();

            services.AddScoped<ITaskWorkService, TaskWorkService>();

            services.AddScoped<IRolesDepartmentService, RolesDepartmentService>();

            services.AddScoped<ICloudCDNService, CloudCDNService>();

            services.AddSingleton<ICloudCDNUploadQueueService, CloudCDNUploadQueueService>();

            services.AddSingleton<ICloudCDNCreateQueueService, CloudCDNCreateQueueService>();

            services.AddSingleton<ICloudCDNDeleteQueueService, CloudCDNDeleteQueueService>();

            services.AddSingleton<ISendEmailQueueService, SendEmailQueueService>();

            services.AddScoped<IOnlyOfficeService, OnlyOfficeService>();

            services.AddScoped<ITaskExtendService, TaskExtendService>();

            services.AddScoped<ITaskResultService, TaskResultService>();

            services.AddScoped<ISystemConfigServices, SystemConfigServices>();

            services.AddScoped<ISignalRHelperService, SignalRHelperService>();

            services.AddScoped<ITaskJobService, TaskJobService>();

            services.AddScoped<INotificationService, NotificationService>();

            services.AddScoped<ITemplateSendEmailService, TemplateSendEmailService>();

            services.AddHostedService(provider => (CloudCDNCreateQueueService)provider.GetRequiredService<ICloudCDNCreateQueueService>());

            services.AddHostedService(provider => (CloudCDNUploadQueueService)provider.GetRequiredService<ICloudCDNUploadQueueService>());

            services.AddHostedService(provider => (CloudCDNDeleteQueueService)provider.GetRequiredService<ICloudCDNDeleteQueueService>());

            services.AddHostedService(provider => (SendEmailQueueService)provider.GetRequiredService<ISendEmailQueueService>());

            services.AddScoped<IEmailProvider, EmailProvider>();

            services.AddScoped<ISendEmailService, SendEmailService>();

            services.AddScoped<ITemplateSendEmailUtil, TemplateSendEmailUtil>();

            services.AddScoped<ISettingNotificationService, SettingNotificationService>();

            services.AddScoped<IStaffFileService, StaffFileService>();

            services.AddScoped<ICalendarJobService, CalendarJobService>();

            services.AddScoped<ITaskDocumentService, TaskDocumentService>();
            services.AddScoped<ITaskUserCheckServices, TaskUserCheckServices>();

            services.AddScoped<IDocumentService, DocumentService>();


            services.AddScoped<IEvaluationCriteriasService, EvaluationCriteriasService>();

            services.AddScoped<IRankingAwardTitlesService, RankingAwardTitlesService>();

            services.AddScoped<IRatingsService, RatingsService>();

            services.AddScoped<IRatingParticipantsService, RatingParticipantsService>();

            services.AddScoped<IRatingAwardTitleCriteriasService, RatingAwardTitleCriteriasService>();

            services.AddScoped<IRatingAwardTitlesService, RatingAwardTitlesService>();

            services.AddScoped<IStorageFrameService, StorageFrameService>();

            services.AddScoped<IRatingDeptFromPersonalRulesService, RatingDeptFromPersonalRulesService>();

            services.AddScoped<IRatingResultService, RatingResultsService>();
            services.AddScoped<IAuthorizationFilter, AuthorizeTaskAttributeFilter>();

            services.AddScoped<ISettingSendEmailService, SettingSendEmailService>();

            services.AddScoped<ITaskDocumentFileService, TaskDocumentFileService>();

            services.AddScoped<ITaskDocumentHistoriesServices, TaskDocumentHistoriesServices>();

            services.AddScoped<ITaskDocumentConfirmServices, TaskDocumentConfirmServices>();

            services.AddScoped<ITaskLevelServices, TaskLevelServices>();

            services.AddScoped<ILogSendEmailService, LogSendEmailService>();

            services.AddScoped<ITaskConfirmServices, TaskConfirmServices>();

            services.AddScoped<IRatingJobsService, RatingJobsService>();

            services.AddScoped<IRatingParticipantsExcludeService, RatingParticipantsExcludeService>();

            services.AddScoped<IMonumentService, MonumentService>();

            services.AddScoped<IMonumentFileService, MonumentFileService>();

            services.AddScoped<IMonumentHistoryService, MonumentHistoryService>();

            services.AddScoped<IMonumentSectionService, MonumentSectionService>();

            services.AddScoped<IMaintenanceSessionsService, MaintenanceSessionsService>();

            services.AddScoped<IMaintenanceAllowdUsersService, MaintenanceAllowedUsersService>();

            services.AddScoped<IMaintenanceLogsService, MaintenanceLogsService>();

            services.AddScoped<IChatService, ChatService>();

            services.AddScoped<IChatSeenService, ChatSeenService>();

            services.AddScoped<IChatMessageService, ChatMessageService>();

            services.AddScoped<IChatUserService, ChatUserService>();

            services.AddScoped<IChatFileService, ChatFileService>();

            services.AddScoped<IChatEventService, ChatEventService>();

            services.AddScoped<IChatAwaitConfirmServices, ChatAwaitConfirmServices>();

            services.AddScoped<IChatLinkServices, ChatLinkServices>();

            services.AddScoped<IChatNoteServices, ChatNoteServices>();

            services.AddScoped<IChatVoteServices, ChatVoteServices>();
            services.AddScoped<IEmailsService, EmailsService>();

            services.AddScoped<IChatVoteOptionServices, ChatVoteOptionServices>();

            services.AddScoped<IChatVoteResultServices, ChatVoteResultServices>();

            services.AddScoped<IMaintenanceJobsService, MaintenanceJobsService>();

            services.AddScoped<ISettingDashboardService, SettingDashboardService>();

            services.AddScoped<IMenuManagementsService, MenuManagementsService>();

            services.AddScoped<IChatRemindServices, ChatRemindServices>();

            services.AddScoped<IChatRemindUserServices, ChatRemindUserServices>();

            services.AddScoped<IChatRemindJobServices, ChatRemindJobServices>();

            services.AddScoped<IChatPinService, ChatPinService>();

            services.AddScoped<IContactManagementsService, ContactManagementsService>();

            services.AddScoped<IHomePageSectionsService, HomePageSectionsService>();

            services.AddScoped<IIntroductionPageSectionService, IntroductionPageSectionsService>();

            services.AddScoped<IConfigPageSectionsService, ConfigPageSectionsService>();

            services.AddScoped<INewManagementsService, NewManagementsService>();

            services.AddScoped<IRabbitMQService, RabbitMQService>();

            services.AddScoped<IRabbitMQServiceBackupService, RabbitMQServiceBackupService>();

            services.AddScoped<IBackupsService, BackupsService>();

            services.AddScoped<IFormHandlingResultsServices, FormHandlingResultsServices>();

            services.AddScoped<IPushNotificationService, PushNotificationService>();

            #region Role
            services.AddScoped<IActionInFunctionsService, ActionInFunctionsService>();

            services.AddScoped<IActionService, ActionService>();

            services.AddScoped<IFunctionService, FunctionService>();

            services.AddScoped<IPermissionService, PermissionService>();

            services.AddScoped<IRoleService, RoleService>();

services.AddScoped<IShareLinkService, ShareLinkService>();

 services.AddScoped<IFormServices, FormServices>();

            services.AddScoped<IFormHandlingServices, FormHandlingServices>();

            services.AddScoped<IFormUserServices, FormUserServices>();

            #endregion
            #endregion
        }
    }
}
