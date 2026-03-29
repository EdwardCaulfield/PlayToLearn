using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace MusicTrainer2
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                .ConfigureMauiHandlers(handlers =>
                {
                    handlers.AddHandler<Advertising_View, CustomBannerHandler>();
                });

            builder.Services.AddSingleton<IAudio_Capture, Audio_Capture_Platform>();
            builder.Services.AddSingleton<ILocalize, Localize_Platform>();

            return builder.Build();
        }
    }
}
