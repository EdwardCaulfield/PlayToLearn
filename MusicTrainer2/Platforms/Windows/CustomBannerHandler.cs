using Microsoft.Maui;
using Microsoft.Maui.Handlers;
using Microsoft.UI.Xaml.Controls;

namespace MusicTrainer2
{
    // Windows does not support Google Mobile Ads — stub handler returns an empty Grid
    public partial class CustomBannerHandler : ViewHandler<Advertising_View, Grid>
    {
        public static IPropertyMapper<Advertising_View, CustomBannerHandler> Mapper =
            new PropertyMapper<Advertising_View, CustomBannerHandler>(ViewHandler.ViewMapper);

        public CustomBannerHandler() : base(Mapper) { }

        protected override Grid CreatePlatformView() => new Grid();
    }
}
