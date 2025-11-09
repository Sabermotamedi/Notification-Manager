namespace NotificationManager.Domain.NotificationTokens;

public enum NotificationType
{
    Email,
    Sms
}

public class NotificationJob
{
    public NotificationJob(NotificationType type, string to, string subjectOrAlias, string content, string language)
    {
        Type = type;
        To = to;
        SubjectOrAlias = subjectOrAlias;
        Content = content;
        Language = language;
    }

    public NotificationType Type { get; set; }
    public string To { get; set; }
    public string SubjectOrAlias { get; set; }
    public string Content { get; set; }
    public string Language { get; set; }
}

