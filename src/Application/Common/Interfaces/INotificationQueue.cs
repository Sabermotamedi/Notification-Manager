using NotificationManager.Domain.NotificationTokens;

namespace NotificationManager.Application.Common.Interfaces;

public interface INotificationQueue
{
    void Enqueue(NotificationJob job);
    bool TryDequeue(out NotificationJob job);
}

