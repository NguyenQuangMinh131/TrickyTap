#if HAS_APPSFLYER_SDK

using AppsFlyerSDK;
using SdkService.Runtime;
using System.Collections.Generic;

namespace SdkService.Components.Tracking
{
    public static class AppsFlyerEvent
    {
        public const string AF_INTER_SHOWED = "af_inter_showed";
        public const string AF_INTER_SUCCESSFULLY_LOADED = "af_inter_successfullyloaded";
        public const string AF_INTER_DISPLAYED = "af_inter_displayed";
               
        public const string AF_REWARDED_SHOWED = "af_reward_showed";
        public const string AF_REWARDED_SUCCESSFULLY_LOADED = "af_rewarded_successfullyloaded";
        public const string AF_REWARDED_DISPLAYED = "af_rewarded_displayed";
        public const string AF_REWARDED_COMPLETED = "af_rewarded_completed";
    }

    public static class AppsFlyerParameter
    {
        public const string AF_ADPLATFORM = "af_adplatform'";
        public const string AF_ADSOURCE = "af_adsource";
        public const string AF_ADUNIT_NAME = "af_adunit_name";
        public const string AF_ADFORMAT = "af_adformat";
        public const string AF_ADPLACEMENT = "af_adplacement";
        public const string AF_VALUE = "af_value";
        public const string AF_CURRENCY = "af_currency";
    }

    public class AppsFlyerTracking : ITrackingProvider
    {
        public void Initialize()
        {
            AppsFlyer.initSDK(SdkSetting.RuntimeAsset.AppsflyerSetting.DevKey, SdkSetting.RuntimeAsset.AppsflyerSetting.AppId);
            AppsFlyer.startSDK();
            AppsFlyerAdRevenue.start();
        }

        public void LogEvent(string eventName, Dictionary<string, string> parameters)
        {
            AppsFlyer.sendEvent(eventName, parameters);
        }
    }
}
#endif
