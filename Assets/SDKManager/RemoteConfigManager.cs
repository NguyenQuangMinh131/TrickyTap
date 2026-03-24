using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using SpaceShip.Core;
using LoogLib.Utils;
using UnityEngine.SceneManagement;
using System.Globalization;

#if HAS_FIREBASE_SDK
using Firebase.Crashlytics;
using Firebase.Extensions;
using Firebase.RemoteConfig;
using SdkService.Components.Tracking;
#endif

public class RemoteConfigManager : SingletonMono<RemoteConfigManager> { 

    public static string REMOTE_CONFIG_VARIABLE = "enable_remote_config";
    //public static string REMOTE_CONFIG_HP_MULTIPLE = "hp_multiple";
    public static string REMOTE_CONFIG_ADS = "test_ads";
    public static string REMOTE_CONFIG_VER = "remote_config_version";
    public bool fetchCompleted;
#if HAS_FIREBASE_SDK
    public Firebase.FirebaseApp app = null;

    void Start()
    {
        StartCoroutine(InitFireBaseCouroutine());
        
    }

    private IEnumerator InitFireBaseCouroutine()
    {
        yield return new WaitUntil(() => FirebaseTracking.isReady);
        InitializeFirebaseAndStartGame();
    }

    private void InitializeFirebaseAndStartGame()
    {
        // Create and hold a reference to your FirebaseApp,
        app = Firebase.FirebaseApp.DefaultInstance;
        SetRemoteConfigDefaults();
    }

    private void SetRemoteConfigDefaults()
    {
        var defaults = new System.Collections.Generic.Dictionary<string, object>();
        defaults.Add(REMOTE_CONFIG_VARIABLE, false);
        defaults.Add(REMOTE_CONFIG_ADS, false);
        defaults.Add(REMOTE_CONFIG_VER, -1);
        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        remoteConfig.SetDefaultsAsync(defaults).ContinueWithOnMainThread(
           previousTask =>
           {
               FetchRemoteConfig(InitializeCommonDataAndStartGame);
           }
        );
    }

    private void InitializeCommonDataAndStartGame()
    {
        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        var enable = remoteConfig.GetValue(REMOTE_CONFIG_VARIABLE).StringValue;
        var enableTestAds = remoteConfig.GetValue(REMOTE_CONFIG_ADS).StringValue;
        var remoteConfigVer = int.Parse(remoteConfig.GetValue(REMOTE_CONFIG_VER).StringValue);
        var remoteConfigSave = GameDatabase.Instance.dataPlayer.Value.RemoteConfig;
        if (remoteConfigSave.RemoteConfigInited && remoteConfigVer <= remoteConfigSave.RemoteConfigVersion) return;
        remoteConfigSave.RemoteConfigVersion = remoteConfigVer;
        remoteConfigSave.ABTestEnabled = enable == "true";
        //remoteConfigSave.ABTestHpMul = float.Parse(hpMultiple, CultureInfo.InvariantCulture);
        remoteConfigSave.testAds = enableTestAds == "true";
        remoteConfigSave.RemoteConfigInited = true;
        //ShowBanner();
    }

    public void FetchRemoteConfig(System.Action onFetchAndActivateSuccessful)
    {
        if (app == null)
        {
            Debug.LogError($"Do not use Firebase until it is properly initialized by calling {nameof(InitializeFirebaseAndStartGame)}.");
            return;
        }

        Debug.Log("Fetching data...");
        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        remoteConfig.FetchAsync(System.TimeSpan.Zero).ContinueWithOnMainThread(
           previousTask =>
           {
               if (!previousTask.IsCompleted)
               {
                   Debug.LogError($"{nameof(remoteConfig.FetchAsync)} incomplete: Status '{previousTask.Status}'");
               }
               ActivateRetrievedRemoteConfigValues(onFetchAndActivateSuccessful);
           });
    }

    private void ActivateRetrievedRemoteConfigValues(System.Action onFetchAndActivateSuccessful)
    {
        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        var info = remoteConfig.Info;
        if (info.LastFetchStatus == LastFetchStatus.Success)
        {
            remoteConfig.ActivateAsync().ContinueWithOnMainThread(
               previousTask =>
               {
                   Debug.Log($"Remote data loaded and ready (last fetch time {info.FetchTime}).");
                   fetchCompleted = true;
                   onFetchAndActivateSuccessful();
               });
        }
    }

    private void ShowBanner()
    {
        var remoteConfigSave = GameDatabase.Instance.dataPlayer.Value.RemoteConfig;
        if (remoteConfigSave.RemoteConfigInited && remoteConfigSave.ABTestEnabled && remoteConfigSave.testAds && !GameGlobalManager.isNoAds)
        {
            GameGlobalManager.ShowBanner();
        }
    }
    
#else
    void Start()
    {
       fetchCompleted = true;
    }
#endif
}

[Serializable]
public class RemoteConfigSave
{
    public bool RemoteConfigInited;
    public bool ABTestEnabled;
    public float ABTestHpMul;
    public bool testAds;
    public int RemoteConfigVersion;
}
