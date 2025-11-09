using FluentValidation;
using NotificationManager.Application.Common.Interfaces;
using NotificationManager.Application.Common.Security;
using NotificationManager.Domain.Constants;
using NotificationManager.Domain.Entities;

namespace NotificationManager.Application.Notifications.Commands.UpdateNotifications;

[Authorize(Policy = PermissionName.Notifications_Update)]
public record UpdateNotificationsCommand : IRequest<string>
{
    public int Id { get; set; }
    public string? Alias { get; set; }
    public string? EmailContent { get; set; }
    public string? SmsContent { get; set; }
    public bool IsActive { get; set; }
    public bool IsSms { get; set; }
    public bool IsEmail { get; set; }
}

public class UpdateNotificationsCommandValidator : AbstractValidator<UpdateNotificationsCommand>
{
    public UpdateNotificationsCommandValidator()
    {
        RuleFor(v => v.Id)
            .GreaterThan(0);

        RuleFor(v => v.Alias)
            .NotEmpty()
            .MaximumLength(100);

        // RuleFor(v => v.EmailContent)
        //     .NotEmpty().When(v=>v.IsEmail)
        //     .MaximumLength(500);

        // RuleFor(v => v.SmsContent)
        //     .NotEmpty().When(v=>v.IsSms)
        //     .MaximumLength(150);
    }
}

public class UpdateNotificationsCommandHandler : IRequestHandler<UpdateNotificationsCommand, string>
{
    private readonly IApplicationDbContext _context;

    public UpdateNotificationsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> Handle(UpdateNotificationsCommand request, CancellationToken cancellationToken)
    {
        var message = await _context.Messages.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        Guard.Against.NotFound(nameof(request.Id), message);

        message.Update(request.Alias,
            request.IsActive,
            request.IsSms,
            request.IsEmail,
            request.EmailContent,
            request.SmsContent);

        await _context.SaveChangesAsync(cancellationToken);

        return message.Id.ToString();
    }
}
