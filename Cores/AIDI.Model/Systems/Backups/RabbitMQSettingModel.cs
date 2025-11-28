using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.Backups
{
    public class RabbitMQSettingModel
    {
        public RabbitMQItemSettingModel Server1 { get; set; }

        public RabbitMQChannelSettingModel Channels { get; set; }
    }
}
