using System.Net.Http;

namespace ConsumoAPI.Services;

public interface IApiClientProvider
{
    HttpClient GetClient(string name);
}