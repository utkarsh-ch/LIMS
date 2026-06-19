using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using Ardalis.GuardClauses;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;
using NCLims.Business;
using NCLims.Business.FileStorage;
using NCLims.Models;
using NCLims.Data;
using NCLims.Models.Enums;
using NCLims.Utilities;
using Serilog;
using System.Net.Http.Headers;

namespace NCLims.ConfidentCannabisApi;

public interface ICcApiServiceV2
{
    Task<CcOrder> PostOrder(string order, int labId);
}

public class CcApiServiceV2 : ICcApiServiceV2
{
    private string _apiKey;
    [NotNull] private readonly INCLimsContextFactory _ctxFactory;
    [NotNull] private readonly List<string> _errors = new List<string>();
    [NotNull] private readonly HttpClient _httpClient;
    [NotNull] private readonly JsonSerializerOptions _jsonSerializerOptions;

    private string _secretKey;

    //[NotNull] private readonly string _uriBaseAddress = @"https://sandbox-api.confidentcannabis.com";
    [NotNull] private readonly string _uriBaseAddress = @"https://api.confidentcannabis.com";
    [NotNull] private readonly string _uriPrefix;
    [NotNull] private readonly string _uriVersion = "v0";
    private readonly ICcSampleCsvParser ccSampleCsvParser;
    private readonly IFileStorageService _fileStorageService;
    private readonly AzureFileStorageFolder _azureFileStorageFolder;


    public CcApiServiceV2(HttpClient httpClient,
        INCLimsContextFactory ctxFactory,
        IFileStorageService fileStorageService,
        AzureFileStorageFolder azureFileStorageFolder)
    {
        Guard.Against.Null(httpClient, nameof(httpClient));
        Guard.Against.Null(ctxFactory, nameof(ctxFactory));

        _httpClient = httpClient;
        _ctxFactory = ctxFactory;
        _fileStorageService = fileStorageService;
        _azureFileStorageFolder = azureFileStorageFolder;

        _jsonSerializerOptions = new JsonSerializerOptions
        {
            AllowTrailingCommas = true,
            PropertyNameCaseInsensitive = true,
        };

        _uriPrefix = $@"{_uriBaseAddress}/{_uriVersion}";
    }

    protected async Task SetupApiKeyAndSecretKey(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var lab = ctx.Labs.Where(l => l.Id == labId).FirstOrDefault();

        if (lab is null) throw new NullReferenceException($"{nameof(Lab)} is not defined");

        var apiKey = lab.CcApiKey; //?.ToString() ?? string.Empty;
        Guard.Against.Default(apiKey, nameof(apiKey));
        Guard.Against.Default((Guid)apiKey, nameof(apiKey));

        _apiKey = lab.CcApiKey.ToString();

        var secretKey = lab.CcSecretKey;
        Guard.Against.NullOrWhiteSpace(secretKey, nameof(secretKey));

        _secretKey = SimpleSymmetricEncryption.Decrypt(lab.CcSecretKey).Result;
    }

    public async Task<CcOrder> PostOrder(string order, int labId)
    {
        var uriSuffix = @"labs/order";

        await SetupApiKeyAndSecretKey(labId);

        var ccRequest = CcRequest.CreateFormData(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey, formData:
            order, formDataName: "order");

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Order;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected async Task<CcResponse> ProcessResponse(HttpResponseMessage response)
    {
        Guard.Against.Null(response, nameof(response));

        var content = await response.Content.ReadAsStringAsync();

        CcResponse ccResponse = new CcResponse();
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            ccResponse.Error_Code = response.StatusCode.ToString();
            ccResponse.Error_Message = content;
            ccResponse.Success = false;
        }
        else
        {
            try
            {
                ccResponse = JsonSerializer.Deserialize<CcResponse>(content, _jsonSerializerOptions);
            }
            catch
            {
                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    var ex = new CcException()
                    {
                        Error_Code = ccResponse.Error_Code,
                        Error_Message = content ?? ccResponse.Error_Code
                    };

                    throw ex;
                }
            }
        }

