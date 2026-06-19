using NCLims.Data;

namespace NCLims.AzureFileMigrationWebJob
{
    public class BackgroundUserResolverService : IUserResolverService
    {
        public string GetUserName()
        {
            return "DataAcquisitionService";
        }
    }
}
