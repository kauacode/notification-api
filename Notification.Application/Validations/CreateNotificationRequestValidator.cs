using FluentValidation;
using Notification.Domain.Dtos.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Application.Validations
{
    public class CreateNotificationRequestValidator : AbstractValidator<CreateNotificationRequest>
    {
        public CreateNotificationRequestValidator()
        {
            RuleFor(createNotification => createNotification.Channel)
                .NotEmpty().WithMessage("Channel cannot be empty.");
            RuleFor(createNotification => createNotification.Recipient)
                .NotEmpty().WithMessage("Recipient cannot be empty.");
            RuleFor(createNotification => createNotification.Message)
                .NotEmpty().WithMessage("Message cannot be empty.")
                .MinimumLength(1).WithMessage("Message must have at least 1 character.")
                .MaximumLength(250).WithMessage("Message can have a maximum of 250 characters.");
        }
    }
}
