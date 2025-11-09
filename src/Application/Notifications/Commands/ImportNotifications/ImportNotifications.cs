using System.Text.Json;
using MOCIIP_Backend.Application.Common.Interfaces;
using MOCIIP_Backend.Domain.Entities;
using MediatR;
using MOCIIP_Backend.Application.Notifications.Queries.GetAllNotifications;
using FluentValidation;

namespace MOCIIP_Backend.Application.Notifications.Commands.ImportNotifications;

public record ImportNotificationsCommand : IRequest<int>
{
    public List<NotificationDto>? Notifications { get; init; }
}

public class ImportNotificationsCommandValidator : AbstractValidator<ImportNotificationsCommand>
{
    public ImportNotificationsCommandValidator()
    {
        RuleFor(x => x.Notifications)
            .NotNull().WithMessage("Notifications list cannot be null.")
            .NotEmpty().WithMessage("Notifications list cannot be empty.");

        RuleForEach(x => x.Notifications!).ChildRules(notification =>
        {
            notification.RuleFor(dto => dto.Id)
                .GreaterThan(0).WithMessage("Notification ID must be greater than 0.");

            notification.RuleFor(dto => dto.Alias)
                .NotEmpty().WithMessage("Alias cannot be empty.")
                .MaximumLength(100).WithMessage("Alias must not exceed 100 characters.");

            notification.RuleFor(dto => dto.Language)
                .NotEmpty().WithMessage("Language cannot be empty.")
                .MaximumLength(10).WithMessage("Language must not exceed 10 characters."); // Assuming a short language code like 'en-US'

            notification.RuleFor(dto => dto.EmailContent)
                .NotEmpty().When(dto => dto.IsEmail).WithMessage("Email content cannot be empty when IsEmail is true.")
                .MaximumLength(500).When(dto => dto.IsEmail).WithMessage("Email content must not exceed 500 characters.");

            notification.RuleFor(dto => dto.SmsContent)
                .NotEmpty().When(dto => dto.IsSms).WithMessage("SMS content cannot be empty when IsSms is true.")
                .MaximumLength(150).When(dto => dto.IsSms).WithMessage("SMS content must not exceed 150 characters.");
        });
    }
}
public class ImportNotificationsCommandHandler : IRequestHandler<ImportNotificationsCommand, int>
{
    private readonly IApplicationDbContext _context;

    public ImportNotificationsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(ImportNotificationsCommand request, CancellationToken cancellationToken)
    {
        var notifications = request.Notifications;
        if (notifications == null) return 0;
        int count = 0;
        foreach (var dto in notifications)
        {
            var entity = await _context.Messages.FindAsync(new object[] { dto.Id }, cancellationToken);
            if (entity != null)
            {
                entity.Update(dto.Alias, dto.IsActive, dto.IsSms, dto.IsEmail, dto.EmailContent, dto.SmsContent);
            }
            else
            {
                var newEntity = new Message
                {
                    Id = dto.Id,
                    Alias = dto.Alias,
                    IsActive = dto.IsActive,
                    IsSms = dto.IsSms,
                    IsEmail = dto.IsEmail,
                    EmailContent = dto.EmailContent,
                    SmsContent = dto.SmsContent,
                    Language = dto.Language
                };
                await _context.Messages.AddAsync(newEntity, cancellationToken);
            }
            count++;
        }
        await _context.SaveChangesAsync(cancellationToken);
        return count;
    }
}
