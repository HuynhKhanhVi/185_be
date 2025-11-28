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
    public interface ICloudCDNDeleteQueueService
    {
        Task<ResponseDeleteFileModel> QueueDeleteTask(DeleteFileJS deleteFileJS);
    }

    public class CloudCDNDeleteQueueService : BackgroundService, ICloudCDNDeleteQueueService
    {
        private readonly IServiceScopeFactory _iServiceScopeFactory;

        public CloudCDNDeleteQueueService(IServiceScopeFactory iServiceScopeFactory)
        {
            _iServiceScopeFactory = iServiceScopeFactory;
        }

        private readonly Channel<DeleteRequestJS> _queueChannel = Channel.CreateUnbounded<DeleteRequestJS>();

        public Task<ResponseDeleteFileModel> QueueDeleteTask(DeleteFileJS deleteFileJS)
        {
            TaskCompletionSource<ResponseDeleteFileModel> result = new TaskCompletionSource<ResponseDeleteFileModel>();

            _queueChannel.Writer.TryWrite(new DeleteRequestJS
            {
                DeleteFileJS = deleteFileJS,
                Result = result
            });

            return result.Task;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            await foreach (DeleteRequestJS deleteRequest in _queueChannel.Reader.ReadAllAsync(cancellationToken))
            {
                try
                {
                    using IServiceScope iServiceScope = _iServiceScopeFactory.CreateScope();

                    ICloudCDNService iCloudCDNService = iServiceScope.ServiceProvider.GetRequiredService<ICloudCDNService>();

                    ResponseDeleteFileModel responseDeleteFile = await iCloudCDNService.DeleteFile(deleteRequest.DeleteFileJS);

                    deleteRequest.Result.SetResult(responseDeleteFile);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Xóa tệp tin Cloud CDN thất bại: " + ex.Message);
                }
            }
        }
    }
}
