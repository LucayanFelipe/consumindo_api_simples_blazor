using System.Net.Http;

namespace ConsumoAPI.Services;

public class ApiClientProvider(IHttpClientFactory httpClientFactory) : IApiClientProvider
{
    public HttpClient GetClient(string name) => httpClientFactory.CreateClient(name);
}