using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace NCLims.ConfidentCannabisApi;

public class CcHttpClient : HttpClient
{
    public CcRequest CcRequest { get; set; }

    public CcHttpClient() : base()
    {
        var b = 1;
    }

    public CcHttpClient(HttpMessageHandler handler)
    {
        var b = 1;
    }

    public override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var a = 1;
        return base.SendAsync(request, cancellationToken);
    }
}