using System.Net.Http.Json;
using MauiDataFlowDemo.Models;

namespace MauiDataFlowDemo.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient httpClient)
    {
        _http = httpClient;
    }

    public async Task<List<Post>> GetPostsAsync()
    {
        var result = await _http.GetFromJsonAsync<List<Post>>("posts");
        return result ?? new List<Post>();
    }
}
