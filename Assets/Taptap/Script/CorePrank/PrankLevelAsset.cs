// Assets/_Prank/Data/PrankLevelAsset.cs  (bổ sung/ghi đè struct step)

using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Prank/LevelAsset", fileName = "PrankLevel")]
public class PrankLevelAsset : ScriptableObject
{
    [Header("Presentation")]
    public string levelTitle;          // "Kéo bạn khỏi vực"
    [TextArea] public string levelObjective;
    [Header("Level delay")]
    public float finishDelay = 1f;
    [Header("Scene Content")]
    public GameObject environmentPrefab;
    public GameObject characterPrefab;
    public Vector3 characterSpawn = Vector3.zero;

    [Header("Camera (optional)")]
    public float camMinOrtho = 3f, camMaxOrtho = 20f;
    public float camPadding = 0.5f;                 // nới biên theo world units
    public string backgroundBindingId = "background"; // BindingId của BG (nếu có)

    [Header("Logic")]
    [ListDrawerSettings(ShowFoldout = true, Expanded = false, DraggableItems = true, ListElementLabelName = "bindingId")]
    public PrankStepDef[] steps;
    public string finishAnimTrigger = "ExitRoom";
    public AudioClip bgm;
    
    [Header("Paid Hint Defaults (level-wide)")]
    public bool  preferItemOverGold = true;
    public string defaultHintItemId = "hint_ticket";
    public int    defaultHintItemCost = 1;
    public int    defaultHintGoldCost = 50;
    
    [System.Serializable] public class PrankStepDef {
        public string bindingId;          // object cần tap cho step
        public bool useTapGallery;
        public string galleryKey;
        public string characterAnimTrigger;
        public AudioClip sfxOnComplete;   public float sfxVolume;

        // === NÂNG CẤP: nhiều thao tác hình ảnh/di chuyển trên NHIỀU đối tượng ===
        public VisualOp[] visualOps;      // áp ngay khi step hoàn tất
        public MoveOp[]   moveOps;        // di chuyển object (nhân vật/đồ vật/…)
        // NEW:
        [Tooltip("Step hoàn tất một lần rồi thôi (mặc định true)")]
        public bool oneShot;
        public int[] dependsOn;
        
        [Header("UX: Dialog & Hint")]
        [TextArea] public string dialogBefore;     // thoại trước khi thực hiện op
        [TextArea] public string dialogAfter;      // thoại sau khi hoàn tất op
        public string dialogSpeakerBindingId;      // nói ở vị trí actor nào (mặc định = bindingId)
        public Vector3 dialogWorldOffset;          // offset nhẹ bong bóng
        public AudioClip voice;
        public bool showDialogBefore = false;
        public bool showDialogAfter  = true;
        
        [Header("Paid Hint (per-step override)")]
        public bool  enablePaidHint;    // step này có hỗ trợ hint không
        [TextArea] public string hintText;     // nội dung hint (đã có trước)
        public bool  showHintOnce = false;      // đã hint rồi thì thôi
        public string hintItemIdOverride;      // ưu tiên tiêu item này (nếu rỗng → dùng default của level)
        public int    hintItemCostOverride;
        public int    hintGoldCostOverride; // -1 = dùng default level
    }
    
    [Header("Level UX (tuỳ chọn)")]
    [TextArea] public string introDialog;
    [TextArea] public string outroDialog;
    public string defaultSpeakerBindingId;

    public enum VisualOpType { SwapSprite, Tint, Flip, Sorting, SetActive, EnableCollider, DelayAction }

    [System.Serializable] public struct VisualOp {
        public string targetBindingId;    // đối tượng nào
        public string slotName;           // slot nào (VisualSlots)
        public VisualOpType op;
        public Sprite sprite;             // cho SwapSprite
        public Color color;               // cho Tint
        public bool flipX, flipY;         // cho Flip
        public bool enableCollider;
        public string sortingLayer;       // cho Sorting
        public int sortingOrder;
        public bool setActive;            // cho SetActive
        public bool use;                  // bật/tắt op (cho tiện thử nghiệm)
        public float delay;
        public VisualOpType childOpType;
    }

    [System.Serializable] public struct MoveOp {
        public string targetBindingId;    // đối tượng nào
        public Vector3 targetPosition;    // world pos
        public float duration;            // giây
        public float delay;
        public bool use;                  // bật/tắt
    }
}
