#if UNITY_EDITOR
using SdkService.Runtime;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace SdkService.Editor
{
    public class SdkServiceEditor
    {
        #region SDK DEFINES

        private const string HAS_ADJUST_SDK = "HAS_ADJUST_SDK";
        private const string HAS_FIREBASE_SDK = "HAS_FIREBASE_SDK";
        private const string HAS_APPSFLYER_SDK = "HAS_APPSFLYER_SDK";
        private const string HAS_APPLOVIN_MAX = "HAS_APPLOVIN_SDK";
        private const string HAS_IRONSOURCE = "HAS_IRONSOURCE";
        private const string HAS_FACEBOOK_SDK = "HAS_FACEBOOK_SDK";
        private const string HAS_GOOGLE_SDK = "HAS_GOOGLE_SDK";
        private const string HAS_APPPLE_CENTER_SDK = "HAS_APPPLE_CENTER_SDK";

        #endregion SDK DEFINES

        private static ListRequest listPackageRequests;
        private static string processorDefinitions = string.Empty;

        public delegate void SdksReloadedDel(SdkCollection collection);

        public static SdksReloadedDel OnSdksReloaded;

        private static BuildTargetGroup ProcessorTargetGrp
        {
            get
            {
#if UNITY_ANDROID
                return BuildTargetGroup.Android;
#elif UNITY_IOS
                return BuildTargetGroup.iOS;
#else
                return BuildTargetGroup.Standalone;
#endif
            }
        }

        static SdkServiceEditor()
        {
            EditorApplication.delayCall += Initialize;
        }

        public static void Initialize()
        {
            if (ProcessorTargetGrp == BuildTargetGroup.Standalone)
            {
                Debug.LogError("Please change target platform to Android or iOS");
                return;
            }

            processorDefinitions = PlayerSettings.GetScriptingDefineSymbolsForGroup(ProcessorTargetGrp);
            listPackageRequests = Client.List();
            SdkCollection sdks = ReloadSdks(true);
            SdkInfoRuntime.CreateOrUpdate(sdks);
        }

        public static SdkCollection ReloadSdks(bool forceReload)
        {
            SdkCollection sdks = null;
            if (forceReload)
            {
                sdks = GetAllSdks();
            }
            else
            {
                sdks = SdkInfoRuntime.RuntimeInfo.Sdks;
            }
            bool defineScriptingSymbols = Runtime.SdkService.CanDefineScriptingSymbols();
            string oldDefinitions = processorDefinitions;
            foreach (SdkInfo sdk in sdks)
            {
                if (forceReload)
                {
                    sdk.IsInstalled = IsSdkInstalled(sdk);
                }

                if (defineScriptingSymbols)
                {
                    SetPreprocessorDefinitions((SdkType)sdk.ID, sdk.IsInstalled);
                }
            }

            if (defineScriptingSymbols
            && oldDefinitions != processorDefinitions)
            {
                ApplyPreprocessorDefinitions();
            }

            //OnSdksReloaded?.Invoke(sdks);

            return sdks;
        }

        public static void SetPreprocessorDefinitions(SdkType sdk, bool installed)
        {
            string define = string.Empty;
            switch (sdk)
            {
                case SdkType.Adjust:
                    define = HAS_ADJUST_SDK;
                    break;
                case SdkType.Firebase:
                    define = HAS_FIREBASE_SDK;
                    break;
                case SdkType.AppsFlyer:
                    define = HAS_APPSFLYER_SDK;
                    break;
                case SdkType.Applovin:
                    define = HAS_APPLOVIN_MAX;
                    break;
                case SdkType.IronSource:
                    define = HAS_IRONSOURCE;
                    break;
                case SdkType.Facebook:
                    define = HAS_FACEBOOK_SDK;
                    break;
                case SdkType.Google:
                    define = HAS_GOOGLE_SDK;
                    break;
                case SdkType.AppleCenter:
                    define = HAS_APPPLE_CENTER_SDK;
                    break;
            }

            if (installed)
            {
                if (!processorDefinitions.Contains(define))
                {
                    processorDefinitions += $";{define}";
                }
            }
            else
            {
                if (processorDefinitions.Contains(define))
                {
                    processorDefinitions = processorDefinitions.Replace($"{define}", "");
                }
            }
        }

        private static void ApplyPreprocessorDefinitions()
        {
            PlayerSettings.SetScriptingDefineSymbolsForGroup(ProcessorTargetGrp, processorDefinitions);
        }

        public static bool IsSdkInstalled(SdkInfo sdkInfo)
        {
            bool isInstalled = false;

            // check for sdk asset path
            if (!string.IsNullOrEmpty(sdkInfo.AssetPath))
            {
                string fullAssetPath = $"{Application.dataPath}/{sdkInfo.AssetPath}";
                if (Directory.Exists(fullAssetPath))
                {
                    // check for additional required directories (ONLY WHEN INSTALLING VIA ASSETS)
                    if ((sdkInfo.DependencyDirectories != null && sdkInfo.DependencyDirectories.Length > 0) || 
                        (sdkInfo.DependencyFiles != null && sdkInfo.DependencyFiles.Length > 0))
                    {
                        bool foundAllDependencies = true;

                        if (sdkInfo.DependencyDirectories != null && sdkInfo.DependencyDirectories.Length > 0)
                        {
                            foreach (string reqDir in sdkInfo.DependencyDirectories)
                            {
                                string assetPath = $"{Application.dataPath}/{reqDir}";
                                if (!Directory.Exists(assetPath))
                                {
                                    foundAllDependencies = false;
                                }
                            }
                        }

                        if (foundAllDependencies && sdkInfo.DependencyFiles != null && sdkInfo.DependencyFiles.Length > 0)
                        {
                            foreach (string reqFile in sdkInfo.DependencyFiles)
                            {
                                string assetPath = $"{Application.dataPath}/{reqFile}";
                                if (!File.Exists(assetPath))
                                {
                                    foundAllDependencies = false;
                                }
                            }
                        }

                        if (foundAllDependencies)
                        {
                            isInstalled = true;
                        }
                    }
                    else
                    {
                        isInstalled = true;
                    }
                }
            }

            return isInstalled;
        }

        public static SdkCollection GetAllSdks()
        {
            TextAsset sdksJson = Resources.Load<TextAsset>("SdkService/Sdks");
            if (sdksJson == null)
            {
                Debug.LogWarning("Failed to query for SDKs, sdks JSON is missing! Try restarting Unity");
                return null;
            }

            string json = sdksJson.text;
            if (string.IsNullOrEmpty(json))
            {
                Debug.LogError("Failed to query for SDKs, supported Sdks list is empty!");
                return null;
            }

            SdkCollection collection = JsonUtility.FromJson<SdkCollection>(json);
            return collection;
        }
    }
}
#endif