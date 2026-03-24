#if HAS_IRONSOURCE
using SdkService.Components.Tracking;
using SdkService.Runtime;
using System;
using UnityEngine;
using Logger = SdkService.Components.Log.Logger;

namespace SdkService.Components
{
    public class IronSourceAds : IAdsProvider
    {
        private Action rewardAdsCloseCallback;
        private Action rewardAdsRewardedCallback;

        private Action interAdsRewardedCallback;

        public static ISAdQualityCustomMediationRevenue customMediationRevenue = new ISAdQualityCustomMediationRevenue();

        [HideInInspector]
        public bool isInitialize = false;

        public void InitAds()
        {
            if (SdkSetting.RuntimeAsset.IronSourceSetting.SetConsent)
            {
                IronSource.Agent.setConsent(SdkSetting.RuntimeAsset.IronSourceSetting.SetConsent);
            }
            IronSource.Agent.validateIntegration();
            IronSource.Agent.init(SdkSetting.RuntimeAsset.IronSourceSetting.AppKey);

            AdQualitySdkInit adQualitySdkInit = new AdQualitySdkInit();
            ISAdQualityConfig adQualityConfig = new ISAdQualityConfig()
            {
                AdQualityInitCallback = adQualitySdkInit
            };
            adQualityConfig.LogLevel = ISAdQualityLogLevel.INFO;
            IronSourceAdQuality.Initialize(SdkSetting.RuntimeAsset.IronSourceSetting.AppKey, adQualityConfig);
            HandleAdsEvent();
            isInitialize = true;
        }

        public void HandleAdsEvent()
        {
            IronSourceEvents.onImpressionDataReadyEvent += ImpressionDataReadyEvent;

            HandleRewardAdEvent();
            HandleInterstitialAdEvent();
            HandleBannerAdEvent();
            LoadInterstitialAd();
            LoadBannerAd();
        }

        #region Interstitial ads
        public void ShowInterstitial(string location, Action successInterCallback)
        {
            this.interAdsRewardedCallback = successInterCallback;

            if (IsInterstitialReady())
            {
                Logger.Log(GetType().Name ,"IronSource.Agent.isInterstitialAvailable - True");
                IronSource.Agent.showInterstitial(location);
            }
            else
            {
                Logger.Log(GetType().Name, "IronSource.Agent.isInterstitialAvailable - False");
            }
        }

        private void HandleInterstitialAdEvent()
        {
            IronSourceInterstitialEvents.onAdReadyEvent += InterstitialOnAdReadyEvent;
            IronSourceInterstitialEvents.onAdLoadFailedEvent += InterstitialOnAdLoadFailed;
            IronSourceInterstitialEvents.onAdOpenedEvent += InterstitialOnAdOpenedEvent;
            IronSourceInterstitialEvents.onAdClickedEvent += InterstitialOnAdClickedEvent;
            IronSourceInterstitialEvents.onAdShowSucceededEvent += InterstitialOnAdShowSucceededEvent;
            IronSourceInterstitialEvents.onAdShowFailedEvent += InterstitialOnAdShowFailedEvent;
            IronSourceInterstitialEvents.onAdClosedEvent += InterstitialOnAdClosedEvent;
        }

        void InterstitialOnAdReadyEvent(IronSourceAdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_INTER_LOAD, "");
#endif

#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_InterSuccessfullyLoaded();
#endif
            Logger.Log(GetType().Name, "I got InterstitialOnAdReadyEvent With AdInfo " + adInfo.ToString());
        }
        
        void InterstitialOnAdLoadFailed(IronSourceError ironSourceError)
        {
            Logger.Log(GetType().Name, "I got InterstitialOnAdLoadFailed With Error: " + ironSourceError.ToString());
        }
        
        void InterstitialOnAdOpenedEvent(IronSourceAdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_INTER_SHOW, "");
#endif

#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_InterShowed();
#endif
            customMediationRevenue.AdType = ISAdQualityAdType.INTERSTITIAL;
            IronSourceAdQuality.SendCustomMediationRevenue(customMediationRevenue);
            Logger.Log(GetType().Name, "I got InterstitialOnAdOpenedEvent With AdInfo " + adInfo.ToString());
        }
        
        void InterstitialOnAdClickedEvent(IronSourceAdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_INTER_CLICK, "");
#endif
            Logger.Log(GetType().Name, "I got InterstitialOnAdClickedEvent With Placement" + adInfo.ToString() + "And AdInfo " + adInfo.ToString());
        }
        
        void InterstitialOnAdShowFailedEvent(IronSourceError ironSourceError, IronSourceAdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_INTER_FAIL, "");
