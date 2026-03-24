#if HAS_ADJUST_SDK

using com.adjust.sdk;
using SdkService.Runtime;
using System;
using System.Collections.Generic;

namespace SdkService.Components.Tracking
{
    public class AdjustTracking : ITrackingProvider
    {
        public SdkType SdkType()
        {
            return Runtime.SdkType.Adjust;
        }

        public void Initialize()
        {
            AdjustConfig adjustConfig = new AdjustConfig(
                SdkSetting.RuntimeAsset.AdjustSetting.AppToken,
                (AdjustEnvironment)SdkSetting.RuntimeAsset.AdjustSetting.Enviroment);
            Adjust.start(adjustConfig);
        }

        public void LogEvent(string eventName, Dictionary<string, string> parameters)
        {
            
        }
    }
}
#endif
