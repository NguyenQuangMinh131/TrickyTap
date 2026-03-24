using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

public class LevelManager : MonoBehaviour
{
    public static LevelManager I { get; private set; }

    [Header("Data")]
    public LevelCatalog catalog;
    public string levelSelectScene = "LevelSelect";

    [Header("Progress UI (optional)")]
    public CanvasGroup downloadPanel;
    public UnityEngine.UI.Slider progressBar;
    public TMP_Text progressText;

    // === NEW: event tiến độ ===
    public event Action<ProgressInfo> ProgressChanged;
    public ProgressInfo CurrentProgress { get; private set; }

    public string CurrentLevelId { get; private set; }
    public int CurrentIndex { get; private set; } = -1;

    const string PP_LAST = "LV_LAST";
    const string PP_UNLOCK_TO = "LV_UNLOCK_TO";

    void Awake(){
        if (I != null) { Destroy(gameObject); return; }
        I = this; DontDestroyOnLoad(gameObject);
    }

    IEnumerator Start(){
        yield return InitializeAddressables();
        if (!PlayerPrefs.HasKey(PP_UNLOCK_TO)) {
            PlayerPrefs.SetInt(PP_UNLOCK_TO, 1); PlayerPrefs.Save();
        }
        yield return new WaitForSeconds(3f);
        LoadLevelSelect();
    }

    public void LoadLevelSelect(){
        SceneManager.LoadScene(levelSelectScene, LoadSceneMode.Single);
    }

    // ===== Addressables bootstrap & content update =====
    IEnumerator InitializeAddressables(){
        // Init
        SetProgress(LoadPhase.Initialize, 0f, 0, 0, -1, "Initializing content…", panel:true);
        var init = Addressables.InitializeAsync();
        while (!init.IsDone){
            SetProgress(LoadPhase.Initialize, Mathf.Clamp01(init.PercentComplete), 0, 0, -1, "Initializing content…", panel:true);
            yield return null;
        }
        
        // Check catalog updates
        SetProgress(LoadPhase.CheckCatalog, 0f, 0, 0, -1, "Checking updates…", panel:true);
        var check = Addressables.CheckForCatalogUpdates(false);
        yield return check;
        
        if (check.Status == AsyncOperationStatus.Succeeded && check.Result != null && check.Result.Count > 0){
            // Update catalogs
            SetProgress(LoadPhase.UpdateCatalog, 0f, 0, 0, -1, "Updating catalog…", panel:true);
            var update = Addressables.UpdateCatalogs(check.Result);
            while (!update.IsDone){
                SetProgress(LoadPhase.UpdateCatalog, Mathf.Clamp01(update.PercentComplete), 0, 0, -1, "Updating catalog…", panel:true);
                yield return null;
            }
        }

        SetProgress(LoadPhase.Ready, 1f, 0, 0, 0, "Ready", panel:false);
    }

    // ===== API public =====

    public bool IsUnlocked(LevelDef def){
        int unlockedTo = PlayerPrefs.GetInt(PP_UNLOCK_TO, 1);
        return def.order <= unlockedTo;
    }

    public void UnlockNext(LevelDef current){
        int unlockedTo = PlayerPrefs.GetInt(PP_UNLOCK_TO, 1);
        if (current.order >= unlockedTo){
            PlayerPrefs.SetInt(PP_UNLOCK_TO, current.order + 1);
            PlayerPrefs.Save();
        }
    }

    public void PlayLevel(LevelDef def){
        StartCoroutine(PlayLevelCo(def));
    }

    IEnumerator PlayLevelCo(LevelDef def){
        CurrentLevelId = def.levelId;
        CurrentIndex   = catalog.IndexOf(def.levelId);
        PlayerPrefs.SetString(PP_LAST, CurrentLevelId);

        // 1) Download bundles (có progress + ETA)
        yield return DownloadDependencies(def.addressKey);
        
        // 2) Load scene (có progress)
        SetProgress(LoadPhase.LoadScene, 0f, 0, 0, -1, "Loading level…", panel:true);
        var handle = Addressables.LoadSceneAsync(def.addressKey, LoadSceneMode.Single, true);
        while (!handle.IsDone){
            SetProgress(LoadPhase.LoadScene, Mathf.Clamp01(handle.PercentComplete), 0, 0, -1, "Loading level…", panel:true);
            yield return null;
        }

        if (handle.Status != AsyncOperationStatus.Succeeded){
            Debug.LogError($"Load scene fail: {def.addressKey}");
            SetProgress(LoadPhase.Error, 1f, 0, 0, -1, "Load scene failed", panel:true);
            yield break;
        }

        SetProgress(LoadPhase.Ready, 1f, 0, 0, 0, "", panel:false);
    }

