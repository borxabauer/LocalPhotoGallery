using LocalPhotoGallery.Services; // 1. Agrega este using arriba si no está
using LocalPhotoGallery.ViewModels;
using Microsoft.Extensions.Logging;

namespace LocalPhotoGallery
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

            // REGISTRA AQUÍ EL SERVICIO DE BASE DE DATOS (Patrón Singleton)
            builder.Services.AddSingleton<DatabaseService>();

            // REGISTRA AQUÍ LOS VIEWMODELS
            builder.Services.AddSingleton<AlbumsViewModel>();

            // REGISTRA LA PÁGINA PRINCIPAL para que se pueda resolver con DI
            builder.Services.AddSingleton<MainPage>();

            // REGISTRA AQUÍ EL SERVICIO DE BASE DE DATOS
            builder.Services.AddSingleton<DatabaseService>();

            // REGISTRA AQUÍ LOS VIEWMODELS
            builder.Services.AddSingleton<AlbumsViewModel>();

            // REGISTRA AQUÍ LAS VISTAS (PÁGINAS)
            builder.Services.AddSingleton<MainPage>();

            // ... código posterior ...

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}