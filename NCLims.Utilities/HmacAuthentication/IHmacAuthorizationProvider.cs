using System.Threading.Tasks;

namespace NCLims.Utilities.HmacAuthentication
{
    public interface IHmacAuthorizationProvider
    {
        Task<AuthorizationProviderResult> TryGetApiKeyAsync(string appId);
    }
}
