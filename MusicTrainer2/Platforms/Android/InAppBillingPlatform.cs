using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Runtime;
using MusicTrainer2.Plugin.InAppBilling.Abstractions;

namespace MusicTrainer2
{
    /// <summary>
    /// Android in-app billing stub.
    /// The original implementation used the deprecated Com.Android.Vending.Billing AIDL API
    /// (removed from Google Play in 2021). A full migration to the Google Play Billing Library
    /// is required before purchases will work on Android.
    /// </summary>
    [Preserve(AllMembers = true)]
    public class InAppBillingPlatform : BaseInAppBilling
    {
        public override bool InTestingMode { get; set; }

        public override Task<bool> ConnectAsync() => Task.FromResult(false);

        public override Task DisconnectAsync() => Task.CompletedTask;

        public override Task<IEnumerable<InAppBillingProduct>> GetProductInfoAsync(ItemType itemType, params string[] productIds)
            => throw new NotImplementedException("Android billing not yet migrated to Google Play Billing Library.");

        public override Task<IEnumerable<InAppBillingPurchase>> GetPurchasesAsync(ItemType itemType, IInAppBillingVerifyPurchase verifyPurchase = null)
            => throw new NotImplementedException("Android billing not yet migrated to Google Play Billing Library.");

        public override Task<InAppBillingPurchase> PurchaseAsync(string productId, ItemType itemType, string payload, IInAppBillingVerifyPurchase verifyPurchase = null)
            => throw new NotImplementedException("Android billing not yet migrated to Google Play Billing Library.");

        public override Task<InAppBillingPurchase> ConsumePurchaseAsync(string productId, string purchaseToken)
            => throw new NotImplementedException("Android billing not yet migrated to Google Play Billing Library.");

        public override Task<InAppBillingPurchase> ConsumePurchaseAsync(string productId, ItemType itemType, string payload, IInAppBillingVerifyPurchase verifyPurchase = null)
            => throw new NotImplementedException("Android billing not yet migrated to Google Play Billing Library.");

        /// <summary>
        /// Called from MainActivity.OnActivityResult — no-op until billing is migrated.
        /// </summary>
        public static void HandleActivityResult(int requestCode, Result resultCode, Intent data) { }
    }
}
