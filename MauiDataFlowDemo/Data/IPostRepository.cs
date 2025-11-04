using MauiDataFlowDemo.Models;

namespace MauiDataFlowDemo.Data;

public interface IPostRepository
{
    Task InitAsync();
    Task InsertAllAsync(IEnumerable<Post> posts);
    Task<List<Post>> GetAllAsync();
    Task ReplaceAllAsync(IEnumerable<Post> posts);
}
