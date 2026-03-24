using System;
using UnityEditor;
using UnityEngine;

namespace SdkService.Runtime
{
    [Serializable]
    public class SdkSetting : ScriptableObject
    {
        private const string resPath = "Assets/SdkService/Resources/SdkService";
        private const string assetPath = "SdkSettings.asset";

        private static SdkSetting runtimeAsset;

        public bool EnableSDKLog;
        public AdjustSetting AdjustSetting;
        public AppsflyerSetting AppsflyerSetting;
        public ApplovinMaxSetting ApplovinMaxSetting;
        public IronSourceSetting IronSourceSetting;
        public FacebookSetting FacebookSetting;
        public GoogleSetting GoogleSetting;
        public static SdkSetting RuntimeAsset
        {
            get
            {
                if (runtimeAsset == null)
                {
                    runtimeAsset = Resources.Load<SdkSetting>("SdkService/" + assetPath.Replace(".asset", ""));
                    if (runtimeAsset == null)
                    {
#if UNITY_EDITOR
                        runtimeAsset = ScriptableObject.CreateInstance<SdkSetting>();
                        string path = resPath + "/" + assetPath;
                        AssetDatabase.CreateAsset(runtimeAsset, path);
#endif
                    }
                }

                return runtimeAsset;
            }
        }
    }

    [Serializable]
    public class AdjustSetting
    {
        public string AppToken;
        public AdjustEnviroment Enviroment;

        [Serializable]
        public enum AdjustEnviroment
        {
            Sandbox,
            Production
        }
    }

    [Serializable]
    public class AppsflyerSetting
    {
        public string DevKey;
        public string AppId;
    }

    [Serializable]
    public class ApplovinMaxSetting
    {
        public string ApplovinSDKKey;
        public string BannerAdId;
        public string InterstitialAdId;
        public string RewardAdId;
        public string OpenAppAdId;

        public BannerPosition BannerPos;

        [Serializable]
        public enum BannerPosition
        {
            TopLeft,
            TopCenter,
            TopRight,
            Centered,
            CenterLeft,
            CenterRight,
            BottomLeft,
            BottomCenter,
            BottomRight
        }
    }

    [Serializable]
    public class IronSourceSetting
    {
        public string AppKey;
        public bool SetConsent;
    }

    [Serializable]
    public class FacebookSetting
    {
        public string FacebookAppName;
        public string FacebookAppId;
        public string ClientToken;
    }

    [Serializable]
    public class GoogleSetting
    {
        public string ClientID;
    }
}