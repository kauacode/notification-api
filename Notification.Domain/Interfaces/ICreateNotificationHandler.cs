using Notification.Domain.Dtos.Request;
using Notification.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Domain.Interfaces
{
    public interface ICreateNotificationHandler
    {
        Task<Result<string>> CreateNotification(CreateNotificationRequest request);
    }
}
