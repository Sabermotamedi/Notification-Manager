using FluentValidation;
using NotificationManager.Application.Common.Interfaces;
using NotificationManager.Application.Common.Models;
using NotificationManager.Domain.Events;
using NotificationManager.Domain.NotificationTokens;

namespace NotificationManager.Application.Notifications.Commands.SendSMS;

public record SendSMSCommand : IRequest<Result>
{
    public string PhoneNumber { get; init; } = null!;
    public string? Message { get; init; }
    public string? Language { get; init; }
}

public class SendSMSCommandValidator : AbstractValidator<SendSMSCommand>
{
    public SendSMSCommandValidator()
    {
        RuleFor(v => v.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required")
            .Matches(@"^[79]\d{7}$").WithMessage("Phone number must be an 8-digit Omani number starting with 7 or 9.");
    }
}

public class SendSMSCommandHandler : IRequestHandler<SendSMSCommand, Result>
{
    private readonly IMediator _mediator;
    private readonly IUser _user;

    public SendSMSCommandHandler(IMediator mediator, IUser user)
    {
        _mediator = mediator;
        _user = user;
    }

    public async Task<Result> Handle(SendSMSCommand request, CancellationToken cancellationToken)
    {
        // Generate a test OTP for testing purposes
        var testOtp = new Random().Next(100000, 999999).ToString();
        
        // Use the language from request or default to user's language or "en"
        var language = request.Language ?? _user.Language ?? "en";

        // Create notification event similar to Login command
        NotificationEvent notificationEvent = new NotificationEvent(
            language,
            EventNames.SendOtp,
            request.PhoneNumber,
            null, // No email for SMS test
            new MessageVariables()
            {
                OtpCode = testOtp
            });

        await _mediator.Publish(notificationEvent, cancellationToken);

        return Result.Success();
    }
}

