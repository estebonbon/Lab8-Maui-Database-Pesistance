using Microsoft.Extensions.Logging;
using Lab8.ViewModels;
using Lab8.Services;

namespace Lab8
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<MainViewModel>();

            //Register the DabaseService class with the dependency injection container, so that it can be injected into other classes that require it
            builder.Services.AddSingleton<DatabaseService>();

            return builder.Build();
        }
    }
}
