using Notification.Domain.Dtos.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Domain.Interfaces
{
    public interface IRabbitMQClient
    {
        Task SendNotification(CreateNotificationRequest request);
    }
}
