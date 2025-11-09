using System;
using NotificationManager.Domain.Common;

namespace NotificationManager.Domain.Events;

public class NotificationEvent : BaseEvent
{
    public NotificationEvent(string language, string eventName, string number, string? email, MessageVariables messageVariables)
    {
        Language = language;
        EventName = eventName;
        Number = number;
        Email = email;
        MessageVariables = messageVariables;
    }

    public string Language { get; set; }
    public string EventName { get; }
    public string Number { get; set; }
    public string? Email { get; set; }
    public bool IsMessageTypeSms { get; set; }
    public bool IsMessageTypeEmail { get; set; }
    public MessageVariables MessageVariables { get; set; }
}

public class MessageVariables
{
    public string? ReportName { get; set; }
    public DateTime? Date { get; set; }
    public string? OtpCode { get; set; }
}

