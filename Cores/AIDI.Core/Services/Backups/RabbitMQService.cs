using AIDI.Model.Systems.Backups;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backup.Services
{
    public interface IRabbitMQService
    {
        RabbitMQModel Create(string host, string username, string password);

        void RegisterChannel(string channel, IModel iModel, bool durable = false, bool exclusive = false, bool autoDelete = false, IDictionary<string, object> arguments = null);

        void Publish(IModel iModel, string routingKey, string body, bool mandatory = false, IBasicProperties iBasicProperties = null, string exchange = "");

        EventingBasicConsumer Consume(string channel, IModel iModel, Action<object?, string, BasicDeliverEventArgs> callBack);
    }

    public class RabbitMQService : IRabbitMQService
    {
        public EventingBasicConsumer Consume(string channel, IModel iModel, Action<object?, string, BasicDeliverEventArgs> callBack)
        {
            EventingBasicConsumer eventingBasicConsumer = new EventingBasicConsumer(iModel);

            eventingBasicConsumer.Received += (ch, ea) =>
            {
                string message = Encoding.UTF8.GetString(ea.Body.ToArray());

                if (callBack != null)
                {
                    callBack(ch, message, ea);
                }
            };

            iModel.BasicConsume(channel, true, eventingBasicConsumer);

            return eventingBasicConsumer;
        }

        public RabbitMQModel Create(string host, string username, string password)
        {
            ConnectionFactory connectionFactory = new ConnectionFactory()
            {
                HostName = host,
                UserName = username,
                Password = password
            };

            IConnection iConnection = connectionFactory.CreateConnection();
            IModel iModel = iConnection.CreateModel();

            return new RabbitMQModel
            {
                ConnectionFactory = connectionFactory,
                IConnection = iConnection,
                IModel = iModel
            };
        }

        public void Publish(IModel iModel, string routingKey, string body, bool mandatory = false, IBasicProperties iBasicProperties = null, string exchange = "")
        {
            byte[] bytes = Encoding.UTF8.GetBytes(body);

            if (exchange == null)
            {
                exchange = "";
            }

            iModel.BasicPublish(
                exchange,
                routingKey,
                mandatory,
                iBasicProperties,
                bytes
            );
        }

        public void RegisterChannel(string channel, IModel iModel, bool durable = false, bool exclusive = false, bool autoDelete = false, IDictionary<string, object> arguments = null)
        {
            iModel.QueueDeclare(queue: channel,
                     durable,
                     exclusive,
                     autoDelete,
                     arguments);
        }
    }
}
