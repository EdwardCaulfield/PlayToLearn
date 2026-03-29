using Google.MobileAds;
using Microsoft.Maui;
using Microsoft.Maui.Handlers;
using UIKit;

namespace MusicTrainer2
{
    public partial class CustomBannerHandler : ViewHandler<Advertising_View, BannerView>
    {
        const string _Admob_ID = "ca-app-pub-5329938680104028/5222419992";

        public static IPropertyMapper<Advertising_View, CustomBannerHandler> Mapper =
            new PropertyMapper<Advertising_View, CustomBannerHandler>(ViewHandler.ViewMapper);

        public CustomBannerHandler() : base(Mapper) { }

        protected override BannerView CreatePlatformView()
        {
            var adView = new BannerView(AdSizeCons.Banner)
            {
                AdUnitId = _Admob_ID,
                RootViewController = GetVisibleViewController(),
                ClipsToBounds = true
            };

            adView.AdReceived += (sender, e) => { };
            adView.LoadRequest(Request.GetDefaultRequest());

            return adView;
        }

        UIViewController GetVisibleViewController()
        {
            foreach (var scene in UIApplication.SharedApplication.ConnectedScenes)
            {
                if (scene is UIWindowScene windowScene)
                {
                    foreach (var window in windowScene.Windows)
                    {
                        if (window.IsKeyWindow)
                        {
                            var root = window.RootViewController;
                            if (root?.PresentedViewController is UINavigationController nav)
                                return nav.VisibleViewController;
                            if (root?.PresentedViewController is UITabBarController tab)
                                return tab.SelectedViewController;
                            return root?.PresentedViewController ?? root;
                        }
                    }
                }
            }
            return null;
        }
    }
}
