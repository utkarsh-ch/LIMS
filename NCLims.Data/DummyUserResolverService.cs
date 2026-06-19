namespace NCLims.Data
{
    public class DummyUserResolverService : IUserResolverService
    {
        public string GetUserName()
        {
            return "dummy";
        }
    }
}
