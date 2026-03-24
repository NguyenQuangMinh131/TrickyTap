using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class TapOnlyLevelRunner : MonoBehaviour {
    public TapTap.BoardController board;
    public Camera cam;
    public string gallerySceneName = "TapOnlyGallery";
    public string homeSceneName = "HomeScene";
#if ADDRESSABLES || UNITY_ADDRESSABLES
    UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<TapTap.LevelAsset>? _loadedHandle;
#endif

    void Start(){
        if (TapOnlyRuntime.Selected == null){
            Debug.LogError("[TapOnly] No selected level; back to gallery.");
            UnityEngine.SceneManagement.SceneManager.LoadScene(gallerySceneName);
            return;
        }
        StartCoroutine(LoadAndPlayCo(TapOnlyRuntime.Selected));
    }

    IEnumerator LoadAndPlayCo(TapOnlyLevelDef def){
        TapTap.LevelAsset lv = def.levelAsset;

#if ADDRESSABLES || UNITY_ADDRESSABLES
        if (lv == null && !string.IsNullOrEmpty(def.addressKey)){
            var h = UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<TapTap.LevelAsset>(def.addressKey);
            _loadedHandle = h;
            yield return h;
            if (h.Status != UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded){
                Debug.LogError("[TapOnly] Load LevelAsset failed: " + def.addressKey);
                UnityEngine.SceneManagement.SceneManager.LoadScene(gallerySceneName);
                yield break;
            }
            lv = h.Result;
        }
#endif
        if (lv == null){
            Debug.LogError("[TapOnly] Missing LevelAsset.");
            UnityEngine.SceneManagement.SceneManager.LoadScene(gallerySceneName);
            yield break;
        }

        board.level = lv;
        board.Build();
        FitCamera(lv);
        board.Cleared += OnCleared;
    }

    void FitCamera(TapTap.LevelAsset lv){
        if (!cam) cam = Camera.main;
        if (cam && cam.orthographic){
            float h = lv.rows * lv.cellSize;
            cam.orthographicSize = Mathf.Max(3f, h * 0.6f);
        }
    }

    void OnDestroy(){
#if ADDRESSABLES || UNITY_ADDRESSABLES
        if (_loadedHandle.HasValue){
            UnityEngine.AddressableAssets.Addressables.Release(_loadedHandle.Value);
            _loadedHandle = null;
        }
#endif
    }

    void OnCleared(){
        if (TapOnlyRuntime.Selected != null)
            TapGalleryProgress.MarkDone(TapOnlyRuntime.Selected.levelId);

        UnityEngine.SceneManagement.SceneManager.LoadScene(gallerySceneName);
    }

    public void OnClickBack(){ UnityEngine.SceneManagement.SceneManager.LoadScene(gallerySceneName); }
    public void OnClickRestart(){
        var def = TapOnlyRuntime.Selected;
        if (def == null){ OnClickBack(); return; }
        StartCoroutine(LoadAndPlayCo(def)); // rebuild nhanh
    }
    
    public void LoadHomeScene(){
        SceneManager.LoadScene(homeSceneName, LoadSceneMode.Single);
    }
}
