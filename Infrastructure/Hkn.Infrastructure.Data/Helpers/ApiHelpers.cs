using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System.Net.Http.Headers;
using System.Text;

namespace Hkn.Infrastructure.Data.Helpers;

/// <summary>
/// Abstraction pour appeler une API (facilite le mock dans les tests).
/// </summary>
public interface IApiHelper
{
    Task<HttpResponseMessage?> GetAsync(string webApiUrl);

    Task<HttpResponseMessage?> PatchAsync(string webApiUrl, JObject data, string basicauth);

    Task<HttpResponseMessage?> PostAsync(string webApiUrl, JObject data, string basicauth);

    Task<HttpResponseMessage?> PutAsync(string webApiUrl, StreamContent data, string basicauth);
}

/// <summary>
/// Helper class to call a protected API and process its result
/// </summary>
public class ApiHelper : IApiHelper
{
    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="httpClient">HttpClient used to call the protected API</param>
    public ApiHelper(HttpClient httpClient)
    {
        HttpClient = httpClient;
    }

    protected HttpClient HttpClient { get; private set; }

    /// <summary>
    /// Calls the protected Web API and processes the result
    /// </summary>
    /// <param name="webApiUrl">Url of the Web API to call (supposed to return Json)</param>
    public async Task<HttpResponseMessage?> GetAsync(string webApiUrl)
    {
        if (string.IsNullOrWhiteSpace(webApiUrl))
            throw new ArgumentNullException(nameof(webApiUrl), $"{nameof(ApiHelper)}.{nameof(GetAsync)}");

        HttpRequestHeaders defaultRequetHeaders = HttpClient.DefaultRequestHeaders;
        if (defaultRequetHeaders.Accept == null || !defaultRequetHeaders.Accept.Any(m => m.MediaType == "application/json"))
        {
            HttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        HttpResponseMessage response = await HttpClient.GetAsync(webApiUrl);
        if (response.IsSuccessStatusCode)
        {
            return response;
        }
        else
        {
            string content = await response.Content.ReadAsStringAsync();
            // Tu peux logger "content" ici si besoin via un ILogger
        }

        return null;
    }

    /// <summary>
    /// Calls the protected Web API and processes the result
    /// </summary>
    /// <param name="webApiUrl">Url of the Web API to call (supposed to return Json)</param>
    /// <param name="data">Json payload</param>
    /// <param name="basicauth">Access token used as a basic auth to call the Web API</param>
    public async Task<HttpResponseMessage?> PatchAsync(string webApiUrl, JObject data, string basicauth)
    {
        if (string.IsNullOrWhiteSpace(webApiUrl))
            throw new ArgumentNullException(nameof(webApiUrl), $"{nameof(ApiHelper)}.{nameof(PatchAsync)}");

        if (!string.IsNullOrWhiteSpace(basicauth))
        {
            HttpRequestHeaders defaultRequetHeaders = HttpClient.DefaultRequestHeaders;
            if (defaultRequetHeaders.Accept == null || !defaultRequetHeaders.Accept.Any(m => m.MediaType == "application/json"))
            {
                HttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }

            defaultRequetHeaders.Authorization = new AuthenticationHeaderValue("Basic", basicauth);

            // Serialize our concrete class into a JSON String
            string dataJson = await Task.Run(() => JsonConvert.SerializeObject(data));

            // Wrap our JSON inside a StringContent which then can be used by the HttpClient class
            StringContent httpContent = new StringContent(dataJson, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await HttpClient.PatchAsync(webApiUrl, httpContent);

            response.EnsureSuccessStatusCode();

            return response;
        }

        return null;
    }

    /// <summary>
    /// Calls the protected Web API and processes the result
    /// </summary>
    /// <param name="webApiUrl">Url of the Web API to call (supposed to return Json)</param>
    /// <param name="data">Json payload</param>
    /// <param name="basicauth">Access token used as a basic auth to call the Web API</param>
    public async Task<HttpResponseMessage?> PostAsync(string webApiUrl, JObject data, string basicauth)
    {
        if (string.IsNullOrWhiteSpace(webApiUrl))
            throw new ArgumentNullException(nameof(webApiUrl), $"{nameof(ApiHelper)}.{nameof(PostAsync)}");

        if (!string.IsNullOrWhiteSpace(basicauth))
        {
            HttpRequestHeaders defaultRequetHeaders = HttpClient.DefaultRequestHeaders;
            if (defaultRequetHeaders.Accept == null || !defaultRequetHeaders.Accept.Any(m => m.MediaType == "application/json"))
            {
                HttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }

            defaultRequetHeaders.Authorization = new AuthenticationHeaderValue("Basic", basicauth);

            // Serialize our concrete class into a JSON String (camelCase)
            JsonSerializerSettings camelSettings = new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            string dataJson = await Task.Run(() => JsonConvert.SerializeObject(data, camelSettings));

            // Wrap our JSON inside a StringContent which then can be used by the HttpClient class
            StringContent httpContent = new StringContent(dataJson, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await HttpClient.PostAsync(webApiUrl, httpContent);

            response.EnsureSuccessStatusCode();

            return response;
        }

        return null;
    }

    /// <summary>
    /// Calls the protected Web API and processes the result
    /// </summary>
    /// <param name="webApiUrl">Url of the Web API to call</param>
    /// <param name="data">StreamContent payload</param>
    /// <param name="basicauth">Access token used as a basic auth to call the Web API</param>
    public async Task<HttpResponseMessage?> PutAsync(string webApiUrl, StreamContent data, string basicauth)
    {
        if (string.IsNullOrWhiteSpace(webApiUrl))
            throw new ArgumentNullException(nameof(webApiUrl), $"{nameof(webApiUrl)}.{nameof(PutAsync)}");

        if (!string.IsNullOrWhiteSpace(basicauth))
        {
            HttpRequestHeaders defaultRequetHeaders = HttpClient.DefaultRequestHeaders;
            if (defaultRequetHeaders.Accept == null || !defaultRequetHeaders.Accept.Any(m => m.MediaType == "application/json"))
            {
                HttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }

            defaultRequetHeaders.Authorization = new AuthenticationHeaderValue("Basic", basicauth);

            HttpResponseMessage response = await HttpClient.PutAsync(webApiUrl, data);

            //response.EnsureSuccessStatusCode();

            return response;
        }

        return null;
    }
}
