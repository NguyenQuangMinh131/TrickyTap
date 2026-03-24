using SdkService.Components.Log;
using System;

namespace SdkService.Components.Ads
{
    public class AdsService : SingletonMonoDontDestroy<AdsService>
    {
        private IAdsProvider adsProvider;
        public bool IsRewardedAvailable
        {
            get
            {
#if UNITY_EDITOR
                return true;
#else
            return adsProvider == null || adsProvider.IsRewardedAvailable;
#endif
            }
        }

        public bool IsAvailable => adsProvider != null;

        public void Init()
        {
#if HAS_APPLOVIN_SDK
            adsProvider = new ApplovinAds();
#elif HAS_IRONSOURCE
            adsProvider = new IronSourceAds();
#endif
            adsProvider = new AdmobAdsProvider();
            if (adsProvider != null)
            {
                adsProvider.InitAds();
            }
        }

        public void ShowBanner()
        {
            if (adsProvider == null)
            {
                Logger.LogWarning(GetType().Name, "No Ads service has installed!");
                return;
            }

            adsProvider.ShowBanner();
        }

        public void HideBanner()
        {
            if (adsProvider == null)
            {
                Logger.LogWarning(GetType().Name, "No Ads service has installed!");
                return;
            }

            adsProvider.HideBanner();
        }

        public void ShowInterstitial(string location, Action interCallback)
        {
            if (adsProvider == null)
            {
                Logger.LogWarning(GetType().Name, "No Ads service has installed!");
                return;
            }

            adsProvider.ShowInterstitial(location, interCallback);
        }

        public void ShowRewardVideo(string location, string buttonName, Action<bool> rewardedCallback,
            Action closeCallback = null, Action loadFailCallback = null)
        {
            if (adsProvider == null)
            {
                Logger.LogWarning(GetType().Name, "No Ads service has installed!");
                return;
            }

            adsProvider.ShowRewardVideo(location, buttonName, rewardedCallback, closeCallback, loadFailCallback);
        }
    }
}