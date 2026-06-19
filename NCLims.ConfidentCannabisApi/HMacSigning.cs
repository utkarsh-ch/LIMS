namespace NCLims.ConfidentCannabisApi;

public class HMacSigning
{
    //protected async Task<HttpRequestMessage> SignRequest(CcRequest _ccRequest)
    //{
    //    // Calculate UNIX time
    //    var epochStart = new DateTime(1970, 01, 01, 0, 0, 0, 0, DateTimeKind.Utc);
    //    var timeSpan = DateTime.UtcNow - epochStart;
    //    var requestTimeStamp = timeSpan.TotalSeconds.ToString();

    //    // headers
    //    var headersList = "x-confidentcannabis-timestamp"; // step 4 of 11
    //    var headerString = $"x-confidentcannabis-timestamp={requestTimeStamp}"; // step 2 of 11; step 3 of 11

    //    // request Method and Path
    //    var requestHttpMethod = _ccRequest.RequestMethod;

    //    var baseString = $@"{requestHttpMethod}{request.RequestUri.AbsolutePath}";  // step 1 of 11
    //    var encodedBaseString = Uri.EscapeDataString(baseString);

    //    // parameters
    //    var paramString = BuildParameterList(_ccRequest); // step 5 of 11

    //    if (!string.IsNullOrEmpty(paramString))
    //    {
    //        paramString = $"&{paramString}";
    //    }
    //    paramString += $"&api_key={this._apiKey}"; // step 6 of 11

    //    // Creating the raw signature string
    //    var signingString = $"{encodedBaseString}&{headerString}{paramString}";

    //    var signatureHash = EncryptHashAsString(signingString, _secretKey);
    //    var finalSignature = $"CC0-HMAC-SHA256:{headersList}:{signatureHash}";

    //    request.Headers.Add("X-ConfidentCannabis-APIKey", _apiKey);
    //    request.Headers.Add("X-ConfidentCannabis-Signature", finalSignature);
    //    request.Headers.Add("X-ConfidentCannabis-Timestamp", requestTimeStamp);
    //    request.Headers.Add("X-Requested-With", "XMLHttpRequest");

    //    // log to console of debugging
    //    var absoluteUri = request.RequestUri.AbsoluteUri;
    //    Console.WriteLine($@"Request URL: {absoluteUri}");
    //    Console.WriteLine($@"baseString: {baseString}");
    //    Console.WriteLine($@"encodedBaseString: {encodedBaseString}");
    //    Console.WriteLine($"headerString: {headerString}");
    //    Console.WriteLine($"paramString: {paramString}");
    //    Console.WriteLine($@"signingString: {signingString}");
    //    Console.WriteLine($@"finalSignature: {finalSignature}");
    //    Console.WriteLine("Headers");

    //    foreach (var item in request.Headers)
    //    {
    //        Console.WriteLine($"\t{item.Key}: {item.Value.FirstOrDefault()}");
    //    }

    //    try
    //    {
    //        var response = await base.SendAsync(request, cancellationToken);

    //        // log to console of debugging
    //        Console.WriteLine("Response");
    //        Console.WriteLine($"\tresponseStatusCode: {response.StatusCode}");
    //        Console.WriteLine($"\tresponsePhrase: {response.ReasonPhrase}");
    //        Console.WriteLine($"\tresponseContent: {await response.Content.ReadAsStringAsync()}");

    //        return response;
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //}
    //private string BytesToString(byte[] b)
    //{
    //    var sb = new StringBuilder();

    //    for (var i = 0; i < b.Length; i++)
    //    {
    //        sb.Append(b[i].ToString("x2"));
    //    }

    //    return sb.ToString();
    //}

    //private string EncryptHashAsString(string message, string secret)
    //{
    //    //https://www.jokecamp.com/blog/examples-of-creating-base64-hashes-using-hmac-sha256-in-different-languages/#csharp
    //    secret ??= "";
    //    var encoding = new System.Text.ASCIIEncoding();
    //    var keyByte = encoding.GetBytes(secret);
    //    var messageBytes = encoding.GetBytes(message);

    //    using var hmacsha256 = new HMACSHA256(keyByte);
    //    var hashmessage = hmacsha256.ComputeHash(messageBytes);

    //    var selfParse = BytesToString(hashmessage);

    //    return selfParse;
    //}

    //private string BuildParameterList(CcRequest ccRequest)
    //{
    //    if (ccRequest is null) return string.Empty;

    //    return ccRequest.FormParametersList;
    //}
}