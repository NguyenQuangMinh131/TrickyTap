using System;

namespace SdkService.Components
{
    public interface IAdsProvider
    {
        public void InitAds();

        public void ShowRewardVideo(string location, string buttonName, Action<bool> rewardedCallback,
            Action closeCallback = null, Action loadFailCallback = null);

        public void ShowInterstitial(string location, Action interCallback);

        public void ShowBanner();

        public void HideBanner();
        bool IsRewardedAvailable { get; set; }
    }
}