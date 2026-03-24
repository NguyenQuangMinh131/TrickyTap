// Assets/_Prank/Runtime/PrankLevelLoader.cs  (bổ sung field & quét VisualSlots)
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PrankLevelLoader : MonoBehaviour
{
    public TMP_Text levelTitle;
    public PrankLevelAsset levelOverride;
    public AudioSource bgmSource;
    public Transform rootContainer;
    public GameObject environmentInstance;
    public GameObject characterInstance;
    public Animator characterAnimator;
    public Dictionary<string, TapTarget> tapTargets = new();
    public Dictionary<string, VisualSlots> visualSlots = new();   // NEW
    public Dictionary<string, Transform>  boundTransforms = new(); // tiện di chuyển
    
    public PrankLevelAsset Loaded { get; private set; }

    public void Load()
    {
        var cur = LevelManager.I.catalog.GetByIndex(LevelManager.I.CurrentIndex);
        if (cur != null && levelTitle != null)
        {
            levelTitle.text = cur.displayName;
        }
        var level = PrankLevelRuntime.NextLevel != null ? PrankLevelRuntime.NextLevel : levelOverride;
        if (level == null) { Debug.LogError("PrankLevelLoader: No level assigned."); return; }
        Loaded = level;

        // BGM
        if (bgmSource){
            // Đổi sang gọi controller:
            var ctrl = bgmSource.GetComponent<BgmController>();
            if (ctrl == null) ctrl = bgmSource.gameObject.AddComponent<BgmController>();
            ctrl.bgmSource = bgmSource;
            ctrl.PlayClip(level.bgm, 0.2f, true);
        }

        // Env
        if (environmentInstance) Destroy(environmentInstance);
        if (level.environmentPrefab) environmentInstance = Instantiate(level.environmentPrefab);

        // Character
        if (characterInstance) Destroy(characterInstance);
        if (level.characterPrefab){
            characterInstance = Instantiate(level.characterPrefab, level.characterSpawn, Quaternion.identity);
            characterAnimator = characterInstance.GetComponentInChildren<Animator>();
        }

        // Scan bindings
        tapTargets.Clear(); visualSlots.Clear(); boundTransforms.Clear();
        CollectBindingsFrom(rootContainer);
        // Quét theo root vừa sinh ra (kể cả con đang inactive vẫn vào list)
        CollectBindingsFrom(environmentInstance ? environmentInstance.transform : null);
        CollectBindingsFrom(characterInstance   ? characterInstance.transform   : null);
        // Camera bounds theo Background
        var cam = Camera.main ? Camera.main.GetComponent<CameraPanZoomPrank>() : null;
        if (cam){
            SetCameraBoundsFromBackground(cam, level);
            cam.minOrtho = level.camMinOrtho;
            cam.maxOrtho = level.camMaxOrtho;
        }
    }

    void SetCameraBoundsFromBackground(CameraPanZoomPrank cam, PrankLevelAsset level){
        Transform bgT = null;
        if (!string.IsNullOrEmpty(level.backgroundBindingId))
            boundTransforms.TryGetValue(level.backgroundBindingId, out bgT);

        // Ưu tiên SpriteRenderer bounds; fallback Mesh/Renderer bounds
        Bounds b = new Bounds(Vector3.zero, new Vector3(40,24,1));
        if (bgT){
            if (bgT.TryGetComponent<SpriteRenderer>(out var sr) && sr.sprite){
                b = sr.bounds;
            } else if (bgT.TryGetComponent<Renderer>(out var r) && r.bounds.size.sqrMagnitude > 0.0001f){
                b = r.bounds;
            } else {
                b = new Bounds(bgT.position, new Vector3(30,18,1));
            }
        }
        cam.SetWorldBounds(b, level.camPadding);
    }
    
    void CollectBindingsFrom(Transform root) {
        if (root == null) return;

        // Lấy tất cả BindingId dưới root, KỂ CẢ inactive
        var bids = root.GetComponentsInChildren<BindingId>(true);
        foreach (var bid in bids) {
            var id = bid.Id;
            if (string.IsNullOrEmpty(id)) continue;

            // Ghi nhớ Transform (kể cả inactive)
            if (!boundTransforms.ContainsKey(id))
                boundTransforms.Add(id, bid.transform);

            // Tìm TapTarget cùng node / con / cha (kể cả inactive)
            TapTarget tt = null;
            if (!bid.TryGetComponent(out tt))
                tt = bid.GetComponentInChildren<TapTarget>(true);
            if (tt == null)
                tt = bid.GetComponentInParent<TapTarget>(true);
            if (tt != null && !tapTargets.ContainsKey(id))
                tapTargets.Add(id, tt);

            // Tìm VisualSlots tương tự
            VisualSlots vs = null;
            if (!bid.TryGetComponent(out vs))
                vs = bid.GetComponentInChildren<VisualSlots>(true);
            if (vs == null)
                vs = bid.GetComponentInParent<VisualSlots>(true);
            if (vs != null && !visualSlots.ContainsKey(id))
                visualSlots.Add(id, vs);
        }
    }
}
