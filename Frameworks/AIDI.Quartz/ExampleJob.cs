using AIDI.Core.Hubs;
using AIDI.Core.PushNotifications;
using AIDI.Core.Services;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model;
using Microsoft.AspNet.SignalR.Messaging;
using Microsoft.AspNetCore.SignalR;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Quartz
{
    public class ExampleJob : IJob
    {
        public ExampleJob()
        {
            
        }

        public Task Execute(IJobExecutionContext iJobExecutionContext)
        {
            try
            {
                Console.WriteLine("ExampleJob");
            }
            catch
            {
                return Task.CompletedTask;
            }

            return Task.CompletedTask;
        }
    }
}
