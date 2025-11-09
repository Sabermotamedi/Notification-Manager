using System.Security.Claims;

using NotificationManager.Application.Common.Interfaces;

namespace NotificationManager.Web.Services;

public class CurrentUser : IUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? Id => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
    public List<string>? Roles => _httpContextAccessor.HttpContext?.User?.FindAll(ClaimTypes.Role).Select(x => x.Value).ToList();
    public string Language
    {
        get
        {
            var lang = _httpContextAccessor.HttpContext?
                .Request?
                .Headers["language"]
                .ToString();

            return string.IsNullOrWhiteSpace(lang) ? "ar" : lang.ToLower();
        }
    }
}
