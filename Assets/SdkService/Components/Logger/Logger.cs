using SdkService.Runtime;
using UnityEngine;

namespace SdkService.Components.Log
{
    public static class Logger
    {
        public static void Log(string tag, string message)
        {
            if (SdkSetting.RuntimeAsset.EnableSDKLog)
            {
                Debug.Log($"SDKService[{tag}]: {message}");
            }
        }

        public static void LogWarning(string tag, string message)
        {
            if (SdkSetting.RuntimeAsset.EnableSDKLog)
            {
                Debug.LogWarning($"SDKService[{tag}]: {message}");
            }
        }

        public static void LogError(string tag, string message)
        {
            if (SdkSetting.RuntimeAsset.EnableSDKLog)
            {
                Debug.LogError($"SDKService[{tag}]: {message}");
            }
        }
    }
}