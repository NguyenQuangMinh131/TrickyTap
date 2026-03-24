using SdkService.Runtime;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace SdkService.Editor
{
    public class SdkImporter
    {
        private const string SERVER_URL = "http://localhost:80/";
        private const string DOWNLOADS_FOLDER = "Assets/DownloadedSDK/";
        private const string DOWNLOADS_TEMP = "SDKDownloadTemp/";

        private const string USER_AGENT =
            "Mozilla/5.0 (Windows NT 6.3; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/37.0.2049.0 Safari/537.36";

        private const int ZIP_LEAD_BYTES = 0x04034b50;

        private static readonly CustomWebClient customWebClient = new CustomWebClient(USER_AGENT);

        [Serializable]
        public class SdkWithVersionsList
        {
            public List<SDK> sdks;
        }

        [Serializable]
        public class SDK
        {
            public int id;
            public string name;
            public string downloadURL;
            public string dependencyName;
            public string downloadDependency;
            public List<string> versions;
        }

        public static List<SDK> SdksWithVersions { get; private set; }
        public static bool IsLoading { get; private set; }

        public static async void LoadAvailableSdksListWithVersions()
        {
            IsLoading = true;
            var sdksResponse = await LoadContent($"{SERVER_URL}/sdks-version.json");
            IsLoading = false;

            if (string.IsNullOrEmpty(sdksResponse))
            {
                Debug.LogError($"server response is empty");
                return;
            }

            var sdkListWithVersions = JsonUtility.FromJson<SdkWithVersionsList>(sdksResponse);
            SdksWithVersions = sdkListWithVersions.sdks;
        }

        private static string GetExtension(string filePath)
        {
            byte[] bytes = new byte[4];
            using (FileStream stream = File.OpenRead(filePath))
            {
                stream.Read(bytes, 0, 4);
                switch (BitConverter.ToInt32(bytes, 0))
                {
                    case ZIP_LEAD_BYTES:
                        return "zip";

                    default:
                        return "unitypackage";
                }
            }
        }

        public static void DonwloadSDK(SDK sdk, string version)
        {
            if (sdk != null)
            {
                EditorPrefs.SetInt("sdkImport", sdk.id);
                EditorPrefs.SetString("versionImport", version);
                string url = string.Format(sdk.downloadURL, version, version);
                var tmpFolder = Directory.CreateDirectory(DOWNLOADS_TEMP);
                var fileName = string.IsNullOrEmpty(version) ? $"{(SdkType)sdk.id}" : $"{(SdkType)sdk.id}-{version}";

                if (!string.IsNullOrEmpty(sdk.downloadDependency))
                {
                    EditorPrefs.SetString("dependency", sdk.downloadDependency);
                    EditorPrefs.SetString("dependencyName", sdk.dependencyName);
                }

                DownloadAndImport(url, fileName);
            }
        }

        private static void DownloadDependency()
        {
            string dependencyUrl = EditorPrefs.GetString("dependency");
            string dependencyName = EditorPrefs.GetString("dependencyName");

            var tmpChars = dependencyUrl.Split("/");
            var dependencyFileName = tmpChars[tmpChars.Length - 1];
            if (!string.IsNullOrEmpty(dependencyName))
            {
                dependencyFileName = $"{dependencyName}_{dependencyFileName}";
            }
            EditorPrefs.DeleteKey("dependency");
            EditorPrefs.DeleteKey("dependencyName");
            DownloadAndImport(dependencyUrl, dependencyFileName, dependencyName);
        }

        private static void DownloadAndImport(string url, string fileName, string contain = null)
        {
            customWebClient.DownloadFile(url, fileName);
            var fileExtension = GetExtension(fileName);
            string downloadedFilePath = $"{DOWNLOADS_TEMP}{fileName}.{fileExtension}";
            File.Move(fileName, downloadedFilePath);

            if (!Directory.Exists(DOWNLOADS_FOLDER))
            {
                Directory.CreateDirectory(DOWNLOADS_FOLDER);
            }

            string importPackageName = downloadedFilePath;
            string desFileName = null;
            if (fileExtension.Equals("zip"))
            {
                using (ZipArchive archive = ZipFile.OpenRead(downloadedFilePath))
                {
                    ZipArchiveEntry extractEntry = null;
                    foreach (var entry in archive.Entries)
                    {
                        if (entry.Name.Contains(".unitypackage") &&
                            (string.IsNullOrEmpty(contain) ||
                            !string.IsNullOrEmpty(contain) && entry.Name.Contains(contain)))
                        {
                            if (string.IsNullOrEmpty(desFileName) || desFileName.Length > ($"{DOWNLOADS_FOLDER}{entry.Name}").Length)
                            {
                                desFileName = $"{DOWNLOADS_FOLDER}{entry.Name}";
                                extractEntry = entry;
                            }
                        }
                    }
                    extractEntry.ExtractToFile(desFileName);
                }
            }
            else
            {
                fileExtension = GetExtension(importPackageName);
                desFileName = DOWNLOADS_FOLDER + $"{ fileName}.{ fileExtension}";
                File.Move(importPackageName, desFileName);
            }

            AssetDatabase.ImportPackage(desFileName, false);
        }

        public static void ImportSDKCompleted()
        {
            if (EditorPrefs.HasKey("dependency"))
            {
                DownloadDependency();
            }
            else
            {
                if (EditorPrefs.HasKey("sdkImport"))
                {
                    Directory.Delete(DOWNLOADS_TEMP, true);
                    int sdkImportId = EditorPrefs.GetInt("sdkImport", -1);
                    string versionImport = EditorPrefs.GetString("versionImport", "");

                    if (sdkImportId >= 0)
                    {
                        if ((SdkType)sdkImportId == SdkType.Google)
                        {
                            var conflictPath = $"{Application.dataPath}/Parse";
                            if (Directory.Exists(conflictPath))
                                Directory.Delete(conflictPath, true);
                        }

                        var sdkInfo = Runtime.SdkService.GetRuntimeSdkInfos().Sdks.ToList().Find(x => x.ID == sdkImportId);
                        sdkInfo.IsInstalled = true;
                        sdkInfo.InstalledVersion = versionImport;
                        SdkInfoRuntime.UpdateSdkInfo(sdkInfo);
                        AssetDatabase.Refresh();
                        SdkServiceEditor.ReloadSdks(false);

                        EditorPrefs.DeleteKey("sdkImport");
                        EditorPrefs.DeleteKey("versionImport");
                    }
                }
            }
        }

        public static void RemoveSDK(SdkInfo sdk)
        {
            if (SdkServiceEditor.IsSdkInstalled(sdk))
            {
                var fullPath = $"{Application.dataPath}/{sdk.AssetPath}";
                if (Directory.Exists(fullPath))
                {
                    Directory.Delete(fullPath, true);
                    File.Delete(fullPath + ".meta");
                }

                foreach (var dependencyDir in sdk.DependencyDirectories)
                {
                    fullPath = $"{Application.dataPath}/{dependencyDir}";
                    if (Directory.Exists(fullPath))
                    {
                        Directory.Delete(fullPath, true);
                        File.Delete(fullPath + ".meta");
                    }
                }

                foreach (var dependencyFile in sdk.DependencyFiles)
                {
                    fullPath = $"{Application.dataPath}/{dependencyFile}";
                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                        File.Delete(fullPath + ".meta");
                    }
                }
            }
            sdk.IsInstalled = false;
            sdk.InstalledVersion = string.Empty;
            SdkInfoRuntime.UpdateSdkInfo(sdk);
            RemoveEmptyFolder();
            AssetDatabase.Refresh();
            SdkServiceEditor.ReloadSdks(false);
        }

        private static string deletedFolders;
        private static void RemoveEmptyFolder()
        {
            deletedFolders = string.Empty;

            var directoryInfo = new DirectoryInfo(Application.dataPath);
            foreach (var subDirectory in directoryInfo.GetDirectories("*.*", SearchOption.AllDirectories))
            {
                if (subDirectory.Exists)
                {
                    ScanDirectory(subDirectory);
                }
            }

            Debug.Log("Deleted Folders:\n" + (deletedFolders.Length > 0 ? deletedFolders : "NONE"));
        }

        private static string ScanDirectory(DirectoryInfo subDirectory)
        {
            Debug.Log("Scanning Directory: " + subDirectory.FullName);

            var filesInSubDirectory = subDirectory.GetFiles("*.*", SearchOption.AllDirectories);

            if (filesInSubDirectory.Length == 0 ||
                !filesInSubDirectory.Any(t => t.FullName.EndsWith(".meta") == false))
            {
                deletedFolders += subDirectory.FullName + "\n";
                subDirectory.Delete(true);
            }

            return deletedFolders;
        }

        private static async Task<string> LoadContent(string url)
        {
            var req = UnityWebRequest.Get(url);
            await req.SendWebRequest();

            if (req.error != null && !req.error.Equals(string.Empty))
            {
                Debug.LogError(req.error);
                return string.Empty;
            }

            if (req.responseCode != 200)
            {
                Debug.LogError($"response error code: {req.responseCode}");
                return string.Empty;
            }

            return req.downloadHandler.text;
        }

        private class CustomWebClient : WebClient
        {
            private readonly string userAgent;

            public CustomWebClient(string userAgent)
            {
                this.userAgent = userAgent;
            }

            protected override WebRequest GetWebRequest(Uri address)
            {
                var request = base.GetWebRequest(address) as HttpWebRequest;

                if (request != null)
                {
                    request.UserAgent = userAgent;
                    return request;
                }

                return null;
            }
        }
    }
}