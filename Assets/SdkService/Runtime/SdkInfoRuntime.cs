using UnityEngine;
using System;
using System.Linq;

#if UNITY_EDITOR

using UnityEditor;

#endif

namespace SdkService.Runtime
{
    [Serializable]
    public class SdkInfoRuntime : ScriptableObject
    {
        private const string resPath = "Assets/SdkService/Resources/SdkService";
        private const string assetPath = "SdkRuntimeInfos.asset";

        private static SdkInfoRuntime runtimeAsset;

        public static SdkInfoRuntime RuntimeInfo
        {
            get
            {
                if (runtimeAsset == null)
                {
                    var asset = Resources.Load<SdkInfoRuntime>("SdkService/" + assetPath.Replace(".asset", ""));
                    if (asset == null)
                    {
                        Debug.LogWarning("SDK Service: Failed to retrieve runtime SDKs. Resource is missing!");
                        return null;
                    }

                    runtimeAsset = asset;
                }

                return runtimeAsset;
            }
        }

        [SerializeField] public bool defineScriptingSymbols = true;
        [SerializeField] public SdkCollection Sdks;
#if UNITY_EDITOR
        public static void UpdateSdkInfo(SdkInfo info)
        {
            if (runtimeAsset != null)
            {
                int index = runtimeAsset.Sdks.Sdks.ToList().FindIndex(x => x.ID == info.ID);
                if (index >= 0)
                {
                    runtimeAsset.Sdks[index] = info;
                }

                EditorUtility.SetDirty(runtimeAsset);
            }
        }


        
        public static void CreateOrUpdate(SdkCollection sdkCollection)
        {
            string path = resPath + "/" + assetPath;

            runtimeAsset = AssetDatabase.LoadAssetAtPath<SdkInfoRuntime>(path);

            if (runtimeAsset == null)
            {
                // create new instance
                runtimeAsset = ScriptableObject.CreateInstance<SdkInfoRuntime>();
                if (!System.IO.Directory.Exists(resPath))
                {
                    System.IO.Directory.CreateDirectory(resPath);
                }
                AssetDatabase.CreateAsset(runtimeAsset, path);
                Debug.Log("SDK Service: Created runtime SDKs resource.");
            }

            var sdks = new SdkCollection(sdkCollection.Sdks.Length);
            for (int i = 0; i < sdkCollection.Sdks.Length; i++)
            {
                if (sdkCollection.Sdks[i].IsInstalled)
                {
                    var installedVersion = runtimeAsset.Sdks[i].InstalledVersion;
                    sdks[i] = sdkCollection.Sdks[i];
                    sdks[i].InstalledVersion = installedVersion;
                }
                else
                {
                    sdks[i] = sdkCollection.Sdks[i];
                }
            }
            runtimeAsset.Sdks = sdks;
            EditorUtility.SetDirty(runtimeAsset);
            AssetDatabase.SaveAssets();
        }

#endif
    }
}