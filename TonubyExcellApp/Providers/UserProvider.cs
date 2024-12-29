using Microsoft.AspNetCore.Http;

namespace TonubyExcellApp.Providers;

public class UserProvider(IHttpContextAccessor httpContextAccessor) : IUserProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public string GetId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return user?.Claims.FirstOrDefault(c => c.Type == "sid")?.Value!;
    }
}
