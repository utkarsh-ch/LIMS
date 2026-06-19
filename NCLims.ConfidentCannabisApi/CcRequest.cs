using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;

namespace NCLims.ConfidentCannabisApi;

public class CcRequest
{
    internal static CcRequest CreateInstance(HttpMethod requestMethod, string uriVersion, string uriSuffix, string apiKey, string secretKey, IDictionary<string, string> formParameters = null, string filename = null, StreamContent fileStreamContent = null, string formData = null, string formDataName = null)
    {
        return new CcRequest(requestMethod, uriVersion, uriSuffix, apiKey, secretKey, formParameters, filename, fileStreamContent, formData, formDataName);
    }

    public static CcRequest Create(
        HttpMethod requestMethod,
        string uriVersion,
        string uriSuffix,
        string apiKey,
        string secretKey,
        IDictionary<string, string> formParameters = null,
        string filename = null,
        StreamContent fileStreamContent = null) =>
        CreateInstance(requestMethod,
            uriVersion,
            uriSuffix,
            apiKey,
            secretKey,
            formParameters,
            filename,
            fileStreamContent);

    public static CcRequest CreateFormData(
        HttpMethod requestMethod,
        string uriVersion,
        string uriSuffix,
        string apiKey,
        string secretKey,
        IDictionary<string, string> formParameters = null,
        string formData = null,
        string formDataName = null) =>
        CreateInstance(requestMethod,
            uriVersion,
            uriSuffix,
            apiKey,
            secretKey,
            formParameters,
            formData: formData,
            formDataName: formDataName);
    public string ApiKey { get; set; }
    public string SecretKey { get; set; }
    public HttpContent Content
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Filename) && FileStreamContent is null && string.IsNullOrWhiteSpace(FormData))
            {
                return new StringContent(UrlEncode(FormParameters), Encoding.UTF8, "application/x-www-form-urlencoded");
            }
            else
            {
                var formData = new MultipartFormDataContent();
                if (!string.IsNullOrWhiteSpace(Filename))
                {
                    var fileInfo = new FileInfo(Filename);
                    if (fileInfo.Exists)
                    {
                        Filename = fileInfo.Name;
                        FileStreamContent = new StreamContent(File.OpenRead(Filename));
                    }
                }

                if (FileStreamContent != null)
                {
                    var suffix = UriSuffix.Split('/');
                    var ext = suffix[2] == "image" ? "jpg" : "pdf";
                    formData.Add(FileStreamContent, suffix[2], !string.IsNullOrWhiteSpace(Filename) ? Filename : $"FileName.{ext}");
                }

                if (!string.IsNullOrWhiteSpace(FormData))
                {
                    formData.Add(new StringContent(FormData), "test_results");
                }

                FormParameters?.ToList()
                    .ForEach(k => formData.Add(new StringContent(HttpUtility.UrlEncode(k.Value),
                            Encoding.UTF8,
                            "application/x-www-form-urlencoded"),
                        k.Key));

                return formData;
            }
        }
    }
    public string Filename { get; set; }
    public StreamContent FileStreamContent { get; set; }
    public string FormData { get; set; }
    public string FormDataName { get; set; }
    public IDictionary<string, string> FormParameters { get; set; }
    public string FormParametersList
    {
        get
        {
            if (FormParameters is null || FormParameters.Count == 0) return string.Empty;

            var sb = new StringBuilder();

            foreach (var param in FormParameters.OrderBy(x => x.Key))
            {
                if (param.Value is null) continue;

                if (sb.Length > 0)
                {
                    sb.Append("&");
                }

                sb.Append($"{param.Key}={HttpUtility.UrlEncode(param.Value)}");
            }

            return sb.ToString();
        }
    }
    public string QueryString
    {
        get
        {
            if (FormParameters is null || FormParameters.Count == 0) return string.Empty;

            var sb = new StringBuilder();

            foreach (var param in FormParameters)
            {
                if (param.Value is null) continue;

                if (sb.Length > 0)
                {
                    sb.Append("&");
                }
                sb.Append($"{param.Key}={param.Value}");
            }

            return sb.Length > 0 ? $"?{sb}" : string.Empty;
        }
    }
    public HttpMethod RequestMethod { get; set; }
    public string UriSuffix { get; set; }
    public string UriVersion { get; set; }

    private CcRequest(
        HttpMethod requestMethod,
        string uriVersion,
        string uriSuffix,
        string apiKey,
        string secretKey,
        IDictionary<string, string> formParameters = null,
        string filename = null,
        StreamContent fileStreamContent = null,
        string formData = null,
        string formDataName = null)
    {
        ApiKey = apiKey;
        RequestMethod = requestMethod;
        Filename = filename;
        FileStreamContent = fileStreamContent;
        FormData = formData;
        FormDataName = formDataName;
        FormParameters = formParameters;
        SecretKey = secretKey;
        UriSuffix = uriSuffix;
        UriVersion = uriVersion;
    }

    public string UrlEncode(IDictionary<string, string> paramsDictionary)
    {
        if (paramsDictionary is null || paramsDictionary.Count == 0) return string.Empty;

        var sb = new StringBuilder();

        foreach (var param in FormParameters)
        {
            if (param.Value is null) continue;

            if (sb.Length > 0)
            {
                sb.Append("&");
            }
            sb.Append($"{param.Key}={HttpUtility.UrlEncode(param.Value)}");
        }

        return sb.ToString();
    }
}