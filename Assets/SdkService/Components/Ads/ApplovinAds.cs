#if HAS_APPLOVIN_SDK
using SdkService.Components.Ads;
using SdkService.Components.Tracking;
using SdkService.Runtime;
using System;
using UnityEngine;

namespace SdkService.Components
{
    public class ApplovinAds : IAdsProvider
    {
        [HideInInspector] public int isInitialize = 0;

        private int interstitialRetryAttempt;
        private int rewardedRetryAttempt;
        private Action rewardAdsCloseCallback;
        private Action rewardAdsRewardedCallback;
        private Action interCallback;
        private bool showBanner = false;

        public void InitAds()
        {
            MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) =>
            {
                isInitialize = 1;
                RequestAds();
            };

            MaxSdk.SetSdkKey(SdkSetting.RuntimeAsset.ApplovinMaxSetting.ApplovinSDKKey);
            MaxSdk.InitializeSdk();
        }

        public void RequestAds()
        {
            RequestRewardVideo();
            RequestBanner();
            RequestInterstitial();
        }

        #region Interstial ads

        private void RequestInterstitial()
        {
            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoadedEvent;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailedEvent;
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterstitialDisplayedEvent;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialClickedEvent;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHiddenEvent;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialAdFailedToDisplayEvent;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnAdRevenuePaidEvent;
            LoadInterstitial();
        }

        private void LoadInterstitial()
        {
            MaxSdk.LoadInterstitial(SdkSetting.RuntimeAsset.ApplovinMaxSetting.InterstitialAdId);
        }

        private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_INTER_LOAD, adInfo.Placement);
#endif

#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_InterSuccessfullyLoaded();
#endif
            interstitialRetryAttempt = 0;
        }

        private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            interstitialRetryAttempt++;
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_INTER_FAIL, "", errorInfo.Message);
#endif
            double retryDelay = Math.Pow(2, Math.Min(6, interstitialRetryAttempt));
            AdsService.Instance.Invoke("LoadInterstitial", (float)retryDelay);
        }

        private void OnInterstitialDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_INTER_SHOW, adInfo.Placement);
#endif

#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_InterDisplayed();
#endif
        }

        private void OnInterstitialAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo,
            MaxSdkBase.AdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_INTER_FAIL, adInfo.Placement, errorInfo.Message);
#endif
            // Interstitial ad failed to display. AppLovin recommends that you load the next ad.
            interCallback?.Invoke();
            interCallback = null;
            LoadInterstitial();
        }

        private void OnInterstitialClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_INTER_CLICK, adInfo.Placement);
#endif
        }

        private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            // Interstitial ad is hidden. Pre-load the next ad.
            interCallback?.Invoke();
            interCallback = null;
            LoadInterstitial();
        }

        public void ShowInterstitial(string location, Action interCallback)
        {
            this.interCallback = interCallback;
            MaxSdk.ShowInterstitial(SdkSetting.RuntimeAsset.ApplovinMaxSetting.InterstitialAdId);
#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_InterShowed();
#endif
        }

        #endregion Interstial Ads

        #region Banner Ads

        public void RequestBanner()
        {
            MaxSdk.CreateBanner(SdkSetting.RuntimeAsset.ApplovinMaxSetting.BannerAdId, (MaxSdkBase.BannerPosition)SdkSetting.RuntimeAsset.ApplovinMaxSetting.BannerPos);
            MaxSdk.SetBannerExtraParameter(SdkSetting.RuntimeAsset.ApplovinMaxSetting.BannerAdId, "adaptive_banner", "false");
            // Set background or background color for banners to be fully functional
            MaxSdk.SetBannerBackgroundColor(SdkSetting.RuntimeAsset.ApplovinMaxSetting.BannerAdId, new Color(0, 0, 0, 0));

            MaxSdkCallbacks.Banner.OnAdLoadedEvent += OnBannerAdLoadedEvent;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += OnBannerAdLoadFailedEvent;
            MaxSdkCallbacks.Banner.OnAdClickedEvent += OnBannerAdClickedEvent;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnAdRevenuePaidEvent;
            MaxSdkCallbacks.Banner.OnAdExpandedEvent += OnBannerAdExpandedEvent;
            MaxSdkCallbacks.Banner.OnAdCollapsedEvent += OnBannerAdCollapsedEvent;

            showBanner = false;
        }

        private void OnBannerAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (!showBanner)
            {
                showBanner = true;
                ShowBanner();
            }
        }

        private void OnBannerAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
        }

        private void OnBannerAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
        }

        private void OnBannerAdExpandedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
        }

        private void OnBannerAdCollapsedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
        }

        public void ShowBanner()
        {
            MaxSdk.ShowBanner(SdkSetting.RuntimeAsset.ApplovinMaxSetting.BannerAdId);
        }

        public void HideBanner()
        {
            MaxSdk.HideBanner(SdkSetting.RuntimeAsset.ApplovinMaxSetting.BannerAdId);
        }

        #endregion Banner Ads

        #region Rewarded Ads

        private void RequestRewardVideo()
        {
            // Attach callback
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedAdLoadedEvent;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedAdLoadFailedEvent;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedAdDisplayedEvent;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedAdClickedEvent;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnAdRevenuePaidEvent;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedAdHiddenEvent;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedAdFailedToDisplayEvent;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;
            // Load the first rewarded ad
            LoadRewardedAd();
        }

        private void LoadRewardedAd()
        {
            MaxSdk.LoadRewardedAd(SdkSetting.RuntimeAsset.ApplovinMaxSetting.RewardAdId);
        }

        private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            // Rewarded ad is ready for you to show. MaxSdk.IsRewardedAdReady(adUnitId) now returns 'true'. 
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_OFFER, adInfo.Placement);
#endif

