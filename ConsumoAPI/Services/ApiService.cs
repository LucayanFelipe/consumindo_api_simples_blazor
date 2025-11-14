using System.Text;
using System.Text.Json;
using ConsumoAPI.Models;

namespace ConsumoAPI.Services;

public class ApiService(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // Generic helpers to support consumption of other APIs in the future
    private static async Task<T?> DeserializeAsync<T>(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(content, JsonOptions);
    }

    private async Task<ApiResponse<TRes>> GetAsync<TRes>(string path)
    {
        try
        {
            var resp = await httpClient.GetAsync(path);
            var data = await DeserializeAsync<TRes>(resp);
            return new ApiResponse<TRes> { Data = data };
        }
        catch (Exception ex)
        {
            return new ApiResponse<TRes> { Error = ex.Message };
        }
    }

    private async Task<ApiResponse<TRes>> PostAsync<TReq, TRes>(string path, TReq body)
    {
        try
        {
            var json = JsonSerializer.Serialize(body, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var resp = await httpClient.PostAsync(path, content);
            var data = await DeserializeAsync<TRes>(resp);
            return new ApiResponse<TRes> { Data = data };
        }
        catch (Exception ex)
        {
            return new ApiResponse<TRes> { Error = ex.Message };
        }
    }

    private async Task<ApiResponse<TRes>> PutAsync<TReq, TRes>(string path, TReq body)
    {
        try
        {
            var json = JsonSerializer.Serialize(body, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var resp = await httpClient.PutAsync(path, content);
            var data = await DeserializeAsync<TRes>(resp);
            return new ApiResponse<TRes> { Data = data };
        }
        catch (Exception ex)
        {
            return new ApiResponse<TRes> { Error = ex.Message };
        }
    }

    private async Task<ApiResponse<bool>> DeleteAsync(string path)
    {
        try
        {
            var resp = await httpClient.DeleteAsync(path);
            resp.EnsureSuccessStatusCode();
            return new ApiResponse<bool> { Data = true };
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool> { Error = ex.Message };
        }
    }
}
