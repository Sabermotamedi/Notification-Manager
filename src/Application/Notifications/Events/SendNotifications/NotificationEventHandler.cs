using System.Text.RegularExpressions;
using MOCIIP_Backend.Application.Common.Interfaces;
using MOCIIP_Backend.Domain.Events;
using MOCIIP_Backend.Domain.NotificationTokens;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;

namespace Microsoft.Extensions.DependencyInjection.Notifications.Queries.SendNotifications;

public class NotificationEventHandler : INotificationHandler<NotificationEvent>
{
    private readonly ILogger<NotificationEventHandler> _logger;

    private readonly IApplicationDbContext _context;

    // private readonly ISmsService _smsService;
    // private readonly IEmailSender _emailService;
    private readonly INotificationQueue _queue;
    private readonly IUser _user;

    public NotificationEventHandler(IApplicationDbContext context,
        ILogger<NotificationEventHandler> logger, INotificationQueue queue, IUser user)
    {
        _logger = logger;
        _context = context;
        // _smsService = smsService;
        // _emailService = emailService;
        _logger = logger;
        _queue = queue;
        _user = user;
    }

    public async Task Handle(NotificationEvent notification, CancellationToken cancellationToken)
    {
        var selectedLang =  _user.Language;
        //var messageContext = _context.Messages.AsNoTracking().FirstOrDefault(x =>
        //    x.EventName == notification.EventName && x.Language == notification.Language && x.IsActive);
        var messageContext = _context.Messages.AsNoTracking().FirstOrDefault(x =>
    x.EventName == notification.EventName && x.Language == selectedLang && x.IsActive);

        if (messageContext == null)
        {
            
            FireAndForgetSms(notification.Number,"TEST OREDOO", notification.Language);
            return;
        }



        var tokens = notification.MessageVariables
            .GetType()
            .GetProperties()
            .ToDictionary(
                prop => prop.Name,
                prop => FormatValue(prop.GetValue(notification.MessageVariables))
            );


        string emailContent = messageContext.EmailContent != null
            ? TemplateEngine.ReplaceTokens(messageContext.EmailContent, tokens)
            : string.Empty;

        string smsContent = messageContext.SmsContent != null
            ? TemplateEngine.ReplaceTokens(messageContext.SmsContent, tokens)
            : string.Empty;

        if (messageContext.IsSms && !string.IsNullOrWhiteSpace(smsContent))
        {
            FireAndForgetSms(notification.Number, smsContent, notification.Language);
        }

        if (messageContext.IsEmail && !string.IsNullOrWhiteSpace(emailContent) &&
            !string.IsNullOrWhiteSpace(notification.Email))
        {
            FireAndForgetEmail(notification.Email, messageContext.Alias ?? "Notification", emailContent);
        }

        await Task.CompletedTask;
    }

    private static string? FormatValue(object? value)
    {
        return value switch
        {
            DateTime dt => dt.ToString("yyyy-MM-dd"),
            TimeSpan ts => ts.ToString(@"hh\:mm"),
            _ => value?.ToString()
        };
    }

    public void FireAndForgetEmail(string to, string subject, string content)
    {
        _queue.Enqueue(new NotificationJob
        (
            NotificationType.Email,
            to,
            subject,
            content,
            "ar"
        ));
    }

    public void FireAndForgetSms(string number, string content, string language)
    {
        _queue.Enqueue(new NotificationJob
        (
            type: NotificationType.Sms,
            number,
            "",
            content,
            language
        ));
    }
}

public static class TemplateEngine
{
    private static readonly Regex TokenRegex = new Regex(@"\{\{(\w+)\}\}", RegexOptions.Compiled);

    /// <summary>
    /// Replaces tokens in the format {{TokenName}} with actual values from the dictionary.
    /// </summary>
    public static string ReplaceTokens(string template, Dictionary<string, string?> variables, string? fallback = "")
    {
        if (string.IsNullOrEmpty(template)) return template;

        return TokenRegex.Replace(template, match =>
        {
            var tokenName = match.Groups[1].Value;

            if (variables.TryGetValue(tokenName, out var value) && !string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            return fallback ?? match.Value; // Keep original {{Token}} or fallback
        });
    }
}
