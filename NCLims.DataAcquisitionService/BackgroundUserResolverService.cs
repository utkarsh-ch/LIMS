using NCLims.Data;

namespace NCLims.DataAcquisitionService
{
    public class BackgroundUserResolverService : IUserResolverService
    {
        public string GetUserName()
        {
            return "DataAcquisitionService";
        }
    }
}
