using UnityEditor;

namespace SdkService.Editor
{
    [InitializeOnLoad]
    public class PackageRegister : AssetPostprocessor
    {
        static PackageRegister()
        {
            AssetDatabase.importPackageCompleted += OnImportPackageCompleted;
        }

        public static void OnPostprocessAllAssets(
            string[] importedAssets
            , string[] deleted
            , string[] movedAssets
            , string[] movedFrom)
        {
        }

        private static void OnImportPackageCompleted(string packagename)
        {
            SdkImporter.ImportSDKCompleted();
        }
    }
}