#endif
            Logger.Log(GetType().Name, "I got InterstitialAdOpenedEvent With Error" + ironSourceError.ToString() + "And AdInfo " + adInfo.ToString());
            LoadInterstitialAd();
        }
        
        void InterstitialOnAdClosedEvent(IronSourceAdInfo adInfo)
        {
            Logger.Log(GetType().Name, "I got InterstitialOnAdClosedEvent With AdInfo " + adInfo.ToString());
            LoadInterstitialAd();
        }

        void InterstitialOnAdShowSucceededEvent(IronSourceAdInfo adInfo)
        {
            interAdsRewardedCallback?.Invoke();
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_INTER_COMPELETE, "");
#endif
            Logger.Log(GetType().Name, "I got InterstitialOnAdRewardedEvent With Placement: " + adInfo.ToString() + " And AdInfo: " + adInfo.ToString());
            LoadInterstitialAd();
        }
        public void LoadInterstitialAd()
        {
            Logger.Log(GetType().Name, "Load Interstitial");
            IronSource.Agent.loadInterstitial();
        }

        public bool IsInterstitialReady()
        {
            if (!isInitialize)
            {
                Logger.Log(GetType().Name, "AdsManager Not Initialize");
                return false;
            }

            if (!IronSource.Agent.isInterstitialReady())
            {
                Logger.Log(GetType().Name, "IronSource Interstitial Not Available");
                return false;
            }
            return true;
        }
        #endregion

        #region RewardVideo
        public void ShowRewardVideo(string location, string buttonName, Action finishVideoCallback, Action failedVideoCallback = null, Action skippedVideoCallback = null)
        {
            this.rewardAdsRewardedCallback = finishVideoCallback;
            this.rewardAdsCloseCallback = failedVideoCallback;

            if (IsRewardVideoAvaiable())
            {
                Logger.Log(GetType().Name, "IronSource.Agent.isRewardedVideoAvailable - True");
                IronSource.Agent.showRewardedVideo(location);
            }
            else
            {
                Logger.Log(GetType().Name, "IronSource.Agent.isRewardedVideoAvailable - False");
            }
        }

        private void HandleRewardAdEvent()
        {
            IronSourceRewardedVideoEvents.onAdOpenedEvent += RewardedVideoOnAdOpenedEvent;
            IronSourceRewardedVideoEvents.onAdClosedEvent += RewardedVideoOnAdClosedEvent;
            IronSourceRewardedVideoEvents.onAdAvailableEvent += RewardedVideoOnAdAvailable;
            IronSourceRewardedVideoEvents.onAdUnavailableEvent += RewardedVideoOnAdUnavailable;
            IronSourceRewardedVideoEvents.onAdShowFailedEvent += RewardedVideoOnAdShowFailedEvent;
            IronSourceRewardedVideoEvents.onAdRewardedEvent += RewardedVideoOnAdRewardedEvent;
            IronSourceRewardedVideoEvents.onAdClickedEvent += RewardedVideoOnAdClickedEvent;
            IronSourceRewardedVideoEvents.onAdLoadFailedEvent += ReardedVideoOnAdLoadFailedEvent;
            IronSourceRewardedVideoEvents.onAdReadyEvent += ReardedVideoOnAdReadyEvent;
        }

        void RewardedVideoOnAdOpenedEvent(IronSourceAdInfo adInfo)
        {
            customMediationRevenue.AdType = ISAdQualityAdType.REWARDED;
            IronSourceAdQuality.SendCustomMediationRevenue(customMediationRevenue);
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_SHOW, "");
#endif

#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_RewardedShowed();
#endif
            Logger.Log(GetType().Name, "I got RewardedVideoOnAdOpenedEvent With AdInfo " + adInfo.ToString());
        }

        void RewardedVideoOnAdClosedEvent(IronSourceAdInfo adInfo)
        {
            Logger.Log(GetType().Name, "I got RewardedVideoOnAdClosedEvent With AdInfo " + adInfo.ToString());
            rewardAdsCloseCallback?.Invoke();
        }

        void RewardedVideoOnAdAvailable(IronSourceAdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_OFFER, "");
#endif

#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_RewardedSuccessfullyLoaded();
#endif
            Logger.Log(GetType().Name, "I got RewardedVideoOnAdAvailable With AdInfo " + adInfo.ToString());
        }
        
        void RewardedVideoOnAdUnavailable()
        {
            Logger.Log(GetType().Name, "I got ReardedVideoOnAdUnavailable");
        }
        
        void RewardedVideoOnAdRewardedEvent(IronSourcePlacement placement, IronSourceAdInfo adInfo)
        {
            Logger.Log(GetType().Name, "I got RewardedVideoOnAdRewardedEvent With Placement: " + placement.ToString() + " And AdInfo: " + adInfo.ToString());
            rewardAdsRewardedCallback?.Invoke();
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_COMPLETE, "");
#endif
        }
        
        void RewardedVideoOnAdShowFailedEvent(IronSourceError error, IronSourceAdInfo adInfo)
        {
            Logger.Log(GetType().Name, "I got RewardedVideoOnAdShowFailedEvent With Error " + error.ToString() + "And AdInfo " + adInfo.ToString());
            rewardAdsCloseCallback?.Invoke();
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_FAIL, "");
#endif
        }

        void RewardedVideoOnAdClickedEvent(IronSourcePlacement placement, IronSourceAdInfo adInfo)
        {
#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsCheck(FirebaseEvent.AD_REWARD_CLICK, "");
#endif
            Logger.Log(GetType().Name, "I got ReardedVideoOnAdClickedEvent With Placement " + placement.ToString() + "And AdInfo " + adInfo.ToString());
        }

        void ReardedVideoOnAdLoadFailedEvent(IronSourceError error)
        {
            Logger.Log(GetType().Name, "I got ReardedVideoOnAdLoadFailedEvent With Error " + error.ToString());
        }

        void ReardedVideoOnAdReadyEvent(IronSourceAdInfo adInfo)
        {
            Logger.Log(GetType().Name, "I got ReardedVideoOnAdReadyEvent With AdInfo " + adInfo.ToString());
        }

        public bool IsRewardVideoAvaiable()
        {
            if (!isInitialize)
            {
                Logger.Log(GetType().Name, "AdsManager Not Initialize");
                return false;
            }

            if (!IronSource.Agent.isRewardedVideoAvailable())
            {
                Logger.Log(GetType().Name, "IronSource RewardedVideo Not Available");
                return false;
            }
            return true;
        }
