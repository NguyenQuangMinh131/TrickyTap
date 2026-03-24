using System;
using System.Collections;
using SdkService.Runtime;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
#if HAS_FACEBOOK_TRACKING
using SpaceShip.SDK;
#endif
using SpaceShip.Tracking;
using UnityEngine;
using Logger = SdkService.Components.Log.Logger;

namespace SdkService.Components.Tracking
{
    public class TrackingService : SingletonMonoDontDestroy<TrackingService>
    {
#if UNITY_EDITOR
        public bool IsValidTracking = false;
#else
        public bool IsValidTracking = true;
#endif

        private Dictionary<SdkType, ITrackingProvider> providers = new Dictionary<SdkType, ITrackingProvider>();

        public IEnumerator Init()
        {
#if RELEASE
            _isRelease = true;
#endif
#if HAS_FIREBASE_SDK
            FirebaseTracking firebase = new FirebaseTracking();
            firebase.Initialize();
            providers.Add(SdkType.Firebase, firebase);
            yield return new WaitForEndOfFrame();
#endif

#if HAS_APPSFLYER_SDK
            AppsFlyerTracking appsflyer = new AppsFlyerTracking();
            yield return new WaitUntil(() => FirebaseTracking.isReady);
            Debug.Log("Init Appsflyer");
            appsflyer.Initialize();
            providers.Add(SdkType.AppsFlyer, appsflyer);
            yield return new WaitForEndOfFrame();
#endif

#if HAS_FACEBOOK_TRACKING
            FacebookTracking fbTracking = new FacebookTracking();
            Debug.Log("Init facebook");
            fbTracking.Initialize();
            providers.Add(SdkType.Facebook, fbTracking);
            yield return new WaitForEndOfFrame();
#endif

#if HAS_ADJUST_SDK
            AdjustTracking adjust = new AdjustTracking();
            adjust.Initialize();
            providers.Add(SdkType.Adjust, adjust);
#endif
            yield return null;
        }

        public static void LogEventProxy(string eventName, Dictionary<string, string> parameters,
            SdkType sdkType = SdkType.All)
        {
            if (TrackingService.Instance != null)
            {
                TrackingService.Instance.LogEvent(eventName, parameters, sdkType);
            }
        }

        public static Action<SdkType> OnBeforeLog;
        private bool _isRelease;

        public void LogEvent(string eventName, Dictionary<string, string> parameters, SdkType sdkType = SdkType.All)
        {
            OnBeforeLog?.Invoke(sdkType);
#if HAS_FACEBOOK_TRACKING
            //send appflyer also send facebook event
            if ((sdkType & SdkType.AppsFlyer) != 0)
            {
                sdkType |= SdkType.Facebook;
            }
#endif
            foreach (var p in providers)
            {
                if (sdkType == SdkType.All || (sdkType & p.Key) > 0)
                {
                    #if TEST_FB
                    Debug.Log($"Log Event name: {eventName} {p.Key.ToString()}");
                    Debug.Log($"Log Event parameters: {string.Join(", ", parameters.Select(x => x.Key + " : " + x.Value).ToArray())}");
                    #endif
                    // p.Value.LogEvent((_isRelease ? "" : "dev_") + eventName,parameters);
                    p.Value.LogEvent(eventName, parameters);
                }
            }
        }

        #region Firebase Tracking Events

#if HAS_FIREBASE_SDK

        public void FirebaseTracking_ResourceChange(string currencyName, double value, string source, bool isAdd)
        {
            if (!providers.ContainsKey(SdkType.Firebase) || providers[SdkType.Firebase] == null)
            {
                Logger.LogError(GetType().Name, "No Firebase service installed!");
                return;
            }

            var dictionary = new Dictionary<string, string>
            {
                { Firebase.Analytics.FirebaseAnalytics.ParameterVirtualCurrencyName, currencyName },
                { Firebase.Analytics.FirebaseAnalytics.ParameterValue, value.ToString() },
                { Firebase.Analytics.FirebaseAnalytics.ParameterSource, source }
            };
            if (isAdd)
            {
                providers[SdkType.Firebase].LogEvent(Firebase.Analytics.FirebaseAnalytics.EventEarnVirtualCurrency,
                    dictionary);
            }
            else
            {
                providers[SdkType.Firebase].LogEvent(Firebase.Analytics.FirebaseAnalytics.EventSpendVirtualCurrency,
                    dictionary);
            }
        }

