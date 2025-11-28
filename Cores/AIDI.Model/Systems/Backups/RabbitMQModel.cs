using RabbitMQ.Client;

namespace AIDI.Model.Systems.Backups
{
    public class RabbitMQModel
    {
        public ConnectionFactory ConnectionFactory { get; set; }

        public IConnection IConnection { get; set; }

        public IModel IModel { get; set; }
    }
}