    IEnumerator DownloadDependencies(string key){
        // Hỏi size trước
        var sizeH = Addressables.GetDownloadSizeAsync(key);
        yield return sizeH;
        long total = sizeH.Result;

        if (total <= 0){
            // Không cần tải
            SetProgress(LoadPhase.Download, 1f, 0, 0, 0, "Ready", panel:false);
            yield break;
        }

        // Bắt đầu tải
        var dl = Addressables.DownloadDependenciesAsync(key, true);

        // Tính ETA: theo dõi tốc độ TB trượt
        long lastBytes = 0;
        float lastTime = Time.realtimeSinceStartup;
        double avgBps = 0; // bytes/sec

        while (!dl.IsDone){
            var st = dl.GetDownloadStatus();
            long cur = st.DownloadedBytes;
            float now = Time.realtimeSinceStartup;
            float dt = Mathf.Max(0.0001f, now - lastTime);
            long db = Math.Max(0, cur - lastBytes);
            double instBps = db / dt;

            // EMA mượt
            avgBps = (avgBps <= 0) ? instBps : (avgBps * 0.8 + instBps * 0.2);
            double remain = Math.Max(0, (double)total - cur);
            double eta = (avgBps > 1) ? remain / avgBps : -1;

            SetProgress(
                LoadPhase.Download,
                st.Percent,
                cur, total,
                eta,
                $"Downloading {st.Percent*100f:0}% • {HumanSize(total)}",
                panel:true
            );

            lastBytes = cur; lastTime = now;
            yield return null;
        }

        if (dl.Status != AsyncOperationStatus.Succeeded){
            Debug.LogError("Download failed");
            SetProgress(LoadPhase.Error, 1f, 0, total, -1, "Download failed", panel:true);
            yield break;
        }

        SetProgress(LoadPhase.Download, 1f, total, total, 0, "Download complete", panel:true);
        yield return null;
    }

    // ===== Helpers =====

    void SetProgress(LoadPhase phase, float percent, long downloaded, long total, double etaSeconds, string message, bool panel){
        CurrentProgress = new ProgressInfo {
            phase = phase,
            percent = Mathf.Clamp01(percent),
            downloadedBytes = downloaded,
            totalBytes = total,
            etaSeconds = etaSeconds,
            message = message ?? ""
        };

        // Cập nhật UI tích hợp (nếu gán)
        if (downloadPanel){
            downloadPanel.alpha = panel ? 1f : 0f;
            downloadPanel.blocksRaycasts = panel;
            downloadPanel.interactable = panel;
        }
        if (progressBar) progressBar.value = CurrentProgress.percent;

        if (progressText){
            if (phase == LoadPhase.Download && total > 0){
                string eta = (etaSeconds >= 0) ? $" • ETA {HumanTime(etaSeconds)}" : "";
                progressText.text = $"{message}{eta}";
            } else {
                progressText.text = message;
            }
        }

        // Phát sự kiện cho UI bên ngoài (loading screen khác…)
        ProgressChanged?.Invoke(CurrentProgress);
    }

    public static string HumanSize(long bytes){
        double b = bytes;
        if (b < 1024) return $"{b:0} B";
        b/=1024; if (b<1024) return $"{b:0.0} KB";
        b/=1024; if (b<1024) return $"{b:0.0} MB";
        b/=1024; return $"{b:0.0} GB";
    }

    public static string HumanTime(double s){
        if (s < 0) return "—";
        if (s < 60) return $"{s:0}s";
        double m = Math.Floor(s/60); double sec = s - m*60;
        return $"{m:0}m {sec:00}s";
    }

    // ===== Next/Prev & state =====

    public void LoadNextLevel(){
        var next = catalog.GetByIndex(CurrentIndex + 1);
        if (next != null) PlayLevel(next);
        else LoadLevelSelect();
    }

    public void ReloadLevel(){
        var cur = catalog.GetByIndex(CurrentIndex);
        if (cur != null) PlayLevel(cur);
    }

    public LevelDef GetCurrentLevel(){
        if (!PlayerPrefs.HasKey(PP_LAST)){
            CurrentLevelId = "1";
            PlayerPrefs.SetString(PP_LAST, CurrentLevelId);
            PlayerPrefs.Save();
        } else {
            CurrentLevelId = PlayerPrefs.GetString(PP_LAST);
        }
        var index = catalog.IndexOf(CurrentLevelId);
        CurrentIndex = index;
        var levelDef = catalog.GetByIndex(index);
        return levelDef;
    }

    public void UnlockAllLevels(){
        if (catalog == null) { Debug.LogWarning("LevelManager.UnlockAllLevels: catalog is null"); return; }
        int maxOrder = 1;
        for (int i = 0; ; i++){
            var def = catalog.GetByIndex(i);
            if (def == null) break;
            if (def.order > maxOrder) maxOrder = def.order;
        }
        PlayerPrefs.SetInt(PP_UNLOCK_TO, maxOrder);
        PlayerPrefs.Save();
        Debug.Log($"[Cheat] Unlock all levels -> unlock_to = {maxOrder}");
    }

    public void ResetAllLevels(){
        PlayerPrefs.SetInt(PP_UNLOCK_TO, 1);
        if (PlayerPrefs.HasKey(PP_LAST)) PlayerPrefs.DeleteKey(PP_LAST);
        PlayerPrefs.Save();
        Debug.Log("[Cheat] Reset all levels -> unlock_to = 1, clear last");
    }
}
public enum LoadPhase { Idle, Initialize, CheckCatalog, UpdateCatalog, Download, LoadScene, Ready, Error }

public struct ProgressInfo {
    public LoadPhase phase;
    public float percent;          // 0..1
    public long downloadedBytes;
    public long totalBytes;
    public double etaSeconds;
    public string message;
}