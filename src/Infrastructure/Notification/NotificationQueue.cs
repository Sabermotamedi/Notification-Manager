using System.Collections.Concurrent;
using NotificationManager.Application.Common.Interfaces;
using NotificationManager.Domain.NotificationTokens;

namespace NotificationManager.Infrastructure.Notification;

public class NotificationQueue : INotificationQueue
{
    private readonly ConcurrentQueue<NotificationJob> _jobs = new();

    public void Enqueue(NotificationJob job) => _jobs.Enqueue(job);

    public bool TryDequeue(out NotificationJob job) => _jobs.TryDequeue(out job!);
}

