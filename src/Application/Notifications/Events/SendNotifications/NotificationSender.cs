using MOCIIP_Backend.Application.Common.Interfaces;
using MOCIIP_Backend.Domain.NotificationTokens;

namespace Microsoft.Extensions.DependencyInjection.Notifications.Queries.SendNotifications;

public class NotificationSender
{
    private readonly INotificationQueue _queue;

    public NotificationSender(INotificationQueue queue)
    {
        _queue = queue;
    }

  
}
