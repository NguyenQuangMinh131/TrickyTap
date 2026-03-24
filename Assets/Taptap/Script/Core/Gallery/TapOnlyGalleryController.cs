using System.Linq;
using UnityEngine;

public class TapOnlyGalleryController : MonoBehaviour {
    public TapOnlyCatalog catalog;
    public Transform contentRoot;            // Grid/Vertical Layout
    public TapOnlyItemView itemPrefab;
    public string playSceneName = "TapOnlyPlay"; // scene chơi tap-only
    public DownloadConfirmUI confirmUI;      // popup xác nhận
    public CanvasGroup downloadPanel;        // panel tiến trình (nếu đã có)
    public UnityEngine.UI.Slider progressBar;
    public UnityEngine.UI.Text progressText;

    void Start(){ Build(); }

    public void Build(){
        // clear
        for (int i = contentRoot.childCount-1; i >= 0; i--) Destroy(contentRoot.GetChild(i).gameObject);

        var list = catalog.levels.OrderBy(l => l.order).ToList();
        for (var i = list.Count - 1; i >= 0; i--){
            var def = list[i];
            var item = Instantiate(itemPrefab, contentRoot);
            item.Bind(def, () => OnClickPlay(def, item));
            // fetch size async để hiện icon cloud
            StartCoroutine(FetchSizeCo(def, item));
        }
    }

    System.Collections.IEnumerator FetchSizeCo(TapOnlyLevelDef def, TapOnlyItemView view){
        long bytes = 0;
#if ADDRESSABLES || UNITY_ADDRESSABLES
        if (!string.IsNullOrEmpty(def.addressKey)){
            var h = UnityEngine.AddressableAssets.Addressables.GetDownloadSizeAsync(def.addressKey);
            yield return h;
            if (h.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                bytes = h.Result;
        }
#endif
        view.SetRemoteSize(bytes);
        if (view.badgeSizeText && !def.levelAsset && bytes == 0){
            // chưa có asset local để phân loại → hiển thị rỗng
            view.badgeSizeText.text = "";
        }

        yield return null;
    }

    void OnClickPlay(TapOnlyLevelDef def, TapOnlyItemView view){
#if ADDRESSABLES || UNITY_ADDRESSABLES
        if (!string.IsNullOrEmpty(def.addressKey)){
            StartCoroutine(PlayAddrCo(def));
            return;
        }
#endif
        // Local asset fallback
        TapOnlyRuntime.Selected = def;
        UnityEngine.SceneManagement.SceneManager.LoadScene(playSceneName);
    }

#if ADDRESSABLES || UNITY_ADDRESSABLES
    System.Collections.IEnumerator PlayAddrCo(TapOnlyLevelDef def){
        // hỏi size trước
        var sizeH = UnityEngine.AddressableAssets.Addressables.GetDownloadSizeAsync(def.addressKey);
        yield return sizeH;
        long bytes = (sizeH.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded) ? sizeH.Result : 0;

        if (bytes > 0 && confirmUI){
            bool decided = false, ok = false;
            confirmUI.Show($"Download {def.displayName}?", bytes,
                onConfirm: ()=>{ ok=true; decided=true; },
                onCancel:  ()=>{ ok=false; decided=true; });
            while (!decided) yield return null;
            if (!ok) yield break;

            // tải có progress + ETA
            yield return DownloadWithLiveProgress(def.addressKey, bytes);
        }

        // load scene chơi – chúng ta dùng scene local "TapOnlyPlay" và sẽ load LevelAsset bằng Addressables trong runner
        TapOnlyRuntime.Selected = def;
        UnityEngine.SceneManagement.SceneManager.LoadScene(playSceneName);
    }

    System.Collections.IEnumerator DownloadWithLiveProgress(string key, long expectedBytes){
        if (downloadPanel) { downloadPanel.alpha = 1; downloadPanel.blocksRaycasts = true; }
        if (progressBar) progressBar.value = 0f;
        if (progressText) progressText.text = "Preparing...";

        var t0 = Time.realtimeSinceStartup;
        long last = 0; float tLast = t0;

        var dl = UnityEngine.AddressableAssets.Addressables.DownloadDependenciesAsync(key, true);
        while (!dl.IsDone){
            var st = dl.GetDownloadStatus();
            float pct = st.Percent;
            if (progressBar) progressBar.value = pct;

            float now = Time.realtimeSinceStartup;
            long cur = st.DownloadedBytes;
            float dt  = Mathf.Max(0.0001f, now - tLast);
            long db   = Mathf.Max(0, cur - last);
            double bps = db / dt;
            double remain = System.Math.Max(0, (double)st.TotalBytes - cur);
            double eta = bps > 1 ? remain / bps : DownloadEstimator.EstimateSeconds((long)remain);

            if (progressText){
                string spd = bps > 1 ? $"{(bps*8/1_000_000d):0.0} Mbps" : "";
                string sz  = expectedBytes>0 ? DownloadEstimator.HumanSize(expectedBytes) : "";
                progressText.text = $"Downloading {pct*100f:0}%  {spd}\n{sz} • ETA {DownloadEstimator.HumanTime(eta)}";
            }

            last = cur; tLast = now;
            yield return null;
        }

        if (dl.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded){
            var st = dl.GetDownloadStatus();
            double t = System.Math.Max(0.001, Time.realtimeSinceStartup - t0);
            double avgBps = st.TotalBytes / t;
            DownloadEstimator.UpdateAvgBps(avgBps);
        } else {
            if (progressText) progressText.text = "Download failed";
            Debug.LogError("Download failed.");
            yield return new WaitForSecondsRealtime(1f);
        }

        if (downloadPanel) { downloadPanel.alpha = 0; downloadPanel.blocksRaycasts = false; }
    }
#endif
}

public static class TapOnlyRuntime {
    public static TapOnlyLevelDef Selected; // tạm truyền dữ liệu sang scene chơi
}
