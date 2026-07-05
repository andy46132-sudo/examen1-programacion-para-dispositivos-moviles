using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using CRUDMaui.Data;
using CRUDMaui.View;

namespace CRUDMaui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            string server;

#if ANDROID
                server = "10.0.2.2"; // Emulador
#else
            server = "DESKTOP-LL74P6B";   // Windows
#endif

            builder.Services.AddDbContext<appContext>(options =>
                options.UseSqlServer(
                    $"Server={server};Database=MauiDB;" +
                    "User Id=user_p;Password=1234;" +
                    "TrustServerCertificate=True;"
                )
            );

            builder.Services.AddSingleton<App>();
            builder.Services.AddTransient<ProductosPage>();
            builder.Services.AddTransient<EditProductPage>();
            builder.Services.AddTransient<ClientesPage>();
            builder.Services.AddTransient<EditClientePage>();
            builder.Services.AddTransient<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
