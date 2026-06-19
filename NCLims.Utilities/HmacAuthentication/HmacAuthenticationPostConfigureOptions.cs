using Microsoft.Extensions.Options;

namespace NCLims.Utilities.HmacAuthentication;

public class HmacAuthenticationPostConfigureOptions : IPostConfigureOptions<HmacAuthenticationSchemeOptions>
{
    private readonly IHmacAuthorizationProvider hmacAuthorizationProvider;

    public HmacAuthenticationPostConfigureOptions(IHmacAuthorizationProvider hmacAuthorizationProvider = null)
    {
        this.hmacAuthorizationProvider = hmacAuthorizationProvider;
    }

    public void PostConfigure(string name, HmacAuthenticationSchemeOptions options)
    {
        if (this.hmacAuthorizationProvider != null)
        {
            options.AuthorizationProvider = this.hmacAuthorizationProvider;
        }
    }
}