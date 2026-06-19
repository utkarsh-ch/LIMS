using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

// Documentation on Action Result responses
// https://docs.microsoft.com/en-us/aspnet/core/web-api/advanced/formatting?view=aspnetcore-6.0

namespace NCLims.Utilities;

public class RestApiClient
{
    private IHttpClientFactory _httpClientFactory;
    public RestApiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    public async Task<GenericApiResponse<T>> Get<T>(string uri)
    {
        try
        {
            using var client = _httpClientFactory.CreateClient("hmac-handler");
            client.Timeout = TimeSpan.FromSeconds(100);
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.TryAddWithoutValidation("cache-control", "no-store");
            using var response = await client.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();
            var genericResponse = CreateGenericApiResponse<T>(response, responseBody);
            return genericResponse;
        }
        catch (HttpRequestException ex)
        {
            return CreateNoInternetGenericApiResponse<T>(ex);
        }
        catch (Exception ex)
        {
            return CreateExceptionGenericApiResponse<T>(ex);
        }
    }


    public async Task<GenericApiResponse<T>> Post<TIn, T>(string uri, TIn content)
    {
        try
        {
            using var client = _httpClientFactory.CreateClient("hmac-handler");
            var serialized = new StringContent(JsonConvert.SerializeObject(content), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(uri, serialized);
            var responseBody = await response.Content.ReadAsStringAsync();
            return CreateGenericApiResponse<T>(response, responseBody);
        }
        catch (HttpRequestException ex)
        {
            return CreateNoInternetGenericApiResponse<T>(ex);
        }
        catch (Exception ex)
        {
            return CreateExceptionGenericApiResponse<T>(ex);
        }

    }

    public async Task<GenericApiResponse<T>> PostFormData<T>(string uri, byte[] content, string fileName, ListDictionary list)
    {
        try
        {
            using var client = _httpClientFactory.CreateClient("hmac-handler");
            using var formContent = new MultipartFormDataContent();
            //    here you can specify boundary if you need---^
            var imageContent = new ByteArrayContent(content);
            formContent.Add(imageContent, "File", fileName);
            formContent.Add(new StringContent(fileName), "FileName");

            foreach (DictionaryEntry item in list)
            {
                formContent.Add(new StringContent(item.Value.ToString()), item.Key.ToString());
            }
            using var response = await client.PostAsync(uri, formContent);
            var responseBody = await response.Content.ReadAsStringAsync();
            var genericResponse = CreateGenericApiResponse<T>(response, responseBody);
            return genericResponse;
        }
        catch (HttpRequestException ex)
        {
            return CreateNoInternetGenericApiResponse<T>(ex);
        }
        catch (Exception ex)
        {
            return CreateExceptionGenericApiResponse<T>(ex);
        }
    }

    private static GenericApiResponse<T> CreateExceptionGenericApiResponse<T>(Exception ex)
    {
        var genericResponse = new GenericApiResponse<T>
        {
            Message = ex.InnerException == null ? ex.Message : ex.InnerException.Message,
            Error = ex,
            ResultCode = 502,
            StatusCode = 502
        };
        return genericResponse;
    }

    private static GenericApiResponse<T> CreateNoInternetGenericApiResponse<T>(HttpRequestException ex)
    {
        var genericResponse = new GenericApiResponse<T>
        {
            Message = ex.InnerException == null ? ex.Message : ex.InnerException.Message,
            StatusCode = 101,
            ResultCode = 502,
            Error = ex
        };
        return genericResponse;
    }

    private static GenericApiResponse<T> CreateGenericApiResponse<T>(HttpResponseMessage response, string responseBody)
    {
        var genericResponse = new GenericApiResponse<T>();

        if (response.IsSuccessStatusCode)
        {
            genericResponse.Success = true;
            genericResponse.Message = "Success";
            genericResponse.StatusCode = 200;
            genericResponse.ResultCode = 0;
            genericResponse.Result = JsonConvert.DeserializeObject<T>(responseBody);
        }
        else
        {
            var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(responseBody);
            genericResponse.Message = errorResponse?.Message;
            genericResponse.StatusCode = (int) response.StatusCode;
            genericResponse.ResultCode = errorResponse?.ErrorCode ?? 0;
            genericResponse.Error = errorResponse?.Exception;
        }
        return genericResponse;
    }
}