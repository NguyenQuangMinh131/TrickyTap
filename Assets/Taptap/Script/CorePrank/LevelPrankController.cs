// Assets/_Prank/Runtime/LevelPrankController.cs
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TapTap;

public class LevelPrankController : MonoBehaviour
{
    [Header("Refs")]
    public PrankLevelLoader loader;
    public SceneAdditiveTapGallery galleryLoader;
    public Canvas canvasOverlay;
    public VictoryUI victoryPanel;

    [Header("UX")]
    public DialogController dialog;
    public HintController   hint;
    [Header("HUD")]
    public TapTap.PrankProgressUI progressUI;
    [Header("Economy / Hint Payment")]
    public MonoBehaviour paymentProvider;   // drag một component implement IHintPaymentProvider
    IHintPaymentProvider payment;
    [Header("Hint Popup")]
    public TapTap.HintHistoryPopup hintPopup;

    readonly List<TapTap.HintRecord> hintHistory = new();
    
    public Action levelFinished;
    public string levelSelectScene = "HomeScene";
    
    // NEW: tham chiếu registry & popup
    public TapTap.TapGalleryRegistry tapRegistry;
    public TapTap.ConfirmTapPanel confirmTapPanel;
    public TapTap.PrankNoticeUI   noticeUI;
    readonly HashSet<int> doneSteps = new();
    readonly Dictionary<string, List<int>> stepsByBinding = new();
    readonly HashSet<int> hintedOnce = new();

    public bool busy = false;
    bool levelCompleted = false;
    Animator anim;

    void Start(){
        if (loader == null) loader = FindObjectOfType<PrankLevelLoader>();
        if (galleryLoader == null) galleryLoader = FindObjectOfType<SceneAdditiveTapGallery>();
        loader.Load();
        anim = loader.characterAnimator;

        // bind provider
        if (DemoHintPaymentProvider.I != null)
        {
            paymentProvider = DemoHintPaymentProvider.I;
        }
        payment = paymentProvider as IHintPaymentProvider;

        BuildIndexAndWire();
        
        // --- [MỚI] KHÔI PHỤC TIẾN TRÌNH ĐÃ LƯU ---
        RestoreProgress();
        // -----------------------------------------

        if (noticeUI && loader?.Loaded != null){
            // đề xuất thêm 2 field vào PrankLevelAsset (xem mục #4)
            string levelTitle = !string.IsNullOrEmpty(loader.Loaded.levelTitle)
                ? loader.Loaded.levelTitle
                : $"Màn {LevelManager.I.CurrentIndex + 1}";
            string objective = loader.Loaded.levelObjective; // có thể để trống

            noticeUI.SetContent(levelTitle, objective);
            // Auto show ngay khi vào màn, tự ẩn sau 3s
            noticeUI.ShowTemporarily();
        }

        // Intro dialog (nếu có)
        if (!string.IsNullOrEmpty(loader.Loaded.introDialog)){
            Transform spk = ResolveSpeaker(loader.Loaded.defaultSpeakerBindingId);
            if (dialog){
                dialog.ShowOverlay(loader.Loaded.introDialog);
            }
        }
    }

    // --- [MỚI] HÀM KHÔI PHỤC TIẾN TRÌNH ---
    void RestoreProgress()
    {
        // Kiểm tra xem PlayerData có tồn tại và có dữ liệu lưu dở không
        if (PlayerData.Instance == null) return;

        var save = PlayerData.Instance.saveLevelData;
        int currentLvlIdx = LevelManager.I.CurrentIndex;

        // Chỉ load nếu đúng là level đang chơi dở
        if (save.playingLevelIndex == currentLvlIdx && save.doneSteps.Count > 0)
        {
            Debug.Log($"[Restore] Đang khôi phục {save.doneSteps.Count} bước...");

            // Tắt cờ busy để code chạy mượt qua các bước
            bool wasBusy = busy;
            busy = false;

            foreach (int stepIndex in save.doneSteps)
            {
                if (stepIndex >= 0 && stepIndex < loader.Loaded.steps.Length)
                {
                    string bId = loader.Loaded.steps[stepIndex].bindingId;
                    // Gọi ProceedStep với cờ isRestoring = true
                    ProceedStep(stepIndex, bId, isRestoring: true);
                }
            }

            busy = wasBusy; // Trả lại trạng thái cũ
        }
    }
    // -----------------------------------------

