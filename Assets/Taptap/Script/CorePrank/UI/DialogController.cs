// Assets/_Prank/Runtime/UI/DialogController.cs  (bản rút gọn, chỉ phần liên quan safe area)
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace TapTap {
    public class DialogController : MonoBehaviour {
        [Header("Refs")]
        public CanvasGroup group;
        public TMP_Text text;
        public RectTransform bubble;           // panel thoại (không tail)
        public Camera worldCam;

        [Header("Safe Area")]
        public RectTransform safeAreaRoot;     // kéo SafeAreaRoot vào đây
        public Vector2 safePadding = new Vector2(16f, 16f); // đệm trong

        [Header("Anim")]
        public float fade = 0.25f;
        public float autoHide = 2.5f;

        Transform followTarget;
        Vector3   followOffset;
        bool _isShowing;

        Canvas _canvas;

        void Awake(){
            if (!worldCam) worldCam = Camera.main;
            _canvas = GetComponentInParent<Canvas>();
            if (group) { group.alpha = 0f; group.blocksRaycasts = false; group.interactable = false; }
        }

        public void ShowOverlay(string msg, float duration = -1f){
            followTarget = null;
            if (text) text.text = msg;
            StopAllCoroutines();
            StartCoroutine(ShowRoutine(duration > 0 ? duration : autoHide));
        }

        public void ShowAt(Transform worldTarget, string msg, Vector3 worldOffset, float duration = -1f){
            if (!worldCam) worldCam = Camera.main;
            followTarget = worldTarget;
            followOffset = worldOffset;
            if (text) text.text = msg;
            StopAllCoroutines();
            StartCoroutine(ShowRoutine(duration > 0 ? duration : autoHide));
        }

        System.Collections.IEnumerator ShowRoutine(float duration){
            _isShowing = true;
            if (group){ group.blocksRaycasts = true; group.interactable = true; }
            yield return FadeTo(1f);

            float t = 0f;
            while (t < duration && _isShowing){
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            if (_isShowing) yield return FadeTo(0f);
            _isShowing = false;
            if (group){ group.blocksRaycasts = false; group.interactable = false; }
        }

        System.Collections.IEnumerator FadeTo(float target){
            float start = group ? group.alpha : 0f;
            float tt = 0;
            while (tt < fade){
                tt += Time.unscaledDeltaTime;
                float k = tt / fade;
                if (group) group.alpha = Mathf.Lerp(start, target, k);
                yield return null;
            }
            if (group) group.alpha = target;
        }

        void LateUpdate(){
            /*if (!_isShowing || bubble == null) return;

            // 1) Tính screen pos
            Vector3 screenPos;
            if (followTarget && worldCam){
                Vector3 world = followTarget.position + followOffset;
                screenPos = worldCam.WorldToScreenPoint(world);
            } else {
                // overlay mặc định: giữ nguyên vị trí hiện tại
                screenPos = bubble.position;
            }

            // 2) Clamp vào Safe Area
            screenPos = ClampToSafeAreaScreen(screenPos, bubble);

            // 3) gán
            bubble.position = screenPos;*/
        }

        Vector3 ClampToSafeAreaScreen(Vector3 screenPos, RectTransform uiRect){
            if (safeAreaRoot == null) return screenPos;

            // Screen rect của SafeAreaRoot
            var safeWorldCorners = new Vector3[4];
            safeAreaRoot.GetWorldCorners(safeWorldCorners);
            float left   = safeWorldCorners[0].x + safePadding.x;
            float bottom = safeWorldCorners[0].y + safePadding.y;
            float right  = safeWorldCorners[2].x - safePadding.x;
            float top    = safeWorldCorners[2].y - safePadding.y;

            // Kích thước bubble tính theo pixel (Overlay)
            Rect pixelRect = RectTransformUtility.PixelAdjustRect(uiRect, _canvas);
            float halfW = pixelRect.width  * 0.5f;
            float halfH = pixelRect.height * 0.5f;

            screenPos.x = Mathf.Clamp(screenPos.x, left  + halfW, right - halfW);
            screenPos.y = Mathf.Clamp(screenPos.y, bottom + halfH, top   - halfH);
            return screenPos;
        }
    }
}