        if (ccResponse?.Success != null && (bool)ccResponse?.Success)
        {
            return ccResponse;
        }
        else
        {
            if (ccResponse is null)
            {
                throw new NullReferenceException($"CcResponse returned null");
                ;
            }

            var ex = new CcException()
            {
                Error_Code = ccResponse.Error_Code,
                Error_Message = ccResponse.Error_Message ?? ccResponse.Error_Code
            };

            throw ex;
        }
    }

    private async Task<HttpResponseMessage> SendRequest(CcRequest ccRequest)
    {
        ccRequest.ApiKey = _apiKey;
        ccRequest.SecretKey = _secretKey;

        try
        {
            var request = SignRequest(ccRequest);

            var cancellationToken = new CancellationToken();
            var response = await _httpClient.SendAsync(request, cancellationToken);

            // log to console of debugging
            Console.WriteLine("Response");
            Console.WriteLine($"\tresponseStatusCode: {response.StatusCode}");
            Console.WriteLine($"\tresponsePhrase: {response.ReasonPhrase}");
            Console.WriteLine($"\tresponseContent: {await response.Content.ReadAsStringAsync()}");

            return response;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected HttpRequestMessage SignRequest(CcRequest ccRequest)
    {
        var request = new HttpRequestMessage(
            ccRequest.RequestMethod,
            @$"{_uriPrefix}/{ccRequest.UriSuffix}{ccRequest.QueryString}");

        // Calculate UNIX time
        var epochStart = new DateTime(1970, 01, 01, 0, 0, 0, 0, DateTimeKind.Utc);
        var timeSpan = DateTime.UtcNow - epochStart;
        var requestTimeStamp = timeSpan.TotalSeconds.ToString(CultureInfo.InvariantCulture);

        // headers
        var headersList = "x-confidentcannabis-timestamp"; // step 4 of 11
        var headerString = $"x-confidentcannabis-timestamp={requestTimeStamp}"; // step 2 of 11; step 3 of 11

        // request Method and Path
        var requestHttpMethod = ccRequest.RequestMethod;

        var baseString = $@"{requestHttpMethod}/{ccRequest.UriVersion}/{ccRequest.UriSuffix}"; // step 1 of 11

        var encodedBaseString = Uri.EscapeDataString(baseString);

        // parameters
        var paramString = ccRequest.FormParametersList; //BuildParameterList(ccRequest); // step 5 of 11

        if (!string.IsNullOrEmpty(paramString))
        {
            paramString = $"&{paramString}";
        }

        paramString += $"&api_key={this._apiKey}"; // step 6 of 11

        // Creating the raw signature string
        var signingString = $"{encodedBaseString}&{headerString}{paramString}";

        var signatureHash = EncryptHashAsString(signingString, _secretKey);
        var finalSignature = $"CC0-HMAC-SHA256:{headersList}:{signatureHash}";

        request.Headers.Add("X-ConfidentCannabis-APIKey", _apiKey);
        request.Headers.Add("X-ConfidentCannabis-Signature", finalSignature);
        request.Headers.Add("X-ConfidentCannabis-Timestamp", requestTimeStamp);
        request.Headers.Add("X-Requested-With", "XMLHttpRequest");

        if (!string.IsNullOrEmpty(ccRequest.FormData) && !string.IsNullOrEmpty(ccRequest.FormDataName))
        {
            var content = new MultipartFormDataContent
            {
                {
                    new StringContent(
                    ccRequest.FormData,
                    Encoding.UTF8,
                    "application/json"),
                    ccRequest.FormDataName
                }
            };
            request.Content = content;
        }
        else
        {
            request.Content = ccRequest.Content;
        }

        // log to console of debugging
        var absoluteUri = request.RequestUri.AbsoluteUri;
        Console.WriteLine($@"Request URL: {absoluteUri}");
        Console.WriteLine($@"baseString: {baseString}");
        Console.WriteLine($@"encodedBaseString: {encodedBaseString}");
        Console.WriteLine($"headerString: {headerString}");
        Console.WriteLine($"paramString: {paramString}");
        Console.WriteLine($@"signingString: {signingString}");
        Console.WriteLine($@"finalSignature: {finalSignature}");
        Console.WriteLine("Headers");

        foreach (var item in request.Headers)
        {
            Console.WriteLine($"\t{item.Key}: {item.Value.FirstOrDefault()}");
        }

        return request;
    }
    private static string EncryptHashAsString(string message, string secret)
    {
        //https://www.jokecamp.com/blog/examples-of-creating-base64-hashes-using-hmac-sha256-in-different-languages/#csharp
        secret ??= "";
        var encoding = new System.Text.ASCIIEncoding();
        var keyByte = encoding.GetBytes(secret);
        var messageBytes = encoding.GetBytes(message);

        using var hmacsha256 = new HMACSHA256(keyByte);
        var hashmessage = hmacsha256.ComputeHash(messageBytes);

        var selfParse = BytesToString(hashmessage);

        return selfParse;
    }
    private static string BytesToString(byte[] b)
    {
        var sb = new StringBuilder();

        for (var i = 0; i < b.Length; i++)
        {
            sb.Append(b[i].ToString("x2"));
        }

        return sb.ToString();
    }
}