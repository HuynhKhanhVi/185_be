using AIDI.JS.CloudCDNs;
using AIDI.JS.SendEmails;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.Model.Systems.SendEmails;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace AIDI.Core.SendEmails
{
    public interface ISendEmailQueueService
    {
        Task<ResponseSendEmailModel> QueueSendEmailTask(SendEmailJS sendEmailJS);
    }

    public class SendEmailQueueService : BackgroundService, ISendEmailQueueService
    {
        private readonly IServiceScopeFactory _iServiceScopeFactory;

        public SendEmailQueueService(IServiceScopeFactory iServiceScopeFactory)
        {
            _iServiceScopeFactory = iServiceScopeFactory;
        }

        private readonly Channel<SendEmailRequestJS> _queueChannel = Channel.CreateUnbounded<SendEmailRequestJS>();

        public Task<ResponseSendEmailModel> QueueSendEmailTask(SendEmailJS uploadFileJS)
        {
            TaskCompletionSource<ResponseSendEmailModel> result = new TaskCompletionSource<ResponseSendEmailModel>();

            _queueChannel.Writer.TryWrite(new SendEmailRequestJS
            {
                SendEmailJS = uploadFileJS,
                Result = result
            });

            return result.Task;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            await foreach (SendEmailRequestJS sendEmailRequest in _queueChannel.Reader.ReadAllAsync(cancellationToken))
            {
                try
                {
                    using IServiceScope iServiceScope = _iServiceScopeFactory.CreateScope();

                    ISendEmailService iSendEmailService = iServiceScope.ServiceProvider.GetRequiredService<ISendEmailService>();

                    ResponseSendEmailModel responseUploadFile = null;

                    responseUploadFile = await iSendEmailService.SendEmail(sendEmailRequest.SendEmailJS);

                    sendEmailRequest.Result.SetResult(responseUploadFile);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Gửi thư thất bại: " + ex.Message);
                }
            }
        }
    }
}
