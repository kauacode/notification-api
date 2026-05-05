using Notification.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Domain.Entities
{
    public class Error
    {
        public ErrorType Type { get; }
        public string Message { get; }

        public Error(ErrorType type, string message)
        {
            Type = type;
            Message = message;
        }
    }
}
