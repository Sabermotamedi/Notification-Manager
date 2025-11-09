using NotificationManager.Application.Common.Models;
using NotificationManager.Application.Notifications.Commands.ExportNotifications;
using NotificationManager.Application.Notifications.Commands.ImportNotifications;
using NotificationManager.Application.Notifications.Commands.UpdateNotifications;
using NotificationManager.Application.Notifications.Queries.GetAllNotifications;
using NotificationManager.Application.Notifications.Queries.GetNotification;
using NotificationManager.Web.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;

namespace NotificationManager.Web.Endpoints;

public class Notifications : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost("list", GetNotifications).RequireAuthorization();
        groupBuilder.MapGet("{id:int}", GetNotificationById).RequireAuthorization();
        groupBuilder.MapPut("{id:int}", UpdateNotification).RequireAuthorization();
        groupBuilder.MapPost("export", ExportNotifications).RequireAuthorization();
        groupBuilder.MapPost("import", ImportNotifications).RequireAuthorization();
    }

    public async Task<Ok<PaginatedList<NotificationDto>>> GetNotifications(ISender sender, NotificationListRequest request, CancellationToken cancellationToken)
    {
        var query = new GetAllNotificationsQuery
        {
            PageNumber = request.Page <= 0 ? 1 : request.Page,
            PageSize = request.PageSize <= 0 ? 10 : request.PageSize,
            Alias = request.Alias,
            Language = request.Language
        };

        var result = await sender.Send(query, cancellationToken);

        return TypedResults.Ok(result);
    }

    public async Task<Ok<GetNotificationDto>> GetNotificationById(ISender sender, int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetNotificationQuery { NotificationId = id }, cancellationToken);

        return TypedResults.Ok(result);
    }

    public async Task<Results<NoContent, BadRequest>> UpdateNotification(ISender sender, int id, UpdateNotificationsCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return TypedResults.BadRequest();
        }

        await sender.Send(command, cancellationToken);

        return TypedResults.NoContent();
    }

    public async Task<Ok<List<NotificationDto>>> ExportNotifications(ISender sender, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ExportNotificationsCommand(), cancellationToken);

        return TypedResults.Ok(result);
    }

    public async Task<Ok<int>> ImportNotifications(ISender sender, List<NotificationDto> notifications, CancellationToken cancellationToken)
    {
        var command = new ImportNotificationsCommand
        {
            Notifications = notifications
        };

        var count = await sender.Send(command, cancellationToken);

        return TypedResults.Ok(count);
    }

    public class NotificationListRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Alias { get; set; }
        public string? Language { get; set; }
    }
}


