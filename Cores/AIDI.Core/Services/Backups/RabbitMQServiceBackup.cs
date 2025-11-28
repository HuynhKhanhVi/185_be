using AIDI.Model.Config;
using AIDI.Model.Systems.Backups;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Backup.Services
{
    public interface IRabbitMQServiceBackupService
    {
        RabbitMQModel Create();

        void RegisterChannel(string channel);

        void Publish(string routingKey, string body, bool mandatory = false, IBasicProperties iBasicProperties = null, string exchange = null);

        EventingBasicConsumer Consume(string channel, Action<object?, string, BasicDeliverEventArgs> callBack);
    }

    public class RabbitMQServiceBackupService : RabbitMQService, IRabbitMQServiceBackupService
    {
        private readonly IAppSettings _iAppSettings;
        private RabbitMQModel _rabbitMQModel;

        public RabbitMQServiceBackupService(IAppSettings iAppSettings)
        {
            _iAppSettings = iAppSettings;
        }

        public EventingBasicConsumer Consume(string channel, Action<object?, string, BasicDeliverEventArgs> callBack)
        {
            return base.Consume(channel, _rabbitMQModel.IModel, callBack);
        }

        public RabbitMQModel Create()
        {
            RabbitMQItemSettingModel rabbitMQItemSetting = _iAppSettings.RabbitMQ.Server1;

            if (rabbitMQItemSetting == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(rabbitMQItemSetting.Host) || string.IsNullOrEmpty(rabbitMQItemSetting.Username) || string.IsNullOrEmpty(rabbitMQItemSetting.Password))
            {
                return null;
            }

            _rabbitMQModel = base.Create(rabbitMQItemSetting.Host, rabbitMQItemSetting.Username, rabbitMQItemSetting.Password);

            return _rabbitMQModel;
        }

        public void Publish(string routingKey, string body, bool mandatory = false, IBasicProperties iBasicProperties = null, string exchange = null)
        {
            base.Publish(_rabbitMQModel.IModel, routingKey, body, mandatory, iBasicProperties, exchange);
        }

        public void RegisterChannel(string channel)
        {
            base.RegisterChannel(channel, _rabbitMQModel.IModel);
        }
    }
}