    void BuildIndexAndWire(){
        var level = loader.Loaded;
        if (level == null){ Debug.LogError("No level loaded."); return; }

        stepsByBinding.Clear(); doneSteps.Clear(); hintedOnce.Clear(); levelCompleted = false;

        for (int i = 0; i < level.steps.Length; i++){
            var id = level.steps[i].bindingId;
            if (string.IsNullOrEmpty(id)){ Debug.LogWarning($"Step {i} bindingId rỗng"); continue; }
            if (!stepsByBinding.TryGetValue(id, out var list)){
                list = new List<int>(); stepsByBinding[id] = list;
            }
            list.Add(i);
        }

        foreach (var kv in loader.tapTargets){
            var idCopy = kv.Key;
            var target = kv.Value;
            target.onTapped.RemoveAllListeners();
            target.onTapped.AddListener(()=>OnTapped(idCopy));
            target.SetInteractable(true);
        }

        Debug.Log($"[Prank] Non-linear + Paid Hint ready.");
        if (progressUI && loader?.Loaded != null){
            int totalSteps = loader.Loaded.steps != null ? loader.Loaded.steps.Length : 0;
            progressUI.SetTotal(totalSteps);
            progressUI.SetCurrent(0);
        }
    }

    void OnTapped(string bindingId){
        Debug.Log($"bindingId {bindingId}");
        if (busy || levelCompleted) return;
        if (!stepsByBinding.TryGetValue(bindingId, out var indices)) return;

        int stepIndex = -1;
        for (int k = 0; k < indices.Count; k++){
            var idx = indices[k];
            if (!doneSteps.Contains(idx) && DependenciesMet(idx)) { stepIndex = idx; break; }
        }
        if (stepIndex < 0) return;

        var step = loader.Loaded.steps[stepIndex];

        busy = true;

        // thoại trước (tuỳ chọn)
        if (step.showDialogBefore && dialog && !string.IsNullOrEmpty(step.dialogBefore)){
            var speaker = ResolveSpeaker(string.IsNullOrEmpty(step.dialogSpeakerBindingId) ? bindingId : step.dialogSpeakerBindingId);
            dialog.ShowOverlay(step.dialogBefore, 1.5f);
        }

        if (step.useTapGallery && galleryLoader != null && !string.IsNullOrEmpty(step.galleryKey)){
            if (confirmTapPanel == null)
            {
                SetOverlayBlock(false);
                galleryLoader.Open(step.galleryKey, success => {
                    if (success) ProceedStep(stepIndex, bindingId);
                    busy = false;
                    SetOverlayBlock(true);
                });
            }
            else
            {
                StartCoroutine(ShowConfirmThenOpen(stepIndex, bindingId, step.galleryKey));
            }
            
        } else {
            ProceedStep(stepIndex, bindingId);
            busy = false;
        }
    }

    bool DependenciesMet(int idx){
        var d = loader.Loaded.steps[idx].dependsOn; // giữ như cũ (index)
        if (d == null || d.Length == 0) return true;
        foreach (var s in d) if (!doneSteps.Contains(s)) return false;
        return true;
    }

