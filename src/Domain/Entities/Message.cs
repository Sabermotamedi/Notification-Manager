using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCIIP_Backend.Domain.Entities;
public class Message : BaseAuditableEntity
{
    public Message()
    {
    }

    public Message(string? handlerName, string? alias, string? language, string eventName, string? paramNames,
        string? emailContent = null)
    {
        HandlerName = handlerName;
        Alias = alias;
        Language = language;
        EventName = eventName;
        ParamNames = paramNames;
        EmailContent = emailContent;
        IsActive = false;
        IsSms = true;
        IsEmail = true;
    }

    public string? HandlerName { get; set; }
    public string? Alias { get; set; }
    public string? Language { get; set; }
    public string? EmailContent { get; set; }
    public string? SmsContent { get; set; }
    public bool IsActive { get; set; }
    public bool IsSms { get; set; }
    public bool IsEmail { get; set; }
    public string? EventName { get; set; }

    public string? EventVariables { get; set; }
    public string? ParamNames { get; set; }

    public void Update(string? alias, bool isActive, bool isSms, bool isEmail, string? emailContent, string? smsContent)
    {
        this.Alias = alias;
        this.SmsContent = smsContent;
        this.EmailContent = emailContent;
        this.IsActive = isActive;
        this.IsSms = isSms;
        this.IsEmail = isEmail;
    }
}
