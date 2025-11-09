using NotificationManager.Application.Common.Interfaces;
using NotificationManager.Domain.NotificationTokens;

namespace NotificationManager.Application.Notifications.Events.SendNotifications;

public class NotificationSender
{
    private readonly INotificationQueue _queue;

    public NotificationSender(INotificationQueue queue)
    {
        _queue = queue;
    }

  
}