    // --- [MỚI] Sửa hàm ProceedStep để thêm tham số isRestoring ---
    void ProceedStep(int stepIndex, string bindingId, bool isRestoring = false){
        var level = loader.Loaded;
        var step  = level.steps[stepIndex];

        if (anim != null && !string.IsNullOrEmpty(step.characterAnimTrigger))
            anim.SetTrigger(step.characterAnimTrigger);

        // VisualOps
        if (step.visualOps != null){
            foreach (var op in step.visualOps){
                if (!op.use) continue;
                if (!loader.boundTransforms.TryGetValue(op.targetBindingId, out var tr)) continue;

                if (loader.visualSlots.TryGetValue(op.targetBindingId, out var vs)){
                    switch (op.op){
                        case PrankLevelAsset.VisualOpType.SwapSprite:
                            if (op.sprite) vs.TrySetSprite(op.slotName, op.sprite);
                            break;
                        case PrankLevelAsset.VisualOpType.Tint:
                            vs.TrySetTint(op.slotName, op.color);
                            break;
                        case PrankLevelAsset.VisualOpType.DelayAction:
                            // Nếu đang restore thì bỏ qua delay, chạy ngay cho nhanh (hoặc giữ nguyên tuỳ ý)
                            vs.TrySetActionAfterDelay(vs, op, tr, isRestoring ? 0f : op.delay);
                            break;
                        case PrankLevelAsset.VisualOpType.Flip:
                            vs.TrySetFlip(op.slotName, op.flipX, op.flipY);
                            break;
                        case PrankLevelAsset.VisualOpType.Sorting:
                            vs.TrySetSorting(op.slotName, op.sortingLayer, op.sortingOrder);
                            break;
                        case PrankLevelAsset.VisualOpType.SetActive:
                            tr.gameObject.SetActive(op.setActive);
                            break;
                        case PrankLevelAsset.VisualOpType.EnableCollider:
                            if (loader.visualSlots.TryGetValue(op.targetBindingId, out vs))
                                vs.TrySetEnableCollider(op.enableCollider);
                            break;
                    }
                } else if (op.op == PrankLevelAsset.VisualOpType.SetActive){
                    tr.gameObject.SetActive(op.setActive);
                }
            }
        }

        // MoveOps
        if (step.moveOps != null){
            foreach (var mv in step.moveOps){
                if (!mv.use) continue;
                if (loader.boundTransforms.TryGetValue(mv.targetBindingId, out var tr)){
                    // Nếu đang restore thì di chuyển ngay lập tức, không chờ animation
                    if (isRestoring)
                    {
                        tr.position = mv.targetPosition;
                    }
                    else
                    {
                        StartCoroutine(MoveOverTime(tr, mv.targetPosition, Mathf.Max(0.01f, mv.duration), mv.delay));
                    }
                }
            }
        }

        // SFX: Chỉ phát tiếng nếu KHÔNG phải đang restore
        if (!isRestoring && step.sfxOnComplete != null){
            var src = loader.characterInstance?.GetComponent<AudioSource>();
            if (src == null) src = Camera.main?.GetComponent<AudioSource>();
            if (src != null) src.PlayOneShot(step.sfxOnComplete, Mathf.Clamp01(step.sfxVolume));
        }

        // Done
        bool isAdded = doneSteps.Add(stepIndex);
        
        // UPDATE PROGRESS
        if (progressUI){
            progressUI.SetCurrent(doneSteps.Count);
        }

        // --- [MỚI] LƯU DATA SAU KHI XONG 1 BƯỚC ---
        if (!isRestoring && isAdded && PlayerData.Instance != null)
        {
            var save = PlayerData.Instance.saveLevelData;
            // Đánh dấu level đang chơi
            save.playingLevelIndex = LevelManager.I.CurrentIndex;
            
            // Thêm bước vào danh sách lưu
            if (!save.doneSteps.Contains(stepIndex))
            {
                save.doneSteps.Add(stepIndex);
            }
            
            PlayerData.Instance.Save();
            // Debug.Log($"Đã lưu bước {stepIndex}");
        }
        // ----------------------------------------

        // Dialog After
        // Chỉ hiện hội thoại nếu đang chơi thật, restore thì bỏ qua cho đỡ phiền
        if (!isRestoring && step.showDialogAfter && dialog && !string.IsNullOrEmpty(step.dialogAfter)){
            var speaker = ResolveSpeaker(string.IsNullOrEmpty(step.dialogSpeakerBindingId) ? bindingId : step.dialogSpeakerBindingId);
            dialog.ShowOverlay(step.dialogAfter, 2.2f);
        }

        // Disable binding nếu hết step
        bool anyLeftOnBinding = false;
        foreach (var idx in stepsByBinding[bindingId]) if (!doneSteps.Contains(idx)) { anyLeftOnBinding = true; break; }
        bool oneShot = true;
        if (oneShot && !anyLeftOnBinding){
            if (loader.tapTargets.TryGetValue(bindingId, out var target))
                target.SetInteractable(false);
        }

        // Finish level?
        if (doneSteps.Count >= level.steps.Length){
            if (progressUI){
                progressUI.SetCurrent(loader.Loaded.steps.Length);
            }
            levelCompleted = true;
            if (anim != null && !string.IsNullOrEmpty(level.finishAnimTrigger))
                anim.SetTrigger(level.finishAnimTrigger);

            if (dialog && !string.IsNullOrEmpty(level.outroDialog)){
                var spk = ResolveSpeaker(level.defaultSpeakerBindingId);
                dialog.ShowOverlay(level.outroDialog, 2.5f);
            }

            levelFinished?.Invoke();
            var cur = LevelManager.I.catalog.GetByIndex(LevelManager.I.CurrentIndex);
            if (cur != null) LevelManager.I.UnlockNext(cur);

            // --- [MỚI] XỬ LÝ LƯU KHI THẮNG GAME ---
            if (PlayerData.Instance != null)
            {
                var save = PlayerData.Instance.saveLevelData;
                
                // 1. Mở khoá màn tiếp theo
                int nextLvl = LevelManager.I.CurrentIndex + 2; 
                if (nextLvl > save.unlockedLevel) save.unlockedLevel = nextLvl;

                // 2. Xoá dữ liệu chơi dở của màn này (Reset)
                save.playingLevelIndex = -1;
                save.doneSteps.Clear();

                PlayerData.Instance.Save();
                Debug.Log("Level Complete! Data Reset & Saved.");
            }
            // ----------------------------------------

            StartCoroutine(Victory(cur, level.finishDelay));
        }
    }

