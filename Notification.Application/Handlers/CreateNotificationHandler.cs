using Notification.Domain.Dtos.Request;
using Notification.Domain.Interfaces;
using Notification.Application.Validations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Notification.Domain.Entities;
using Notification.Domain.Enums;

namespace Notification.Application.Handlers
{
    public class CreateNotificationHandler : ICreateNotificationHandler
    {
        private readonly ILogger<CreateNotificationHandler> _logger;
        private readonly IRabbitMQClient _rabbitMQClient;
        public CreateNotificationHandler(ILogger<CreateNotificationHandler> logger, IRabbitMQClient rabbitMQClient)
        {
            _logger = logger;
            _rabbitMQClient = rabbitMQClient;
        }
        public async Task<Result<string>> CreateNotification(CreateNotificationRequest request)
        {
            if (request is null) 
            {
                return Result<string>.Failure(new Error(ErrorType.Validation, "Request cannot be empty"));
            }

            if (request.Channel == "a")
            {
                throw new Exception("Teste middleware IExceptionHandler");
            }

            CreateNotificationRequestValidator validator = new CreateNotificationRequestValidator();
            ValidationResult validationResult = validator.Validate(request);
            if (!validationResult.IsValid)
            {
                List<string> fields = new List<string>();
                foreach (var response in validationResult.Errors)
                {
                    _logger.LogError($"Validation error: property: {response.PropertyName}, error message: {response.ErrorMessage}");
                }

                return Result<string>.Failure(new Error(ErrorType.Validation, "A validation error occurred, check the fields value"));
            }
            _logger.LogInformation("Chegou aqui");
            await _rabbitMQClient.SendNotification(request);

            // await _rabbitMQClient.GetNotification();
            return Result<string>.Success("Notification created successfully (TEST)");
        }
    }
}
