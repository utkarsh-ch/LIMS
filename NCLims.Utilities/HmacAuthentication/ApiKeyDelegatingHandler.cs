using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NCLims.Utilities.HmacAuthentication;

public class ApiKeyDelegatingHandler : DelegatingHandler
{
    private readonly string appId;
    private readonly string apiKey;

    public ApiKeyDelegatingHandler(string appId, string apiKey)
    {
        this.appId = !string.IsNullOrWhiteSpace(appId) ? appId : throw new ArgumentNullException(nameof(appId));
        this.apiKey = !string.IsNullOrWhiteSpace(apiKey) ? apiKey : throw new ArgumentNullException(nameof(apiKey));

        try
        {
            Convert.FromBase64String(this.apiKey);
        }
        catch (FormatException)
        {
            throw new ArgumentException($"{nameof(apiKey)} must be a valid base64 string.");
        }
    }

    public ApiKeyDelegatingHandler(string appId, string apiKey, HttpMessageHandler innerHandler)
        : base(innerHandler)
    {
        this.appId = appId ?? throw new ArgumentNullException(nameof(appId));
        this.apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var requestUri = request.RequestUri.AbsoluteUri;

        var requestHttpMethod = request.Method.Method;

        string hmacAuthenticationHeaderValue = await AddHmacHeader(requestUri, requestHttpMethod);

        request.Headers.Add("Authorization", hmacAuthenticationHeaderValue);

        var response = await base.SendAsync(request, cancellationToken);

        return response;
    }

    public async Task<string> AddHmacHeader(string requestUri, string requestHttpMethod)
    {
        requestUri = WebUtility.UrlEncode(requestUri.ToLower());
        var requestContentBase64String = string.Empty;

        // Calculate UNIX time
        var epochStart = new DateTime(1970, 01, 01, 0, 0, 0, 0, DateTimeKind.Utc);
        var timeSpan = DateTime.UtcNow - epochStart;
        var requestTimeStamp = Convert.ToUInt64(timeSpan.TotalSeconds).ToString();

        // create random nonce for each request
        var nonce = Guid.NewGuid().ToString("N");

        //TODO: Need to add boolean to identify whether its file upload request or not. If file upload request then need to ignore body content encryption
        // Checking if the request contains body, usually will be null with HTTP GET and DELETE
        //if (request.Content != null)
        //{
        //    var content = await request.Content.ReadAsByteArrayAsync();
        //    var md5 = MD5.Create();

        //    // Hashing the request body, any change in request body will result in different hash, we'll incure message integrity
        //    var requestContentHash = md5.ComputeHash(content);
        //    requestContentBase64String = Convert.ToBase64String(requestContentHash);
        //}

        // Creating the raw signature string
        var signatureRawData = $"{this.appId}{requestHttpMethod}{requestUri}{requestTimeStamp}{nonce}{requestContentBase64String}";

        var apiKeyBytes = Convert.FromBase64String(this.apiKey);
        var signature = Encoding.UTF8.GetBytes(signatureRawData);

        string hmacAuthenticationHeaderValue;
        using (var hmac = new HMACSHA256(apiKeyBytes))
        {
            var signatureBytes = hmac.ComputeHash(signature);
            var requestSignatureBase64String = Convert.ToBase64String(signatureBytes);

            // Setting the values in the Authorization header using custom scheme (Hmac)
            hmacAuthenticationHeaderValue = new AuthenticationHeaderValue(
                "Hmac",
                $"{this.appId}:{requestSignatureBase64String}:{nonce}:{requestTimeStamp}").ToString();
        }


        return await Task.FromResult(hmacAuthenticationHeaderValue);
    }
}