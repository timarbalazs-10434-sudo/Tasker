using MauiJegyzet13c12025.mvvm.model;
using MauiJegyzet13c12025.repository;
using Microsoft.Extensions.Logging;

namespace MauiJegyzet13c12025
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
                    fonts.AddFont("Geist-ExtraLight.ttf", "GeistExtraLight");
                });
            builder.Services.AddSingleton<BaseRepository<MauiJegyzet13c12025.mvvm.model.Jegyzet>>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
