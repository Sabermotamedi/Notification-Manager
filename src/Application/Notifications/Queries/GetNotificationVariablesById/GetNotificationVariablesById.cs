using NotificationManager.Application.Common.Interfaces;
using NotificationManager.Application.Common.Mappings;
using NotificationManager.Application.Common.Models;
using NotificationManager.Application.Common.Security;
using NotificationManager.Domain.Constants;
using NotificationManager.Domain.Entities;

namespace NotificationManager.Application.Notifications.Queries.GetNotificationVariablesById;

[Authorize(Policy = PermissionName.Notifications_GetNotificationVariablesById)]

public class GetNotificationVariablesByIdQuery : DataTableBaseRequest, IRequest<DataTablesResponseOfficial<NotificationVariableDto>>
{
    public int NotificationId { get; set; }
}

public class GetAllNotificationsQueryValidator : AbstractValidator<GetNotificationVariablesByIdQuery>
{
    public GetAllNotificationsQueryValidator()
    {
    }
}
public class GetAllNotificationsQueryHandler : IRequestHandler<GetNotificationVariablesByIdQuery, DataTablesResponseOfficial<NotificationVariableDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllNotificationsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<DataTablesResponseOfficial<NotificationVariableDto>> Handle(GetNotificationVariablesByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Messages
            .ProjectTo<NotificationVariableDto>(_mapper.ConfigurationProvider)
            .DataTablesMetronicListAsync(request.Start, request.Length);
            //.DataTablesPaginatedListAsync(request.PageNumber, request.PageSize);
    }
}

public class NotificationVariableDto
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
            CreateMap<Message, NotificationVariableDto>();
        }
    }
    
}
