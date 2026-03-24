using UnityEngine;
using UnityEngine.EventSystems;

namespace TapTap {
    public class InputController : MonoBehaviour {
        public Camera cam;
        public BoardController board;

        [Header("Only raycast tiles")]
        public LayerMask tilesMask = ~0;   // gán trong Inspector: chỉ chọn layer Tiles
        public Canvas prankThresholdCanvas;

        [Header("Tap Detection")]
        [Tooltip("Thời gian tối đa để coi là tap (giây).")]
        public float maxTapTime = 0.25f;
        [Tooltip("Quãng đường di chuyển tối đa để coi là tap (pixel).")]
        public float maxTapMove = 12f;
        
        [Header("HUD canvases có UI tương tác (Button/Scroll/Input...)")]
        public UnityEngine.UI.GraphicRaycaster[] hudRaycasters;

        // trạng thái con trỏ dùng chung cho touch/mouse
        bool   pointerDown;
        Vector2 pointerDownPos;
        float   pointerDownTime;

        int _lastTapFrame = -1;

        void Awake() { if (!cam) cam = Camera.main; }

        void Update() {
            if (!board || board.inputLocked) return;

            // ==== TOUCH PATH (mobile & một số emulator) ====
            if (Input.touchCount > 0) {
                var t = Input.GetTouch(0);

                // bắt đầu: ghi dấu
                if (!pointerDown && (t.phase == TouchPhase.Began || t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)) {
                    pointerDown = true;
                    pointerDownPos = t.position;
                    pointerDownTime = Time.unscaledTime;
                }

                // kết thúc: đánh giá tap
                if (pointerDown && (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)) {
                    var dt = Time.unscaledTime - pointerDownTime;
                    var move = (t.position - pointerDownPos).sqrMagnitude;
                    if (dt <= maxTapTime && move <= maxTapMove * maxTapMove) {
                        TryTap(t.position);
                    }
                    pointerDown = false;
                }

                return; // đã xử lý touch → không rơi xuống mouse path
            }

#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
            // ==== MOUSE PATH (PC & nhiều emulator bơm chuột) ====
            if (!pointerDown && Input.GetMouseButtonDown(0)) {
                pointerDown = true;
                pointerDownPos = (Vector2)Input.mousePosition;
                pointerDownTime = Time.unscaledTime;
            }
            if (pointerDown && Input.GetMouseButtonUp(0)) {
                var upPos = (Vector2)Input.mousePosition;
                var dt = Time.unscaledTime - pointerDownTime;
                var move = (upPos - pointerDownPos).sqrMagnitude;
                if (dt <= maxTapTime && move <= maxTapMove * maxTapMove) {
                    TryTap(upPos);
                }
                pointerDown = false;
            }
#endif
        }

        void TryTap(Vector2 screenPos) {
            // Nếu tap vào UI (canvas có ưu tiên cao hơn hoặc canvas overlay có marker) → bỏ qua
            if (UIRaycastFilter.IsPointerOverHigherUI(
                    screenPos,
                    prankThresholdCanvas,
                    allowOverlay: true,
                    requireMarker: true))
                return;
            if (HUDRaycastBlocker.ShouldBlockGameplayTap(screenPos, hudRaycasters))
                return;
            // chống double-call cùng frame
            if (Time.frameCount == _lastTapFrame) return;
            _lastTapFrame = Time.frameCount;

            if (!board || board.inputLocked) return;

            // raycast 2D theo layer Tiles
            var world = cam.ScreenToWorldPoint(screenPos);

            var filter = new ContactFilter2D { useLayerMask = true, layerMask = tilesMask };
            Collider2D[] hits = new Collider2D[4];
            int n = Physics2D.OverlapPoint(world, filter, hits);
            if (n <= 0) return;

            TileView tv = null;
            for (int i = 0; i < n; i++) {
                tv = hits[i].GetComponent<TileView>();
                if (tv) break;
            }
            if (!tv) return;

            if (board.CanRemove(tv.r, tv.c)) {
                board.Remove(tv.r, tv.c);
                SoundManager.I?.TapRight();
            } else {
                tv.transform.localScale = Vector3.one * (board ? board.transform.localScale.x : 1f) * 1.05f;
                tv.Pulse();
                board.ReportWrongAction();
                SoundManager.I?.TapWrong();
            }
        }
    }
}
