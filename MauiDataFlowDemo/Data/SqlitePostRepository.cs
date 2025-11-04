using SQLite;
using MauiDataFlowDemo.Models;

namespace MauiDataFlowDemo.Data;

public class SqlitePostRepository : IPostRepository
{
    private readonly string _dbPath;
    private SQLiteAsyncConnection? _db;

    public SqlitePostRepository(string dbPath)
    {
        _dbPath = dbPath;
    }

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_db is null)
        {
            _db = new SQLiteAsyncConnection(_dbPath);
            await _db.CreateTableAsync<Post>();
        }
        return _db;
    }

    public async Task InitAsync()
    {
        await GetConnectionAsync();
    }

    public async Task InsertAllAsync(IEnumerable<Post> posts)
    {
        var db = await GetConnectionAsync();
        await db.InsertAllAsync(posts, true);
    }

    public async Task<List<Post>> GetAllAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<Post>().OrderBy(p => p.Id).ToListAsync();
    }

    public async Task ReplaceAllAsync(IEnumerable<Post> posts)
    {
        var db = await GetConnectionAsync();
        await db.DeleteAllAsync<Post>();
        await db.InsertAllAsync(posts, true);
    }
}
