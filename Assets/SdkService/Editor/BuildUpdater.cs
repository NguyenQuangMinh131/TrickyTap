using SdkService.Runtime;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SdkService.Editor
{
    /*public class BuildUpdater : IPreprocessBuildWithReport
    {
        public int callbackOrder { get; }

        public void OnPreprocessBuild(BuildReport report)
        {
            Debug.LogWarning("Reloading sdks...");
            SdkServiceEditor.ReloadSdks(true);
            Debug.LogWarning("Reloading sdks completed");

            SdkCollection availableSDKs = SdkServiceEditor.GetAllSdks();
            Debug.LogFormat("Found {0} available sdks", availableSDKs.Length);

            foreach (SdkInfo sdK in availableSDKs)
            {
                SdkType id = (SdkType)sdK.ID;
                sdK.IsInstalled = SdkServiceEditor.IsSdkInstalled(sdK);

                if (sdK.IsInstalled)
                {
                    Debug.LogFormat("Sdk found: {0}", id.ToString());
                }
            }

            //SdkInfoRuntime.CreateOrUpdate(availableSDKs);
            Debug.LogFormat("Listing available sdks completed");
        }
    }*/
}