#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_RewardedSuccessfullyLoaded();
#endif
            // Reset retry attempt
            rewardedRetryAttempt = 0;
        }

        private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_FAIL, "", errorInfo.Message);
#endif
            // Rewarded ad failed to load    
            rewardedRetryAttempt++;
            double retryDelay = Math.Pow(2, Math.Min(6, rewardedRetryAttempt));
            AdsService.Instance.Invoke("LoadRewardedAd", (float)retryDelay);
        }

        private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_SHOW, adInfo.Placement);
#endif

#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_RewardedDisplayed();
#endif
        }

        private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo,
            MaxSdkBase.AdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_FAIL, adInfo.Placement, errorInfo.Message);
#endif
            // Rewarded ad failed to display. AppLovin recommends that you load the next ad.
            LoadRewardedAd();
        }

        private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_CLICK, adInfo.Placement);
#endif
        }

        private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            // Rewarded ad is hidden. Pre-load the next ad     
            rewardAdsCloseCallback?.Invoke();
            rewardAdsCloseCallback = null;
            LoadRewardedAd();
        }

        private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdkBase.AdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_COMPLETE, adInfo.Placement);
#endif

#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_RewardedComplete();
#endif
            rewardAdsRewardedCallback?.Invoke();
            rewardAdsRewardedCallback = null;
            LoadRewardedAd();
        }

        public void ShowRewardVideo(string location, string buttonName, Action rewardedCallback,
            Action closeCallback = null, Action loadFailCallback = null)
        {
#if UNITY_EDITOR
            rewardedCallback.Invoke();
            return;
#endif

            if (!MaxSdk.IsRewardedAdReady(SdkSetting.RuntimeAsset.ApplovinMaxSetting.RewardAdId))
            {
            }
            else
            {
                this.rewardAdsRewardedCallback = rewardedCallback;
                this.rewardAdsCloseCallback = closeCallback;
                MaxSdk.ShowRewardedAd(SdkSetting.RuntimeAsset.ApplovinMaxSetting.RewardAdId);
#if HAS_APPSFLYER_SDK
                TrackingService.Instance.AppsFlyerTracking_RewardedShowed();
#endif
            }
        }

        #endregion Rewarded Ads

        private void OnAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsImpression("AppLovin", adInfo.NetworkName, adInfo.AdUnitIdentifier, adInfo.AdFormat, adInfo.Revenue, "USD"); //All AppLovin revenue is sent in USD
#endif

#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_AdsRevenue("AppLovin", adInfo.NetworkName, adInfo.AdUnitIdentifier, adInfo.AdFormat, adInfo.Revenue, "USD", AppsFlyerSDK.AppsFlyerAdRevenueMediationNetworkType.AppsFlyerAdRevenueMediationNetworkTypeApplovinMax); //All AppLovin revenue is sent in USD
#endif
        }

    }
}
#endif

[System.Serializable]
public struct AdImpressionEvent
{
    //public MaxSdkBase.AdInfo adInfo;
    public string platform;
}

[System.Serializable]
public struct AdImpressionGotRewardEvent
{
    //public MaxSdkBase.AdInfo adInfo;
    public string platform;
}