using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MusicTrainer2.Plugin.InAppBilling.Abstractions;

namespace MusicTrainer2
{
    // Stub implementation — in-app billing removed; all features are permanently enabled.
    public class InAppBillingPlatform : BaseInAppBilling
    {
        public override bool InTestingMode { get; set; }

        public override Task<bool> ConnectAsync() => Task.FromResult(false);

        public override Task DisconnectAsync() => Task.CompletedTask;

        public override Task<IEnumerable<InAppBillingProduct>> GetProductInfoAsync(ItemType itemType, params string[] productIds) =>
            Task.FromResult<IEnumerable<InAppBillingProduct>>(null);

        public override Task<IEnumerable<InAppBillingPurchase>> GetPurchasesAsync(ItemType itemType, IInAppBillingVerifyPurchase verifyPurchase = null) =>
            Task.FromResult<IEnumerable<InAppBillingPurchase>>(null);

        public override Task<InAppBillingPurchase> PurchaseAsync(string productId, ItemType itemType, string payload, IInAppBillingVerifyPurchase verifyPurchase = null) =>
            Task.FromResult<InAppBillingPurchase>(null);

        public override Task<InAppBillingPurchase> ConsumePurchaseAsync(string productId, string purchaseToken) =>
            Task.FromResult<InAppBillingPurchase>(null);

        public override Task<InAppBillingPurchase> ConsumePurchaseAsync(string productId, ItemType itemType, string payload, IInAppBillingVerifyPurchase verifyPurchase = null) =>
            Task.FromResult<InAppBillingPurchase>(null);
    }
}
