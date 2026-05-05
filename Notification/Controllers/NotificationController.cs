using Microsoft.AspNetCore.Mvc;
using Notification.Domain.Interfaces;
using Notification.Domain.Dtos.Request;
using Notification.Domain.Dtos.Response;
using System.Net;

namespace Notification.Controllers
{
    [ApiController]
    [Route("[notifications]")]
    public class NotificationController : ControllerBase
    {
        private readonly ILogger<NotificationController> _logger;
        private readonly ICreateNotificationHandler _createNotificationHandler;

        public NotificationController(ILogger<NotificationController> logger, ICreateNotificationHandler createNotificationHandler)
        {
            _logger = logger;
            _createNotificationHandler = createNotificationHandler;
        }

        [HttpPost(Name = "CreateNotifications")]
        public async Task<CreateNotificationResponse> CreateNotifications(CreateNotificationRequest request)
        {
            try
            {
                var response = await _createNotificationHandler.CreateNotification(request);

                var responseFinal = new CreateNotificationResponse();
                if (response.Success) // todo: validar se devemos fazer !response.Success para usar o principio do fail fast
                {
                    responseFinal.StatusCode = (int)HttpStatusCode.OK;
                    responseFinal.Message = "Notification created successfully";
                    _logger.LogInformation($"Notification created successfully for recipient: {request.Recipient}");
                    return responseFinal;
                }

                responseFinal.StatusCode = (int)HttpStatusCode.BadRequest;
                responseFinal.Message = "An error occurred during the creation of the notification";
                _logger.LogError($"Failed to create notification for recipient: {request.Recipient}. Error: {response.Message}");

                return responseFinal;
            }
            catch (Exception ex)
            {
                _logger.LogCritical("An unexpected error occurred while creating notification for recipient: {Recipient}. Error: {ErrorMessage}", request.Recipient, ex.Message);
                return new CreateNotificationResponse
                {
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Message = $"An unexpected error occurred"
                };
            }
        }
    }
}
