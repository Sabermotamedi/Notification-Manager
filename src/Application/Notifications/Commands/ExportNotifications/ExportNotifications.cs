using NotificationManager.Application.Common.Interfaces;
using NotificationManager.Application.Notifications.Queries.GetAllNotifications;

namespace NotificationManager.Application.Notifications.Commands.ExportNotifications;

public record ExportNotificationsCommand : IRequest<List<NotificationDto>>;

public class ExportNotificationsCommandHandler : IRequestHandler<ExportNotificationsCommand, List<NotificationDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ExportNotificationsCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<NotificationDto>> Handle(ExportNotificationsCommand request, CancellationToken cancellationToken)
    {
        var notifications = await _context.Messages
            .ProjectTo<NotificationDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        return notifications;
    }
}
