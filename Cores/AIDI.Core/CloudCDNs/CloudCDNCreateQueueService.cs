using AIDI.JS.CloudCDNs;
using AIDI.Model.Systems.CloudCDNs;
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

namespace AIDI.Core.CloudCDNs
{
    public interface ICloudCDNCreateQueueService
    {
        Task<ResponseCreateFileModel> QueueCreateTask(CreateFileCloudJS createFileCloudJS); 
    }

    public class CloudCDNCreateQueueService : BackgroundService, ICloudCDNCreateQueueService
    {
        private readonly IServiceScopeFactory _iServiceScopeFactory;
        private readonly Channel<CreateFileUploadJS> _queueChannel = Channel.CreateUnbounded<CreateFileUploadJS>();

        public CloudCDNCreateQueueService(IServiceScopeFactory iServiceScopeFactory)
        {
            _iServiceScopeFactory = iServiceScopeFactory;
        }

        public Task<ResponseCreateFileModel> QueueCreateTask(CreateFileCloudJS createFileCloudJS)
        {
            TaskCompletionSource<ResponseCreateFileModel> result = new TaskCompletionSource<ResponseCreateFileModel>();

            _queueChannel.Writer.TryWrite(new CreateFileUploadJS
            {
                CreateFileCloudJS = createFileCloudJS,
                Result = result
            });

            return result.Task;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            await foreach (CreateFileUploadJS createFileUploadJS in _queueChannel.Reader.ReadAllAsync(cancellationToken))
            {
                try
                {
                    using IServiceScope iServiceScope = _iServiceScopeFactory.CreateScope();

                    ICloudCDNService iCloudCDNService = iServiceScope.ServiceProvider.GetRequiredService<ICloudCDNService>();

                    ResponseCreateFileModel responseDeleteFile = await iCloudCDNService.CreateFile(createFileUploadJS.CreateFileCloudJS);

                    createFileUploadJS.Result.SetResult(responseDeleteFile);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Tạo tệp tin Cloud CDN thất bại: " + ex.Message);
                }
            }
        }
    }
}
