using NotificationManager.Application.Common.Interfaces;
using NotificationManager.Application.Common.Mappings;
using NotificationManager.Application.Common.Models;
using NotificationManager.Application.Common.Security;
using NotificationManager.Domain.Constants;
using NotificationManager.Domain.Entities;

namespace NotificationManager.Application.Notifications.Queries.GetAllNotifications;

[Authorize(Policy = PermissionName.Notifications_GetAll)]

public record GetAllNotificationsQuery : IRequest<PaginatedList<NotificationDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Alias { get; init; }
    public string? Language { get; init; }
}


public class GetAllNotificationsQueryValidator : AbstractValidator<GetAllNotificationsQuery>
{
    public GetAllNotificationsQueryValidator()
    {
    }
}
public class GetAllNotificationsQueryHandler : IRequestHandler<GetAllNotificationsQuery, PaginatedList<NotificationDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllNotificationsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<NotificationDto>> Handle(GetAllNotificationsQuery request, CancellationToken cancellationToken)
    {
        var queryable = _context.Messages.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Alias))
        {
            queryable = queryable.Where(m => m.Alias != null && m.Alias.Contains(request.Alias));
        }

        if (!string.IsNullOrWhiteSpace(request.Language))
        {
            queryable = queryable.Where(m => m.Language == request.Language);
        }

        return await queryable
            .OrderByDescending(m => m.Id)
            .ProjectTo<NotificationDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                cancellationToken: cancellationToken
            );
    }
}

public class NotificationDto
{
    public int Id { get; init; }
    public string? Alias { get; init; }
    public string? Language { get; init; }
    public string? EmailContent { get; init; }
    public string? SmsContent { get; init; }
    public bool IsActive { get; init; }
    public bool IsSms { get; init; }
    public bool IsEmail { get; init; }
    
    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Message, NotificationDto>();
        }
    }
    
}
