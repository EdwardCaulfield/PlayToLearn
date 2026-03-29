using Foundation;
using Google.MobileAds;
using UIKit;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace MusicTrainer2
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        public override bool FinishedLaunching(UIApplication app, NSDictionary options)
        {
            UIApplication.SharedApplication.IdleTimerDisabled = true;

            var result = base.FinishedLaunching(app, options);

            MobileAds.SharedInstance.Start(completionHandler: null);

            return result;
        }
    }
}
