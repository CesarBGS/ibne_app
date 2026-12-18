using IBNE.Services;
using IBNE.Views;
using Microsoft.Extensions.Logging;

namespace IBNE
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddSingleton<FirebaseService>();
            builder.Services.AddTransient<CultosPage>();
            builder.Services.AddTransient<BibliaPage>();
            builder.Services.AddTransient<HinarioPage>();
            builder.Services.AddTransient<ContribuaPage>();
            builder.Services.AddTransient<EventosPage>();
            builder.Services.AddTransient<MainPage>();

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

            return builder.Build();
        }
    }
}
