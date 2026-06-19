using NCLims.Data;

namespace SmokeTests;

public class DummyUserResolverService : IUserResolverService
{
    public string GetUserName()
    {
        return "dummy";
    }
}