    // ========= PAID HINT =========
    // Gán hàm này vào nút Hint trên UI
    public void OnClickHint(){
        if (busy || levelCompleted) return;

        int stepIndex = FindNextAvailableStepIndex();
        if (stepIndex < 0){
            dialog?.ShowOverlay("Hiện không có gợi ý.");
            return;
        }

        var step = loader.Loaded.steps[stepIndex];
        if (string.IsNullOrEmpty(step.hintText)){
            dialog?.ShowOverlay("Bước này không hỗ trợ gợi ý.");
            return;
        }
        if (step.showHintOnce && hintedOnce.Contains(stepIndex)){
            dialog?.ShowOverlay("Bạn đã xem gợi ý này rồi.");
            return;
        }

        if (step.enablePaidHint)
        {
            // Tính chi phí thực tế (ưu tiên override)
            var level = loader.Loaded;
            string itemId = string.IsNullOrEmpty(step.hintItemIdOverride)
                ? level.defaultHintItemId
                : step.hintItemIdOverride;
            int itemCost = step.hintItemCostOverride > 0 ? step.hintItemCostOverride : level.defaultHintItemCost;
            int goldCost = step.hintGoldCostOverride >= 0 ? step.hintGoldCostOverride : level.defaultHintGoldCost;

            bool paid = false;
            if (payment != null)
            {
                if (level.preferItemOverGold && !string.IsNullOrEmpty(itemId) && itemCost > 0)
                {
                    if (payment.HasItem(itemId, itemCost))
                    {
                        paid = payment.ConsumeItem(itemId, itemCost);
                    }
                    else if (goldCost >= 0 && payment.HasGold(goldCost))
                    {
                        paid = payment.SpendGold(goldCost);
                    }
                }
                else
                {
                    if (goldCost > 0 && payment.HasGold(goldCost))
                    {
                        paid = payment.SpendGold(goldCost);
                    }
                    else if (!string.IsNullOrEmpty(itemId) && itemCost > 0 && payment.HasItem(itemId, itemCost))
                    {
                        paid = payment.ConsumeItem(itemId, itemCost);
                    }
                }
            }
            if (!paid){
                // Không đủ tiền/item
                string msg = level.preferItemOverGold
                    ? $"Not Enough “{itemId}” x{itemCost} or {goldCost} gold."
                    : $"Not Enough  {goldCost} gold or hint ticket “{itemId}” x{itemCost}.";
                dialog?.ShowOverlay(msg, 2f);
                return;
            }
        }

        
        // Ghi vào history trước
        hintHistory.Add(new TapTap.HintRecord {
            stepIndex = stepIndex,
            bindingId = step.bindingId,
            text = step.hintText,
            time = System.DateTime.Now
        });

        // Chuẩn bị label cho "Bước hiện tại"
        string currentLabel = $"Current Step (#{stepIndex+1} - {step.bindingId})";

        // Mở popup lịch sử (hàng đầu là current, dưới là các hint đã xem trước đó)
        if (hintPopup){
            // tạo list historyExceptCurrent để không lặp lại step hiện tại nếu trước đó đã xem
            var historyExceptCurrent = new List<TapTap.HintRecord>();
            for (int i = 0; i < hintHistory.Count; i++){
                var rec = hintHistory[i];
                if (rec.stepIndex == stepIndex && i == hintHistory.Count-1) continue; // bỏ record vừa thêm (sẽ hiển thị ở hàng đầu)
                historyExceptCurrent.Add(rec);
            }

            hintPopup.Show(currentLabel, step.hintText, historyExceptCurrent);
        } else {
            // fallback tối thiểu nếu quên kéo prefab popup:
            Transform t = ResolveSpeaker(step.bindingId);
            if (t) hint?.ShowAt(t, step.hintText, step.dialogWorldOffset);
            else   hint?.ShowOverlay(step.hintText);
        }

        hintedOnce.Add(stepIndex);
    }

