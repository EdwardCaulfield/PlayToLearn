using Google.Android.Gms.Ads;
using Microsoft.Maui;
using Microsoft.Maui.Handlers;

namespace MusicTrainer2
{
    public partial class CustomBannerHandler : ViewHandler<Advertising_View, AdView>
    {
        const string _Admob_ID = "ca-app-pub-5329938680104028/5222419992";

        public static IPropertyMapper<Advertising_View, CustomBannerHandler> Mapper =
            new PropertyMapper<Advertising_View, CustomBannerHandler>(ViewHandler.ViewMapper);

        public CustomBannerHandler() : base(Mapper) { }

        protected override AdView CreatePlatformView()
        {
            var adView = new AdView(Context)
            {
                AdSize = AdSize.SmartBanner,
                AdUnitId = _Admob_ID
            };

            adView.LoadAd(new AdRequest.Builder().Build());

            return adView;
        }
    }
}
