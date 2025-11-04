using MauiDataFlowDemo.Models;

namespace MauiDataFlowDemo.Services;

public interface IApiService
{
    Task<List<Post>> GetPostsAsync();
}
