using System;
using System.Collections;
using SdkService.Components.Tracking;
using UnityEngine;
#if HAS_FIREBASE_SDK
using Firebase.Analytics;
using Firebase;
using Firebase.Crashlytics;
using SpaceShip.Tracking;
#endif


public class MyFirebaseManager : MonoBehaviour
{
    #region Propeties

    private static MyFirebaseManager _instance;
    public static MyFirebaseManager Instance => _instance;

    public static bool FetchDataSuccess;
    private int indexFecth = 0;

    public bool inited = false;
    #endregion


    #region Methods

    private void Awake()
    {
        if (!_instance)
        {
            _instance = this;
            DontDestroyOnLoad(_instance);
        }
    }
    public static void SetFirebaseProperty(string name, string value)
    {
#if HAS_FIREBASE_SDK
        // try
        // {
            if (TrackingService.Instance!=null && FirebaseTracking.isReady)
            {
#if TEST_FB
            Debug.Log($"SetFirebaseProperty {name} : {value}");
#endif

                if (ITDTracking.Instance != null)
                {
                    ITDTracking.Instance.EnqueueSetProp(name, value);
                }
                else
                {
                    FirebaseAnalytics.SetUserProperty(name, value);
                }
            }
#endif
        // }
        // catch (Exception e)
        // {
        //     Debug.LogError("Something wrong when set firebase property: " + e.Message);
        // }
    }

    /*public IEnumerator FirebaseInit()
    {
#if HAS_FIREBASE_SDK
        Debug.Log("Firebase Manager FirebaseInit 1");
        yield return FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            Debug.Log("Firebase Manager FirebaseInit 2");
            var dependencyStatus = task.Result;
            if (dependencyStatus == Firebase.DependencyStatus.Available)
            {
                Firebase.FirebaseApp.LogLevel = Firebase.LogLevel.Debug;
                //ensure firebase crashlytic init
                 var app = Firebase.FirebaseApp.DefaultInstance;
                Debug.Log("Firebase Manager FirebaseInit 3");
                // FetchDataAsync();
                // FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                // FirebaseAnalytics.SetSessionTimeoutDuration(new System.TimeSpan(0, 30, 0));
                inited = true;
                // Crashlytics.ReportUncaughtExceptionsAsFatal = false;
                // Crashlytics.IsCrashlyticsCollectionEnabled = true;
            }
            else
            {
                inited = false;
                Debug.Log($"Firebase Manager FirebaseInit Firebase Unity SDK is not safe to use here:{dependencyStatus}");
                // Firebase Unity SDK is not safe to use here.
            }
        });
        #else
        yield return new WaitForEndOfFrame();
        #endif
    }*/


    #endregion


}