    int FindNextAvailableStepIndex(){
        for (int i = 0; i < loader.Loaded.steps.Length; i++){
            if (doneSteps.Contains(i)) continue;
            if (DependenciesMet(i)) return i;
        }
        return -1;
    }

    Transform ResolveSpeaker(string speakerBinding){
        if (string.IsNullOrEmpty(speakerBinding)) return null;
        if (loader.boundTransforms != null && loader.boundTransforms.TryGetValue(speakerBinding, out var tr))
            return tr;
        return null;
    }

    private IEnumerator Victory(LevelDef level, float delay){
        yield return new WaitForSeconds(delay);
        victoryPanel.gameObject.SetActive(true);
        victoryPanel.UpdateUI(level);
    }

    public void OnClickNextLevel(){ LevelManager.I.LoadNextLevel(); }

    void SetOverlayBlock(bool block){
        if (!canvasOverlay) return;
        var cg = canvasOverlay.GetComponent<CanvasGroup>();
        if (!cg) cg = canvasOverlay.gameObject.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = block;
        cg.interactable   = block;
        cg.alpha          = block ? 1f : 0f;
    }

    IEnumerator MoveOverTime(Transform t, Vector3 to, float dur, float delay){
        yield return new WaitForSeconds(delay);
        Vector3 from = t.position; float t01 = 0f;
        while (t01 < 1f){
            t01 += Time.deltaTime / dur;
            t.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0,1,t01));
            yield return null;
        }
    }

    public void LoadLevelSelect(){
        SceneManager.LoadScene(levelSelectScene, LoadSceneMode.Single);
    }
    
    System.Collections.IEnumerator ShowConfirmThenOpen(int stepIndex, string bindingId, string galleryKey){
        // Lấy preview từ registry: LevelAsset → background
        Sprite preview = null;
        if (tapRegistry){
            var lv = tapRegistry.Get(galleryKey);
            if (lv) preview = lv.background;
        }

        if (confirmTapPanel){
            SetOverlayBlock(true); // chặn click xuống dưới
            bool decided = false, ok = false;
            confirmTapPanel.Show(preview, galleryKey,
                onPlay: ()=>{ ok = true; decided = true; },
                onCancel: ()=>{ ok = false; decided = true; });
            while (!decided) yield return null;
            confirmTapPanel.Hide();
            SetOverlayBlock(false);

            if (!ok){ busy = false;
                SetOverlayBlock(true);
                yield break; }
        }

        // Người chơi chọn Play → mở mini-tap như hiện tại
        if (galleryLoader != null){
            SetOverlayBlock(false);
            galleryLoader.Open(galleryKey, success => {
                if (success) ProceedStep(stepIndex, bindingId);
                busy = false;
                SetOverlayBlock(true);
            });
        } else {
            ProceedStep(stepIndex, bindingId);
            busy = false;
        }
    }
}


public interface ITapGallery
{
    // Mở mini-game theo một "key" và callback khi hoàn thành   
    void Open(string unlockKey, System.Action<bool> onComplete);
    // Ẩn/đóng mini-game nếu cần
    void Close();
}

public static class PrankLevelRuntime {
    public static PrankLevelAsset NextLevel; // set từ màn chọn level
}