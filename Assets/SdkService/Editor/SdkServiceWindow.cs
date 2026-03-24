#if HAS_FACEBOOK_SDK
using Facebook.Unity.Editor;
using Facebook.Unity.Settings;
#endif
using SdkService.Runtime;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace SdkService.Editor
{
    public class SdkServiceWindow : EditorWindow
    {
        Texture2D logo;
        private const int WIDTH = 720;
        private const int HEIGHT = 1000;
        private static List<SdkInfo> installedSdks = new List<SdkInfo>();

        [MenuItem("Studio/SDK Service")]
        public static void ShowWindow()
        {
            installedSdks.Clear();
            var window = GetWindow<SdkServiceWindow>();
            window.titleContent = new GUIContent("Installed Sdks");
            window.minSize = new Vector2(WIDTH, HEIGHT);
            window.maxSize = new Vector2(WIDTH, HEIGHT);
            window.ShowAuxWindow();
        }

        Vector2 scrollPosition;

        private void OnGUI()
        {
            var sdkCollection = Runtime.SdkService.GetRuntimeSdkInfos();

            if (sdkCollection == null)
            {
                //GUILayout.Label("Sdks not loaded. Please reload");

                if (GUILayout.Button("RELOAD SDKS", GUILayout.MinHeight(30)))
                {
                    SdkServiceEditor.ReloadSdks(true);
                }

                return;
            }
            GUILayout.Space(10);
            GUIStyle headerStyle = new GUIStyle();
            headerStyle.fontSize = 20;
            headerStyle.fontStyle = FontStyle.Bold;
            headerStyle.normal.textColor = Color.white;
            headerStyle.padding = new RectOffset(5, 0, 0, 0);
            GUILayout.Label("SDKS SERVICE STATUS", headerStyle);
            GUILayout.Label("SDKs are detected based on their default installation locations. " +
                            "Sdks not present in their default locations will not be detected.",
                EditorStyles.wordWrappedLabel);
            GUILayout.Space(10);
            using (new GUILayout.VerticalScope(EditorStyles.helpBox, GUILayout.Width(WIDTH - 5)))
            {
                foreach (SdkInfo sdk in sdkCollection)
                {
                    GUILayout.Space(5);
                    if ((SdkType)sdk.ID == SdkType.Google)
                    {
#if UNITY_ANDROID
                        DrawSdkStatus(sdk);
#endif
                    }
                    else if ((SdkType)sdk.ID == SdkType.AppleCenter)
                    {
#if UNITY_IOS
                        DrawSdkStatus(sdk);
#endif
                    }
                    else
                    {
                        DrawSdkStatus(sdk);
                    }
                }
            }

            GUILayout.Space(50);

            GUILayout.Label("SDKS SETUP WIZARD", headerStyle);
            GUILayout.Space(10);

            SdkSetting.RuntimeAsset.EnableSDKLog = GUILayout.Toggle(SdkSetting.RuntimeAsset.EnableSDKLog, "Enable logger");
            GUILayout.Space(10);

            if (installedSdks.Count == 0)
            {
                using (new GUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    GUILayout.Label("No SDKs installed yet");
                }
            }

            float width = WIDTH - 3;
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Width(width));
            {
                if (installedSdks.Find(x => (SdkType)x.ID == SdkType.Adjust) != null)
                {
                    DrawAdjustSetup();
                    GUILayout.Space(10);
                }
                if (installedSdks.Find(x => (SdkType)x.ID == SdkType.Facebook) != null)
                {
                    DrawFacebookSetup();
                    GUILayout.Space(10);
                }
                if (installedSdks.Find(x => (SdkType)x.ID == SdkType.AppsFlyer) != null)
                {
                    DrawAppsFlyerSetup();
                    GUILayout.Space(10);
                }
                if (installedSdks.Find(x => (SdkType)x.ID == SdkType.Applovin) != null)
                {
                    DrawApplovinSetup();
                    GUILayout.Space(10);
                }
                if (installedSdks.Find(x => (SdkType)x.ID == SdkType.IronSource) != null)
                {
                    DrawIronSourceSetup();
                    GUILayout.Space(10);
                }
                if (installedSdks.Find(x => (SdkType)x.ID == SdkType.Firebase) != null)
                {
                    DrawFirebaseSetup();
                }
                if (installedSdks.Find(x => (SdkType)x.ID == SdkType.Google) != null)
                {
                    DrawGoogleSetup();
                }
            }
            GUILayout.Space(50);
            GUILayout.EndScrollView();

            if (SdkImporter.SdksWithVersions == null || SdkImporter.IsLoading)
            {
                GUILayout.Label("Loading Third Party SDK List...");

                if (!SdkImporter.IsLoading)
                {
                    SdkImporter.LoadAvailableSdksListWithVersions();
                }

                return;
            }
        }

        private static void DrawSdkStatus(SdkInfo sdk)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.boldLabel, GUILayout.Width(WIDTH - 20));
            {
                Rect nameRect;
                Rect installRect;

                string sdkName = (sdk.Name).ToString();
                sdkName = Regex.Replace(sdkName, "([a-z])([A-Z])", "$1 $2");
                GUILayout.Label(sdkName, EditorStyles.boldLabel);
                nameRect = GUILayoutUtility.GetLastRect();

                GUILayout.FlexibleSpace();

                Color prevCol = GUI.color;
                Color installCol = Color.red;
                string installString = "Not Installed";

                installCol = sdk.IsInstalled ? Color.green : Color.red;
                if (sdk.IsInstalled)
                {
                    if (string.IsNullOrEmpty(sdk.InstalledVersion))
                    {
                        installString = $"Installed";
                    }
                    else
                    {
                        installString = $"Installed version {sdk.InstalledVersion}";
                    }
                    installedSdks.Add(sdk);
                }

                GUI.color = installCol;
                GUILayout.Label(installString);
                installRect = GUILayoutUtility.GetLastRect();
                GUI.color = prevCol;

                // draw line
                DrawStatusLine(nameRect, installRect, Color.black * 0.5f);
                if (sdk.IsInstalled)
                {
                    if (GUILayout.Button("UPDATE", GUILayout.Width(65)))
                    {
                        var menu = new GenericMenu();
                        var sdkInstall = SdkImporter.SdksWithVersions.Find(x => x.id == sdk.ID);
                        if (sdkInstall.versions == null || sdkInstall.versions.Count == 0)
                        {
                            menu.AddDisabledItem(new GUIContent($"No {sdkInstall.name} version more!"));
                        }
                        else
                        {
                            foreach (var version in sdkInstall.versions)
                            {
                                if (!version.Equals(sdk.InstalledVersion))
                                {
                                    menu.AddItem(new GUIContent($"{sdkInstall.name}-{version}"), false,
                                        () => SdkImporter.DonwloadSDK(sdkInstall, version));
                                }
                            }
                        }
                        menu.ShowAsContext();
                    }

                    if (GUILayout.Button("REMOVE", GUILayout.Width(65)))
                    {
                        SdkImporter.RemoveSDK(sdk);
                    }
                }
                else
                {
                    if (GUILayout.Button("INSTALL", GUILayout.Width(65)))
                    {
                        var menu = new GenericMenu();
                        var sdkInstall = SdkImporter.SdksWithVersions.Find(x => x.id == sdk.ID);
                        if (sdkInstall.versions == null || sdkInstall.versions.Count == 0)
                        {
                            menu.AddItem(new GUIContent(sdkInstall.name), false, () => SdkImporter.DonwloadSDK(sdkInstall, string.Empty));
                        }
                        else
                        {
                            foreach (var version in sdkInstall.versions)
                            {
                                menu.AddItem(new GUIContent($"{sdkInstall.name}-{version}"), false,
                                    () => SdkImporter.DonwloadSDK(sdkInstall, version));
                            }
                        }
                        menu.ShowAsContext();
                    }
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        private static void DrawStatusLine(Rect from, Rect to, Color color)
        {
            Vector3 fromPos = from.center;
            Vector3 toPos = to.center;

            fromPos.x += from.width / 2;
            fromPos.y += from.height / 2;

            toPos.x -= to.width / 2;
            toPos.y += to.height / 2;

            Handles.BeginGUI();
            Handles.color = color;
            Handles.DrawDottedLine(fromPos, toPos, 0.3f);
            Handles.EndGUI();
        }

        private static void DrawTexture(Texture banner, float maxWidth, float maxHeight)
        {
            float height = maxHeight;
            float width = height * banner.width / banner.height;
            if (width > maxWidth)
            {
                width = maxWidth;
                height = width * banner.height / banner.width;
            }
            Rect rect = GUILayoutUtility.GetRect(width, height);
            GUI.DrawTexture(rect, banner, ScaleMode.ScaleToFit);
        }

        private static void DrawAdjustSetup()
        {
            using (new GUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Space(5);
                Texture banner = (Texture)AssetDatabase.LoadAssetAtPath("Assets/SdkService/Editor/Icons/adjust.png", typeof(Texture));
                DrawTexture(banner, WIDTH - 50, 50);
                GUILayout.Space(20);
                if (string.IsNullOrEmpty(SdkSetting.RuntimeAsset.AdjustSetting.AppToken))
                {
                    Color prevCol = GUI.color;
                    GUI.color = Color.red;
                    GUILayout.Label("IMPOTAINT: ADJUST WAS NOT SET!!!", EditorStyles.boldLabel);
                    GUI.color = prevCol;
                }
                GUILayout.Space(10);
                SdkSetting.RuntimeAsset.AdjustSetting.AppToken = EditorGUILayout.TextField("Adjust App Token", SdkSetting.RuntimeAsset.AdjustSetting.AppToken);
                GUILayout.Space(5);

                int selected = (int)SdkSetting.RuntimeAsset.AdjustSetting.Enviroment;
                string[] options = new string[]
                {
                    "Sandbox", "Production",
                };
                selected = EditorGUILayout.Popup("Enviroment", selected, options);
                SdkSetting.RuntimeAsset.AdjustSetting.Enviroment = (AdjustSetting.AdjustEnviroment)selected;
                GUILayout.Space(5);

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(SdkSetting.RuntimeAsset);
                    AssetDatabase.SaveAssets();
                }
            }
        }

        private static void DrawFacebookSetup()
        {
            using (new GUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Space(5);
                Texture banner = (Texture)AssetDatabase.LoadAssetAtPath("Assets/SdkService/Editor/Icons/facebook.png", typeof(Texture));
                DrawTexture(banner, WIDTH - 50, 50);
                GUILayout.Space(20);
                if (string.IsNullOrEmpty(SdkSetting.RuntimeAsset.FacebookSetting.FacebookAppId))
                {
                    Color prevCol = GUI.color;
                    GUI.color = Color.red;
                    GUILayout.Label("IMPOTAINT: FACEBOOK WAS NOT SET!!!", EditorStyles.boldLabel);
                    GUI.color = prevCol;
                }
                GUILayout.Space(10);
                SdkSetting.RuntimeAsset.FacebookSetting.FacebookAppName = EditorGUILayout.TextField("Facebook App Name", SdkSetting.RuntimeAsset.FacebookSetting.FacebookAppName);
                GUILayout.Space(5);
                SdkSetting.RuntimeAsset.FacebookSetting.FacebookAppId = EditorGUILayout.TextField("Facebook App Id", SdkSetting.RuntimeAsset.FacebookSetting.FacebookAppId);
                GUILayout.Space(5);
                SdkSetting.RuntimeAsset.FacebookSetting.ClientToken = EditorGUILayout.TextField("Facebook Client Token", SdkSetting.RuntimeAsset.FacebookSetting.ClientToken);
                GUILayout.Space(5);

#if HAS_FACEBOOK_SDK
                var inst = Resources.Load<FacebookSettings>("FacebookSettings");
                if (inst == null)
                {
                    inst = ScriptableObject.CreateInstance<FacebookSettings>();
                    var dirPath = "Assets/FacebookSDK/SDK/Resources";
                    if (!Directory.Exists(dirPath))
                        Directory.CreateDirectory(dirPath);
                    string path = "Assets/FacebookSDK/SDK/Resources/FacebookSettings.asset";
                    AssetDatabase.CreateAsset(inst, path);
                }
                FacebookSettings.AppLabels = new List<string> { SdkSetting.RuntimeAsset.FacebookSetting.FacebookAppName };
                FacebookSettings.AppIds = new List<string> { SdkSetting.RuntimeAsset.FacebookSetting.FacebookAppId };
                FacebookSettings.ClientTokens = new List<string> { SdkSetting.RuntimeAsset.FacebookSetting.ClientToken };
#endif

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(SdkSetting.RuntimeAsset);
#if HAS_FACEBOOK_SDK
                    var instTmp = Resources.Load<FacebookSettings>("FacebookSettings");
                    EditorUtility.SetDirty(instTmp);
#endif
                    AssetDatabase.SaveAssets();
                }

                if (GUILayout.Button("Update Manifest", GUILayout.Height(30)))
                {
#if HAS_FACEBOOK_SDK
                    ManifestMod.GenerateManifest();
#endif
                    AssetDatabase.Refresh();
                }
                GUILayout.Space(5);
            }
        }

        private static void DrawApplovinSetup()
        {
            using (new GUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Space(5);
                Texture banner = (Texture)AssetDatabase.LoadAssetAtPath("Assets/SdkService/Editor/Icons/applovin.png", typeof(Texture));
                DrawTexture(banner, WIDTH - 50, 50);
                GUILayout.Space(20);
                if (string.IsNullOrEmpty(SdkSetting.RuntimeAsset.ApplovinMaxSetting.ApplovinSDKKey))
                {
                    Color prevCol = GUI.color;
                    GUI.color = Color.red;
                    GUILayout.Label("IMPOTAINT: APPLOVIN MAX WAS NOT SET!!!", EditorStyles.boldLabel);
                    GUI.color = prevCol;
                }
                GUILayout.Space(10);
                SdkSetting.RuntimeAsset.ApplovinMaxSetting.ApplovinSDKKey = EditorGUILayout.TextField("Applovin Max SDK Key", SdkSetting.RuntimeAsset.ApplovinMaxSetting.ApplovinSDKKey);
#if HAS_APPLOVIN_SDK
                var inst = Resources.Load<AppLovinSettings>("AppLovinSettings");
                if (inst == null)
                {
                    inst = ScriptableObject.CreateInstance<AppLovinSettings>();
                    string path = "Assets/MaxSdk/Resources/AppLovinSettings.asset";
                    AssetDatabase.CreateAsset(inst, path);
                }
                inst.SdkKey = SdkSetting.RuntimeAsset.ApplovinMaxSetting.ApplovinSDKKey;
#endif
                GUILayout.Space(5);
                EditorGUILayout.BeginHorizontal(GUILayout.Width(WIDTH - 70));
                {
                    SdkSetting.RuntimeAsset.ApplovinMaxSetting.BannerAdId = EditorGUILayout.TextField("Banner Ad Unit Id", SdkSetting.RuntimeAsset.ApplovinMaxSetting.BannerAdId, GUILayout.Width(300));
                    GUILayout.Space(80);
                    int selected = (int)SdkSetting.RuntimeAsset.ApplovinMaxSetting.BannerPos;
                    string[] options = new string[]
                    {
                        "TopLeft", "TopCenter", "TopRight", "Centered", "CenterLeft", "CenterRight", "BottomLeft", "BottomCenter", "BottomRight"
                    };
                    selected = EditorGUILayout.Popup("Banner Ad Position", selected, options, GUILayout.Width(300));
                    SdkSetting.RuntimeAsset.ApplovinMaxSetting.BannerPos = (ApplovinMaxSetting.BannerPosition)selected;
                }
                EditorGUILayout.EndHorizontal();
                GUILayout.Space(5);
                EditorGUILayout.BeginHorizontal(GUILayout.Width(WIDTH - 70));
                {
                    SdkSetting.RuntimeAsset.ApplovinMaxSetting.InterstitialAdId = EditorGUILayout.TextField("Interstitial Ad Unit Id", SdkSetting.RuntimeAsset.ApplovinMaxSetting.InterstitialAdId, GUILayout.Width(300));
                    GUILayout.Space(80);
                    SdkSetting.RuntimeAsset.ApplovinMaxSetting.RewardAdId = EditorGUILayout.TextField("Reward Ad Unit Id", SdkSetting.RuntimeAsset.ApplovinMaxSetting.RewardAdId, GUILayout.Width(300));
                }
                EditorGUILayout.EndHorizontal();
                GUILayout.Space(5);

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(SdkSetting.RuntimeAsset);
#if HAS_APPLOVIN_SDK
                    var instTmp = Resources.Load<AppLovinSettings>("AppLovinSettings");
                    EditorUtility.SetDirty(instTmp);
#endif
                    AssetDatabase.SaveAssets();
                }
            }
        }

        private static void DrawAppsFlyerSetup()
        {
            using (new GUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Space(5);
                Texture banner = (Texture)AssetDatabase.LoadAssetAtPath("Assets/SdkService/Editor/Icons/appsflyer.png", typeof(Texture));
                DrawTexture(banner, WIDTH - 50, 50);
                GUILayout.Space(20);
                if (string.IsNullOrEmpty(SdkSetting.RuntimeAsset.AppsflyerSetting.DevKey))
                {
                    Color prevCol = GUI.color;
                    GUI.color = Color.red;
                    GUILayout.Label("IMPOTAINT: APPSFLYER WAS NOT SET!!!", EditorStyles.boldLabel);
                    GUI.color = prevCol;
                }
                GUILayout.Space(10);
                SdkSetting.RuntimeAsset.AppsflyerSetting.DevKey = EditorGUILayout.TextField("AppsFlyer DEV Key", SdkSetting.RuntimeAsset.AppsflyerSetting.DevKey);
                GUILayout.Space(5);
                SdkSetting.RuntimeAsset.AppsflyerSetting.AppId = EditorGUILayout.TextField("AppsFlyer App Id", SdkSetting.RuntimeAsset.AppsflyerSetting.AppId);
                GUILayout.Space(5);

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(SdkSetting.RuntimeAsset);
                    AssetDatabase.SaveAssets();
                }
            }
        }

        private static void DrawIronSourceSetup()
        {
            using (new GUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Space(5);
                Texture banner = (Texture)AssetDatabase.LoadAssetAtPath("Assets/SdkService/Editor/Icons/ironsource.png", typeof(Texture));
                DrawTexture(banner, WIDTH - 50, 50);
                GUILayout.Space(20);
                if (string.IsNullOrEmpty(SdkSetting.RuntimeAsset.IronSourceSetting.AppKey))
                {
                    Color prevCol = GUI.color;
                    GUI.color = Color.red;
                    GUILayout.Label("IMPOTAINT: IRON SOURCE WAS NOT SET!!!", EditorStyles.boldLabel);
                    GUI.color = prevCol;
                }
                GUILayout.Space(10);
                SdkSetting.RuntimeAsset.IronSourceSetting.AppKey = EditorGUILayout.TextField("Iron Source App Key", SdkSetting.RuntimeAsset.IronSourceSetting.AppKey);
                GUILayout.Space(5);
                SdkSetting.RuntimeAsset.IronSourceSetting.SetConsent = GUILayout.Toggle(SdkSetting.RuntimeAsset.IronSourceSetting.SetConsent, "Set Consent");
                GUILayout.Space(5);

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(SdkSetting.RuntimeAsset);
                    AssetDatabase.SaveAssets();
                }
            }
        }

        private static void DrawFirebaseSetup()
        {
            using (new GUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Space(5);
                Texture banner = (Texture)AssetDatabase.LoadAssetAtPath("Assets/SdkService/Editor/Icons/firebase.png", typeof(Texture));
                DrawTexture(banner, WIDTH - 50, 50);
                GUILayout.Space(20);
                var filePath = Path.Combine(Application.dataPath, "google-services.json");
                if (!File.Exists(filePath))
                {
                    Color prevCol = GUI.color;
                    GUI.color = Color.red;
                    GUILayout.Label("IMPOTAINT: FIREBASE WAS NOT SET!!!", EditorStyles.boldLabel);
                    GUI.color = prevCol;
                    GUILayout.Label("Import firebase configure to project", EditorStyles.label);
                }
                else
                {
                    GUILayout.Space(10);
                    string[] lines = File.ReadAllLines(filePath);
                    string packageLine = string.Empty;
                    foreach (var line in lines)
                    {
                        if (line.Contains("package_name"))
                        {
                            packageLine = line.Replace("\"", "").Split(":")[1].Trim();
                        }
                    }
                    EditorGUI.BeginDisabledGroup(true);
                    EditorGUILayout.TextField("Firebase Package Name", packageLine);
                    EditorGUI.EndDisabledGroup();
                    if (!packageLine.Equals(Application.identifier))
                    {
                        Color prevCol = GUI.color;
                        GUI.color = Color.red;
                        GUILayout.Label("Bundle name does not match");
                        GUI.color = prevCol;
                    }
                }
                GUILayout.Space(10);

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(SdkSetting.RuntimeAsset);
                    AssetDatabase.SaveAssets();
                }
            }
        }   
        
        private static void DrawGoogleSetup()
        {
            using (new GUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Space(5);
                Texture banner = (Texture)AssetDatabase.LoadAssetAtPath("Assets/SdkService/Editor/Icons/google.png", typeof(Texture));
                DrawTexture(banner, WIDTH - 50, 50);
                GUILayout.Space(20);
                if (string.IsNullOrEmpty(SdkSetting.RuntimeAsset.GoogleSetting.ClientID))
                {
                    Color prevCol = GUI.color;
                    GUI.color = Color.red;
                    GUILayout.Label("IMPOTAINT: GOOGLE WAS NOT SET!!!", EditorStyles.boldLabel);
                    GUI.color = prevCol;
                }
                GUILayout.Space(10);
                SdkSetting.RuntimeAsset.GoogleSetting.ClientID = EditorGUILayout.TextField("Google Client ID", SdkSetting.RuntimeAsset.GoogleSetting.ClientID);

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(SdkSetting.RuntimeAsset);
                    AssetDatabase.SaveAssets();
                }
            }
        }
    }
}