#endregion

        #region Banner
        public void LoadBannerAd()
        {
            Logger.Log(GetType().Name, "Load Banner");
            //IronSourceBannerSize size = new IronSourceBannerSize(1080, 50);
            IronSource.Agent.loadBanner(IronSourceBannerSize.SMART, IronSourceBannerPosition.BOTTOM);
        }
        public void ShowBanner()
        {
            Logger.Log(GetType().Name, "Show_Banner");
            IronSource.Agent.displayBanner();
        }
        
        public void HideBanner()
        {
            Logger.Log(GetType().Name, "Hide_Banner");
            IronSource.Agent.hideBanner();
        }

        private void HandleBannerAdEvent()
        {
            //Add AdInfo Banner Events
            IronSourceBannerEvents.onAdLoadedEvent += BannerOnAdLoadedEvent;
            IronSourceBannerEvents.onAdLoadFailedEvent += BannerOnAdLoadFailedEvent;
            IronSourceBannerEvents.onAdClickedEvent += BannerOnAdClickedEvent;
            IronSourceBannerEvents.onAdScreenPresentedEvent += BannerOnAdScreenPresentedEvent;
            IronSourceBannerEvents.onAdScreenDismissedEvent += BannerOnAdScreenDismissedEvent;
            IronSourceBannerEvents.onAdLeftApplicationEvent += BannerOnAdLeftApplicationEvent;
        }

        void BannerOnAdLoadedEvent(IronSourceAdInfo adInfo)
        {
            Logger.Log(GetType().Name, "Banner Available");
            ShowBanner();
        }
        
        void BannerOnAdLoadFailedEvent(IronSourceError ironSourceError)
        {
            Logger.Log(GetType().Name, "Banner Load Faile");
            LoadBannerAd();
        }
        
        void BannerOnAdClickedEvent(IronSourceAdInfo adInfo)
        {
            Logger.Log(GetType().Name, "Banner Ad click");
            HideBanner();
        }
        
        void BannerOnAdScreenPresentedEvent(IronSourceAdInfo adInfo)
        {
            Logger.Log(GetType().Name, "I got InterstitialOnAdRewardedEvent With Placement: " + adInfo.ToString() + " And AdInfo: " + adInfo.ToString());
            LoadBannerAd();
        }
        
        void BannerOnAdScreenDismissedEvent(IronSourceAdInfo adInfo)
        {
            Logger.Log(GetType().Name, "Banner Ad DismissedEvent");
            LoadBannerAd();
        }
        
        void BannerOnAdLeftApplicationEvent(IronSourceAdInfo adInfo)
        {
        }
        #endregion Banner

        void ImpressionDataReadyEvent(IronSourceImpressionData impressionData)
        {
            if (impressionData == null) return;
#if HAS_APPSFLYER_SDK
            TrackingService.Instance.AppsFlyerTracking_AdsRevenue("IronSource", impressionData.adNetwork, impressionData.adUnit, "", (double)impressionData.revenue, "USD", AppsFlyerSDK.AppsFlyerAdRevenueMediationNetworkType.AppsFlyerAdRevenueMediationNetworkTypeIronSource);
#endif

#if HAS_FIREBASE_SDK
            TrackingService.Instance.FirebaseTracking_AdsImpression("IronSource", impressionData.adNetwork, impressionData.adUnit, "", (double)impressionData.revenue, "USD");
#endif
        }
        public class AdQualitySdkInit : ISAdQualityInitCallback
        {

            public void adQualitySdkInitSuccess()
            {
                Logger.Log(GetType().Name, "adQualitySdkInitSuccess");
                IronSourceAds.customMediationRevenue.MediationNetwork = ISAdQualityMediationNetwork.LEVEL_PLAY;
                IronSourceAds.customMediationRevenue.AdType = ISAdQualityAdType.REWARDED_VIDEO;
                IronSourceAds.customMediationRevenue.Revenue = 1.2;
            }
            public void adQualitySdkInitFailed(ISAdQualityInitError adQualitySdkInitError, string errorMessage)
            {
                Logger.Log(GetType().Name, "adQualitySdkInitFailed " + adQualitySdkInitError + " message: " + errorMessage);
            }
        }
    }
}
#endif
