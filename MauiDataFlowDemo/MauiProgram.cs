using MauiDataFlowDemo.Services;
using MauiDataFlowDemo.Data;
using SQLitePCL;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MauiDataFlowDemo;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        Batteries_V2.Init();

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // Register HttpClient
        builder.Services.AddHttpClient<IApiService, ApiService>(client =>
        {
            client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
        });

        // SQLite path + repository
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "posts.db3");
        builder.Services.AddSingleton<IPostRepository>(s => new SqlitePostRepository(dbPath));

        return builder.Build();
    }
}
