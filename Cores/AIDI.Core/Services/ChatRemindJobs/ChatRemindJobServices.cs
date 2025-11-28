using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.ChatMessage;
using AIDI.Core.Services.ChatRemindUsers;
using AIDI.Core.Services.ChatUser;
using AIDI.Core.SignalR;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Chats;
using AIDI.Model.Config;
using AIDI.Model.Databases.ChatMessage;
using AIDI.Model.Databases.ChatRemindJobs;
using AIDI.Model.Databases.ChatReminds;
using AIDI.Model.Databases.TaskJobs;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using static AIDI.Define.LogActionConstants.Content;
using static AIDI.Helper.JobHelpers;

namespace AIDI.Core.Services.ChatRemindJobs
{
    public interface IChatRemindJobServices
    {
        void RemindCalculation(string chatRemindID, DateTime remindTime, string chatID, int? repeatType, bool isChangeJob = false);
    }

    public class ChatRemindJobServices : IChatRemindJobServices
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IChatMessageService _iChatMessageService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly IChatUserService _iChatUserService;
        private readonly IChatRemindUserServices _iChatRemindUserServices;
        public ChatRemindJobServices(ICore2Context iCore2Context,
            IChatMessageService iChatMessageService,
            ISignalRHelperService iSignalRHelperService,
            IChatUserService iChatUserService,
            IChatRemindUserServices iChatRemindUserServices
            )
        {
            _iCore2Context = iCore2Context;
            _iChatMessageService = iChatMessageService;
            _iSignalRHelperService = iSignalRHelperService;
            _iChatUserService = iChatUserService;
            _iChatRemindUserServices = iChatRemindUserServices;
        }

        public void RemindCalculation(string chatRemindID, DateTime remindTime, string chatID, int? repeatType, bool isChangeJob = false)
        {
            try
            {
                if (isChangeJob)
                {
                    List<ChatRemindJobModel> oldJobs = _iCore2Context.Query<ChatRemindJobModel>("select * from ChatRemindJobs where ChatRemindID = @ChatRemindID And Status = 0", new
                    {
                        ChatRemindID = chatRemindID
                    }).ToList();

                    if (oldJobs != null && oldJobs.Count() > 0)
                    {
                        _iCore2Context.Execute(@"UPDATE ChatRemindJobs SET Status = 1 WHERE JobId in 
                (select JobId from ChatRemindJobs where ChatRemindID = @ChatRemindID And Status = 0)", new { ChatRemindID = chatRemindID });

                        for (int i = 0; i < oldJobs.Count(); i++)
                        {
                            Hangfire.BackgroundJob.Delete(oldJobs[i].JobId);
                        }
                    }

                    Hangfire.RecurringJob.RemoveIfExists($"ChatRemindRepeat_{chatRemindID}");
                }

                string jobId = "";

                if (repeatType == (int)ChatRemindConstants.RepeatType.NotRepeat)
                {
                    var delay = remindTime - DateTime.Now;
                    if (delay.TotalSeconds < 0) delay = TimeSpan.FromSeconds(1);
                    jobId = Hangfire.BackgroundJob.Schedule(() => RunRepeat(chatRemindID, remindTime, chatID), delay);
                }
                else
                {
                    jobId = $"ChatRemindRepeat_{chatRemindID}";
                    Hangfire.RecurringJob.AddOrUpdate(jobId,
                                    () => RunRepeat(chatRemindID, remindTime, chatID),
                                    (repeatType == (int)ChatRemindConstants.RepeatType.Daily) ?
                                    CronHelper.DailyAt(remindTime) :
                                    repeatType == (int)ChatRemindConstants.RepeatType.Weekly ?
                                    CronHelper.WeeklyAt(remindTime) :
                                    CronHelper.MonthlyAt(remindTime)
                                    ,
                new Hangfire.RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time"),
                    QueueName = "critical",
                    MisfireHandling = MisfireHandlingMode.Relaxed
                });
                }

                ChatRemindJobModel model = new ChatRemindJobModel
                {
                    ChatRemindID = chatRemindID,
                    Time = remindTime,
                    JobId = jobId,
                    Status = (int)RatingJobsConstant.Status.Active,
                    Type = (int)RatingJobsConstant.Type.ScheduleEveryDay,
                };
                _saveChatRemindJob(model);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void RunRepeat(string chatRemindID, DateTime remindTime, string chatID)
        {
            ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();

            string listUserJoinRemind = _iChatRemindUserServices.GetUserAcceptRemind(chatID, chatRemindID);

            if (listUserJoinRemind != null && listUserJoinRemind.Length > 0)
            {
                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {

                        chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                        chatMessageCreateJS.ChatID = chatID;
                        chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                        chatMessageCreateJS.Content = "Nhắc hẹn";
                        chatMessageCreateJS.SenderID = "";
                        chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Remind;
                        chatMessageCreateJS.EventID = chatRemindID;
                        chatMessageCreateJS.ListUserJoinRemind = listUserJoinRemind;

                        bool excuteChatMessage = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (excuteChatMessage)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            LogServerService.LogError("Error");
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        LogServerService.LogError(ex.ToString());
                    }
                }


                //List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreateJS.ChatID).ToList();

                List<string> listUserID = listUserJoinRemind.Split(',').ToList();
                _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreateJS);
            }
        }

        private void _saveChatRemindJob(ChatRemindJobModel model)
        {
            _iCore2Context.Execute($@"
                Insert Into ChatRemindJobs (ChatRemindID, JobId, [Time], [Status], [Type])
                values (@ChatRemindID, @JobId, @Time, @Status, @Type)
            ", model);
        }
    }
}
