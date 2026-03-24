#if HAS_FIREBASE_SDK

using System;
using Firebase;
using Firebase.Analytics;
using Firebase.Extensions;
using SdkService.Components.Log;
using SdkService.Runtime;
using System.Collections.Generic;
using System.Linq;
using Firebase.Crashlytics;
using Firebase.RemoteConfig;

namespace SdkService.Components.Tracking
{
    public static class FirebaseEvent
    {
        public const string AD_INTER_LOAD = "ad_inter_load";
        public const string AD_INTER_FAIL = "ad_inter_fail";
        public const string AD_INTER_SHOW = "ad_inter_show";
        public const string AD_INTER_CLICK = "ad_inter_click";
        public const string AD_INTER_COMPELETE = "ad_inter_complete";

        
        public const string AD_REWARD_OFFER = "ad_reward_offer";
        public const string AD_REWARD_FAIL = "ad_reward_fail";
        public const string AD_REWARD_SHOW = "ad_reward_show";
        public const string AD_REWARD_CLICK = "ad_reward_click";
        public const string AD_REWARD_COMPLETE = "ad_reward_complete";
    }

    public static class FirebaseParameter
    {
        public const string PLACEMENT = "placement";
        public const string ERRORMSG = "errormsg";
    }

    class FirebaseTrackingData
    {
        public string eventName;
        public Parameter[] args;

        public FirebaseTrackingData(string eventName, Parameter[] args)
        {
            this.eventName = eventName;
            this.args = args;
        }

        public void LogEvent()
        {
            FirebaseAnalytics.LogEvent(this.eventName, this.args);
        }
    }

    public class FirebaseTracking : ITrackingProvider
    {
        public static Action OnFirebaseInitSuccess;
        List<FirebaseTrackingData> listEventCache = new List<FirebaseTrackingData>();

        public static bool isReady = false;

        #region Interface functions

        public void Initialize()
        {
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
                var dependencyStatus = task.Result;
                if (dependencyStatus == DependencyStatus.Available)
                {
                    Logger.Log(GetType().Name, "Firebase Analytics initialized");
                    Firebase.FirebaseApp app = Firebase.FirebaseApp.DefaultInstance;
                    Logger.Log(GetType().Name, "ProjectId: " + app.Options.ProjectId);
                    FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                    isReady = true;
                    //Crashlytics.ReportUncaughtExceptionsAsFatal = true;
                    PushEventCachedToServer();
                    OnFirebaseInitSuccess?.Invoke();
                }
                else
                {
                    Logger.LogError(GetType().Name, "Could not resolve all Firebase dependencies: " + dependencyStatus);
                }
            });
        }

        public void LogEvent(string eventName, Dictionary<string, string> parameters)
        {
            var variant = FirebaseRemoteConfig.DefaultInstance.GetValue("test_ads").StringValue;
            parameters["TEST_ADS"] = variant;
            if (isReady && TrackingService.Instance.IsValidTracking)
            {
                var eventParameter = new Parameter[parameters.Count];
                for (int i = 0; i < parameters.Count; i++)
                {
                    eventParameter[i] = new Parameter(parameters.ElementAt(i).Key, parameters.ElementAt(i).Value);
                }
                FirebaseAnalytics.LogEvent(eventName, eventParameter);
            }
            else
            {
                var eventParameter = new Parameter[parameters.Count];
                for (int i = 0; i < parameters.Count; i++)
                {
                    eventParameter[i] = new Parameter(parameters.ElementAt(i).Key, parameters.ElementAt(i).Value);
                }
                listEventCache.Add(new FirebaseTrackingData(eventName, eventParameter));
            }
        }
        #endregion Interface functions

        public void PushEventCachedToServer()
        {
            if (listEventCache.Count > 0)
            {
                foreach (var e in listEventCache)
                {
                    e.LogEvent();
                }
            }
        }
    }
}
#endif
