using AIDI.Core.Hubs;
using Google.Cloud.PubSub.V1;
using Grpc.Auth;
using Grpc.Core;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace AIDI.Core.Services
{
    public class PubSubListener : BackgroundService
    {
        private readonly string _projectId = "aidi-6e547";
        private readonly string _subscriptionId = "topic-sub";
        private readonly IHubContext<GmailHub> _hubContext;

        public PubSubListener(IHubContext<GmailHub> hubContext)
        {
            _hubContext = hubContext;
        }

        [Obsolete]
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var subscriptionName = SubscriptionName.FromProjectSubscription(_projectId, _subscriptionId);
            var credentials = Google.Apis.Auth.OAuth2.GoogleCredential
                .FromFile("google-credentials.json");

            // Convert GoogleCredential to ChannelCredentials
            var channelCredentials = credentials.ToChannelCredentials();

            SubscriberClient subscriber = await SubscriberClient.CreateAsync(
                subscriptionName,
                new SubscriberClient.ClientCreationSettings(credentials: channelCredentials) 
            );

            await subscriber.StartAsync((msg, cancel) =>
            {
                try
                {
                    string decoded = System.Text.Encoding.UTF8.GetString(msg.Data.ToArray());
                    var data = JsonConvert.DeserializeObject<GmailPubSubMessage>(decoded);
                    var email = data.emailAddress.Trim().ToLower();
                    Console.WriteLine($"📨 Received Pub/Sub event for user: {email}");

                    if (GmailHub.ConnectedEmails.TryGetValue(email, out var connections))
                    {
                        foreach (var conn in connections)
                        {
                            _hubContext.Clients.Client(conn).SendAsync("message", data);
                        }
                    }

                    return Task.FromResult(SubscriberClient.Reply.Ack);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ PubSub error: {ex}");
                    return Task.FromResult(SubscriberClient.Reply.Nack);
                }
            });
        }
    }

    public class GmailPubSubMessage
    {
        public string emailAddress { get; set; }
        public string historyId { get; set; }
        public string message { get; set; }
        public string type { get; set; }
    }
}
