using Microsoft.AspNetCore.Http;

namespace NCLims.Data;

public interface IUserResolverService
{
    string GetUserName();
}

public class UserResolverService : IUserResolverService
{
    private readonly IHttpContextAccessor _context;
    public UserResolverService(IHttpContextAccessor context)
    {
        _context = context;
    }

    public string GetUserName()
    {
        return _context?.HttpContext?.User?.Identity?.Name;
    }
}