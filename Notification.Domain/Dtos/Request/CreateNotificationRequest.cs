namespace Notification.Domain.Dtos.Request
{
    public sealed class CreateNotificationRequest
    {
        public required string Channel { get; set; }
        public required string Recipient { get; set; }
        public required string Message { get; set; }
        public string? Priority { get; set;  }
    }
}
