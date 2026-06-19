using NCLims.Data;

namespace NCLims.WebApi.Controllers;

public class ApiUserResolverService : IUserResolverService
{
    public string GetUserName()
    {
        return "WebApi";
    }
}