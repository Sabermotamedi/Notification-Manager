using NotificationManager.Application.Common.Interfaces;
using NotificationManager.Application.Common.Security;
using NotificationManager.Domain.Constants;
using NotificationManager.Domain.Entities;

namespace NotificationManager.Application.Notifications.Queries.GetNotification;

[Authorize(Policy = PermissionName.Notifications_GetNotification)]

public class GetNotificationQuery : IRequest<GetNotificationDto>
{
    public int? NotificationId { get; init; }
}

public class GetNotificationQueryValidator : AbstractValidator<GetNotificationQuery>
{
    public GetNotificationQueryValidator()
    {
    }
}

public class GetNotificationQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetNotificationQuery, GetNotificationDto>
{
    public async Task<GetNotificationDto> Handle(GetNotificationQuery request, CancellationToken cancellationToken)
    {
        var notification = await context.Messages.ProjectTo<GetNotificationDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.Id == request.NotificationId, cancellationToken: cancellationToken);

        Guard.Against.NotFound(nameof(request.NotificationId), notification);
        if (notification.ParamNames != null && notification.ParamNames.Length > 0)
        {
                notification.ParamNames = notification.ParamNames
                    .Select(p => $"{{{{{p}}}}}")
                    .ToArray();
        }

        return notification;
    }
}

public class GetNotificationDto
{
    public int Id { get; init; }
    public string? Alias { get; init; }
    public string? Language { get; init; }
    public string? EmailContent { get; init; }
    public string? SmsContent { get; init; }
    public bool IsActive { get; init; }
    public bool IsSms { get; init; }
    public bool IsEmail { get; init; }
    public string[]? ParamNames { get; set; }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Message, GetNotificationDto>()
                .ForMember(dest => dest.ParamNames,
            opt => opt.MapFrom(src =>
    string.IsNullOrWhiteSpace(src.ParamNames)
        ? Array.Empty<string>()
        : src.ParamNames.Split('|', StringSplitOptions.RemoveEmptyEntries)));

            ;
        }
    }
}