        public void FirebaseTracking_AdsCheck(string eventName, string placement, string errorMsg = null)
        {
            if (!providers.ContainsKey(SdkType.Firebase) || providers[SdkType.Firebase] == null)
            {
                Logger.LogError(GetType().Name, "No Firebase service installed!");
                return;
            }

            var dictionary = new Dictionary<string, string>
            {
                { FirebaseParameter.PLACEMENT, placement },
            };
            if (ITDTracking.Instance != null)
            {
                ITDTracking.Instance.CollectDataMap(dictionary);
            }

            if (!string.IsNullOrEmpty(errorMsg))
            {
                dictionary.Add(FirebaseParameter.ERRORMSG, errorMsg);
            }

            // providers[SdkType.Firebase].LogEvent(eventName, dictionary);
            LogEvent(eventName, dictionary, SdkType.Firebase);
        }

        public void FirebaseTracking_AdsImpression(string adPlatform, string adSource, string adUnitName,
            string adFormat, double revenue, string currency)
        {
            if (!providers.ContainsKey(SdkType.Firebase) || providers[SdkType.Firebase] == null)
            {
                Logger.LogError(GetType().Name, "No Firebase service installed!");
                return;
            }

            var dictionary = new Dictionary<string, string>
            {
                { Firebase.Analytics.FirebaseAnalytics.ParameterAdPlatform, adPlatform },
                { Firebase.Analytics.FirebaseAnalytics.ParameterAdSource, adSource },
                { Firebase.Analytics.FirebaseAnalytics.ParameterAdUnitName, adUnitName },
                { Firebase.Analytics.FirebaseAnalytics.ParameterAdFormat, adFormat },
                { "value_custom", revenue.ToString(CultureInfo.InvariantCulture) },
                { Firebase.Analytics.FirebaseAnalytics.ParameterCurrency, currency },
                { "placement", GameGlobalManager.RewardAdsPos }
            };
            LogEvent("ad_impression_imp", dictionary, SdkType.Firebase);
            // providers[SdkType.Firebase].LogEvent(Firebase.Analytics.FirebaseAnalytics.EventAdImpression, dictionary);
        }
        
        public void FirebaseTracking_AdsImpressionGotReward(string adPlatform, string adSource, string adUnitName,
            string adFormat, double revenue, string currency)
        {
            if (!providers.ContainsKey(SdkType.Firebase) || providers[SdkType.Firebase] == null)
            {
                Logger.LogError(GetType().Name, "No Firebase service installed!");
                return;
            }

            var dictionary = new Dictionary<string, string>
            {
                { Firebase.Analytics.FirebaseAnalytics.ParameterAdPlatform, adPlatform },
                { Firebase.Analytics.FirebaseAnalytics.ParameterAdSource, adSource },
                { Firebase.Analytics.FirebaseAnalytics.ParameterAdUnitName, adUnitName },
                { Firebase.Analytics.FirebaseAnalytics.ParameterAdFormat, adFormat },
                { Firebase.Analytics.FirebaseAnalytics.ParameterValue, revenue.ToString(CultureInfo.InvariantCulture) },
                { Firebase.Analytics.FirebaseAnalytics.ParameterCurrency, currency },
                { "placement", GameGlobalManager.RewardAdsPos }
            };
            LogEvent(Firebase.Analytics.FirebaseAnalytics.EventAdImpression, dictionary, SdkType.Firebase);
            // providers[SdkType.Firebase].LogEvent(Firebase.Analytics.FirebaseAnalytics.EventAdImpression, dictionary);
        }

#endif

        #endregion Firebase Tracking Events

        #region AppsFlyer Tracking Events

#if HAS_APPSFLYER_SDK

