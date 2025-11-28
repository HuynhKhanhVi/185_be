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
    //public interface ICloudCDNUploadQueueService
    //{
    //    Task<ResponseUploadFileModel> QueueUploadTask(UploadFileJS uploadFileJS);
    //}

    //public class CloudCDNUploadQueueService : BackgroundService, ICloudCDNUploadQueueService
    //{
    //    private readonly IServiceScopeFactory _iServiceScopeFactory;

    //    public CloudCDNUploadQueueService(IServiceScopeFactory iServiceScopeFactory)
    //    {
    //        _iServiceScopeFactory = iServiceScopeFactory;
    //    }

    //    private readonly Channel<UploadRequestJS> _queueChannel = Channel.CreateUnbounded<UploadRequestJS>();

    //    public Task<ResponseUploadFileModel> QueueUploadTask(UploadFileJS uploadFileJS)
    //    {
    //        TaskCompletionSource<ResponseUploadFileModel> result = new TaskCompletionSource<ResponseUploadFileModel>();

    //        _queueChannel.Writer.TryWrite(new UploadRequestJS
    //        {
    //            UploadFileJS = uploadFileJS,
    //            Result = result
    //        });

    //        return result.Task;
    //    }

    //    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    //    {
    //        await foreach (UploadRequestJS uploadRequest in _queueChannel.Reader.ReadAllAsync(cancellationToken))
    //        {
    //            try
    //            {
    //                using IServiceScope iServiceScope = _iServiceScopeFactory.CreateScope();

    //                ICloudCDNService iCloudCDNService = iServiceScope.ServiceProvider.GetRequiredService<ICloudCDNService>();

    //                ResponseUploadFileModel responseUploadFile = await iCloudCDNService.UploadFile(uploadRequest.UploadFileJS);

    //                uploadRequest.Result.SetResult(responseUploadFile);
    //            }
    //            catch (Exception ex)
    //            {
    //                Console.WriteLine("❌ Upload Cloud CDN thất bại: " + ex.Message);
    //            }
    //        }
    //    }
    //}

    public class UploadBatchRequestJS
    {
        public List<UploadFileJS> UploadFiles { get; set; }
        public TaskCompletionSource<List<ResponseUploadFileModel>> Result { get; set; }
    }

    public interface ICloudCDNUploadQueueService
    {
        Task<ResponseUploadFileModel> QueueUploadTask(UploadFileJS uploadFileJS); // cũ

        Task<List<ResponseUploadFileModel>> QueueUploadBatchTask(List<UploadFileJS> uploadFiles); // mới

        Task<ResponseCloneFileModel> QueueCloneTask(CloneFileJS cloneFFileJS); // mới
    }

    public class CloudCDNUploadQueueService : BackgroundService, ICloudCDNUploadQueueService
    {
        private readonly IServiceScopeFactory _iServiceScopeFactory;
        private readonly Channel<UploadRequestJS> _queueChannel = Channel.CreateUnbounded<UploadRequestJS>(); // cũ
        private readonly Channel<UploadBatchRequestJS> _batchQueueChannel = Channel.CreateUnbounded<UploadBatchRequestJS>(); // mới
        private readonly Channel<CloneRequestJS> _queueCloneChannel = Channel.CreateUnbounded<CloneRequestJS>(); // mới

        public CloudCDNUploadQueueService(IServiceScopeFactory iServiceScopeFactory)
        {
            _iServiceScopeFactory = iServiceScopeFactory;
        }

        // Hàm cũ giữ nguyên
        public Task<ResponseUploadFileModel> QueueUploadTask(UploadFileJS uploadFileJS)
        {
            var tcs = new TaskCompletionSource<ResponseUploadFileModel>();
            _queueChannel.Writer.TryWrite(new UploadRequestJS
            {
                UploadFileJS = uploadFileJS,
                Result = tcs
            });
            return tcs.Task;
        }

        public Task<ResponseCloneFileModel> QueueCloneTask(CloneFileJS cloneFileJS)
        {
            var tcs = new TaskCompletionSource<ResponseCloneFileModel>();

            _queueCloneChannel.Writer.TryWrite(new CloneRequestJS
            {
                CloneFileJS = cloneFileJS,
                Result = tcs
            });

            return tcs.Task;
        }

        // Hàm mới cho multi file
        public Task<List<ResponseUploadFileModel>> QueueUploadBatchTask(List<UploadFileJS> uploadFiles)
        {
            var tcs = new TaskCompletionSource<List<ResponseUploadFileModel>>();
            _batchQueueChannel.Writer.TryWrite(new UploadBatchRequestJS
            {
                UploadFiles = uploadFiles,
                Result = tcs
            });
            return tcs.Task;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            var singleTask = HandleSingleUpload(cancellationToken);
            var batchTask = HandleBatchUpload(cancellationToken);
            var cloneTask = HandleSingleClone(cancellationToken);

            await Task.WhenAll(singleTask, batchTask, cloneTask);
        }

        // Xử lý từng file như cũ
        private async Task HandleSingleUpload(CancellationToken cancellationToken)
        {
            await foreach (UploadRequestJS uploadRequest in _queueChannel.Reader.ReadAllAsync(cancellationToken))
            {
                try
                {
                    using IServiceScope iServiceScope = _iServiceScopeFactory.CreateScope();
                    ICloudCDNService iCloudCDNService = iServiceScope.ServiceProvider.GetRequiredService<ICloudCDNService>();
                    ResponseUploadFileModel responseUploadFile = await iCloudCDNService.UploadFile(uploadRequest.UploadFileJS);
                    uploadRequest.Result.SetResult(responseUploadFile);
                }
                catch (Exception ex)
                {
                    uploadRequest.Result.SetException(ex);
                }
            }
        }

        private async Task HandleSingleClone(CancellationToken cancellationToken)
        {
            await foreach (CloneRequestJS cloneRequest in _queueCloneChannel.Reader.ReadAllAsync(cancellationToken))
            {
                try
                {
                    using IServiceScope iServiceScope = _iServiceScopeFactory.CreateScope();
                    ICloudCDNService iCloudCDNService = iServiceScope.ServiceProvider.GetRequiredService<ICloudCDNService>();
                    ResponseCloneFileModel responseCloneFile = await iCloudCDNService.CloneFile(cloneRequest.CloneFileJS);
                    cloneRequest.Result.SetResult(responseCloneFile);
                }
                catch (Exception ex)
                {
                    cloneRequest.Result.SetException(ex);
                }
            }
        }

        // Xử lý batch multi file
        private async Task HandleBatchUpload(CancellationToken cancellationToken)
        {
            await foreach (UploadBatchRequestJS batchRequest in _batchQueueChannel.Reader.ReadAllAsync(cancellationToken))
            {
                try
                {
                    using IServiceScope iServiceScope = _iServiceScopeFactory.CreateScope();
                    ICloudCDNService iCloudCDNService = iServiceScope.ServiceProvider.GetRequiredService<ICloudCDNService>();

                    // Bạn cần bổ sung phương thức mới trong ICloudCDNService:
                    List<ResponseUploadFileModel> responseList = await iCloudCDNService.UploadFiles(batchRequest.UploadFiles);
                    batchRequest.Result.SetResult(responseList);
                }
                catch (Exception ex)
                {
                    batchRequest.Result.SetException(ex);
                }
            }
        }
    }

}
