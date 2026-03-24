using System;
using GoogleMobileAds.Api;
using UnityEngine;

namespace SdkService.Components.Ads
{
    public class AdmobAdsProvider : IAdsProvider
    {
        private BannerView bannerView;
        private InterstitialAd interstitialAd;
        private RewardedAd rewardedAd;

        public bool IsRewardedAvailable { get; set; }

        public void InitAds()
        {
            MobileAds.Initialize(initStatus =>
            {
                Debug.Log("AdMob Initialized");
            });

            RequestBanner();
            RequestInterstitial();
            RequestRewarded();
        }

        #region Banner

        public void ShowBanner()
        {
            if (bannerView == null)
                RequestBanner();

            bannerView?.Show();
        }

        public void HideBanner()
        {
            bannerView?.Hide();
        }

        private void RequestBanner()
        {
#if UNITY_ANDROID
            string adUnitId = "ca-app-pub-3920627054471354/2452976708";
#elif UNITY_IOS
        string adUnitId = "ca-app-pub-3940256099942544/2934735716";
#else
        string adUnitId = "unexpected_platform";
#endif

            // Bước 1: Tạo AdSize và vị trí
            //AdSize adSize = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
            /*AdSize adSize = AdSize.Banner;
            AdPosition adPosition = AdPosition.Bottom;

            // Bước 2: Khởi tạo BannerView
            bannerView = new BannerView(adUnitId, adSize, adPosition);

            // (Tùy chọn) Gắn callback nếu cần
            bannerView.OnBannerAdLoaded += () => {
                Debug.Log("Banner ad loaded successfully");
            };

            bannerView.OnBannerAdLoadFailed += (LoadAdError error) => {
                Debug.LogError("Failed to load banner ad: " + error.GetMessage());
            };

            bannerView.OnAdPaid += (AdValue adValue) => {
                Debug.Log($"Ad Paid: {adValue.Value} micros");
            };

            // Bước 3: Load quảng cáo
            var adRequest = new AdRequest();
            bannerView.LoadAd(adRequest);*/
        }

        #endregion

        #region Interstitial
        private Action cachedCloseCallback;
        private Action<AdError> cachedFailCallback;
        public void ShowInterstitial(string location, Action interCallback)
        {
            if (interstitialAd != null && interstitialAd.CanShowAd())
            {
                // Gỡ các handler cũ nếu cần
                if (cachedCloseCallback != null)
                    interstitialAd.OnAdFullScreenContentClosed -= cachedCloseCallback;
                if (cachedFailCallback != null)
                    interstitialAd.OnAdFullScreenContentFailed -= cachedFailCallback;

                // Gán handler mới và lưu lại
                cachedCloseCallback = () =>
                {
                    Debug.Log("Interstitial closed.");
                    interCallback?.Invoke();
                    RequestInterstitial();
                };
                cachedFailCallback = (AdError error) =>
                {
                    Debug.LogWarning("Interstitial failed to show: " + error.GetMessage());
                    interCallback?.Invoke();
                    RequestInterstitial();
                };

                interstitialAd.OnAdFullScreenContentClosed += cachedCloseCallback;
                interstitialAd.OnAdFullScreenContentFailed += cachedFailCallback;

                // Show
                interstitialAd.Show();
            }
            else
            {
                Debug.LogWarning("Interstitial not loaded");
                interCallback?.Invoke();
            }
        }

        private void RequestInterstitial()
        {
#if UNITY_ANDROID
            //string adUnitId = "ca-app-pub-3940256099942544/1033173712"; debug
            string adUnitId = "ca-app-pub-3920627054471354/1140088557";
#elif UNITY_IOS
        string adUnitId = "ca-app-pub-3940256099942544/4411468910";
#else
        string adUnitId = "unexpected_platform";
#endif

            var adRequest = new AdRequest(); // Tùy bạn có thể thêm targeting options

            InterstitialAd.Load(adUnitId, adRequest, (ad, error) =>
            {
                if (error != null)
                {
                    Debug.LogError("Failed to load interstitial: " + error.GetMessage());
                    interstitialAd = null;
                    return;
                }

                interstitialAd = ad;
                Debug.Log("Interstitial loaded successfully");
            });
        }

        #endregion

        public void RequestRewarded()
        {
#if UNITY_ANDROID
            //string adUnitId = "ca-app-pub-3940256099942544/5224354917"; //for test
            string adUnitId = "ca-app-pub-3920627054471354/2092459606"; //for production
#elif UNITY_IOS
    string adUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
    string adUnitId = "unexpected_platform";
#endif

            // SDK mới: không dùng Builder nữa
            AdRequest request = new AdRequest();

            RewardedAd.Load(adUnitId, request, (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogError($"[AdMob] Rewarded ad failed to load: {error}");
                    IsRewardedAvailable = false;
                    return;
                }

                
                rewardedAd = ad;
                IsRewardedAvailable = true;
                Debug.Log($"[AdMob] Rewarded ad loaded successfully. {IsRewardedAvailable}");
                // Cài callback lifecycle (SDK mới không dùng event, mà dùng delegate trực tiếp)
                rewardedAd.OnAdFullScreenContentOpened += () =>
                {
                    Debug.Log("[AdMob] Rewarded ad opened.");
                };

                rewardedAd.OnAdFullScreenContentClosed += () =>
                {
                    Debug.Log("[AdMob] Rewarded ad closed.");
                    IsRewardedAvailable = false;
                    RequestRewarded(); // Load lại khi đã xem xong
                };

                rewardedAd.OnAdFullScreenContentFailed += (AdError adError) =>
                {
                    Debug.LogError($"[AdMob] Rewarded failed to show: {adError}");
                };

                rewardedAd.OnAdPaid += (AdValue adValue) =>
                {
                    Debug.Log($"[AdMob] Paid event: {adValue.Value} {adValue.CurrencyCode}");
                };
            });
        }

        public void ShowRewardVideo(string location, string buttonName, Action<bool> rewardedCallback,
            Action closeCallback = null, Action loadFailCallback = null)
        {
            if (rewardedAd != null && rewardedAd.CanShowAd())
            {
                rewardedAd.Show((Reward reward) =>
                {
                    Debug.Log($"User earned reward: {reward.Amount} {reward.Type} {location}");
                    rewardedCallback?.Invoke(true);
                });
                Debug.Log("Rewarded ad try to show");
                rewardedAd.OnAdFullScreenContentClosed += () =>
                {
                    Debug.Log($"User earned reward: {location}");
                    
                    closeCallback?.Invoke();
                };
            }
            else
            {
                Debug.Log("Rewarded ad not ready");
                IsRewardedAvailable = false;
                rewardedCallback?.Invoke(false);
                loadFailCallback?.Invoke();
            }
        }

    }
}