        public void AppsFlyerTracking_InterShowed()
        {
            if (!providers.ContainsKey(SdkType.AppsFlyer) || providers[SdkType.AppsFlyer] == null)
            {
                Logger.LogError(GetType().Name, "No AppsFlyer service installed!");
                return;
            }

            providers[SdkType.AppsFlyer].LogEvent(AppsFlyerEvent.AF_INTER_SHOWED, new Dictionary<string, string>());
        }

        public void AppsFlyerTracking_InterSuccessfullyLoaded()
        {
            if (!providers.ContainsKey(SdkType.AppsFlyer) || providers[SdkType.AppsFlyer] == null)
            {
                Logger.LogError(GetType().Name, "No AppsFlyer service installed!");
                return;
            }

            providers[SdkType.AppsFlyer]
                .LogEvent(AppsFlyerEvent.AF_INTER_SUCCESSFULLY_LOADED, new Dictionary<string, string>());
        }

        public void AppsFlyerTracking_InterDisplayed()
        {
            if (!providers.ContainsKey(SdkType.AppsFlyer) || providers[SdkType.AppsFlyer] == null)
            {
                Logger.LogError(GetType().Name, "No AppsFlyer service installed!");
                return;
            }

            providers[SdkType.AppsFlyer].LogEvent(AppsFlyerEvent.AF_INTER_DISPLAYED, new Dictionary<string, string>());
        }

        public void AppsFlyerTracking_RewardedShowed()
        {
            if (!providers.ContainsKey(SdkType.AppsFlyer) || providers[SdkType.AppsFlyer] == null)
            {
                Logger.LogError(GetType().Name, "No AppsFlyer service installed!");
                return;
            }
            //providers[SdkType.AppsFlyer].LogEvent(AppsFlyerEvent.AF_REWARDED_SHOWED, new Dictionary<string, string>());
        }

        public void AppsFlyerTracking_RewardedSuccessfullyLoaded()
        {
            if (!providers.ContainsKey(SdkType.AppsFlyer) || providers[SdkType.AppsFlyer] == null)
            {
                Logger.LogError(GetType().Name, "No AppsFlyer service installed!");
                return;
            }
            // providers[SdkType.AppsFlyer].LogEvent(AppsFlyerEvent.AF_REWARDED_SUCCESSFULLY_LOADED, new Dictionary<string, string>());
        }

        public void AppsFlyerTracking_RewardedDisplayed()
        {
            if (!providers.ContainsKey(SdkType.AppsFlyer) || providers[SdkType.AppsFlyer] == null)
            {
                Logger.LogError(GetType().Name, "No AppsFlyer service installed!");
                return;
            }
            // providers[SdkType.AppsFlyer].LogEvent(AppsFlyerEvent.AF_REWARDED_DISPLAYED, new Dictionary<string, string>());
        }

        public void AppsFlyerTracking_RewardedComplete()
        {
            if (!providers.ContainsKey(SdkType.AppsFlyer) || providers[SdkType.AppsFlyer] == null)
            {
                Logger.LogError(GetType().Name, "No AppsFlyer service installed!");
                return;
            }
            // providers[SdkType.AppsFlyer].LogEvent(AppsFlyerEvent.AF_REWARDED_COMPLETED, new Dictionary<string, string>());
        }

        public void AppsFlyerTracking_AdsRevenue(string adPlatform, string adSource, string adUnitName, string adFormat,
            double revenue, string currency,
            AppsFlyerSDK.AppsFlyerAdRevenueMediationNetworkType type)
        {
            if (!providers.ContainsKey(SdkType.AppsFlyer) || providers[SdkType.AppsFlyer] == null)
            {
                Logger.LogError(GetType().Name, "No AppsFlyer service installed!");
                return;
            }
        }
        
        public void AppsFlyerTracking_AdsRevenueGotReward(string adPlatform, string adSource, string adUnitName, string adFormat,
            double revenue, string currency,
            AppsFlyerSDK.AppsFlyerAdRevenueMediationNetworkType type)
        {
            if (!providers.ContainsKey(SdkType.AppsFlyer) || providers[SdkType.AppsFlyer] == null)
            {
                Logger.LogError(GetType().Name, "No AppsFlyer service installed!");
                return;
            }
        }

#endif

        #endregion AppsFlyer Tracking Events
    }
}