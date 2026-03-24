// Assets/_Prank/Runtime/UI/PrankNoticeUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace TapTap {
    public class PrankNoticeUI : MonoBehaviour {
        [Header("Refs")]
        public RectTransform panel;         // khung notice trượt ra/vào (đặt bên trong Canvas)
        public CanvasGroup   group;         // để fade/enable raycast khi hiện
        public Button        openButton;    // nút nhỏ bám cạnh trái màn
        public Button        closeButton;   // nút X trên panel
        public TMP_Text      titleText;     // tên màn
        public TMP_Text      objectiveText; // mục tiêu màn

        [Header("Motion")]
        public float showDuration = 3f;     // tự ẩn sau X giây
        public float animTime = 0.25f;      // thời gian trượt
        public Vector2 hiddenPos = new Vector2(-520f, 0f);  // anchoredPosition khi ẩn (lệch trái)
        public Vector2 shownPos  = new Vector2(  16f, 0f);  // anchoredPosition khi hiện (sát mép trái safe-area)
        public bool autoShowOnEnable = true;

        Coroutine coAnim;
        Coroutine coAutoHide;

        void Reset(){
            if (!panel) panel = GetComponent<RectTransform>();
            if (!group) group = GetComponent<CanvasGroup>();
        }

        void Awake(){
            if (!panel) panel = GetComponent<RectTransform>();
            if (!group) group = GetComponent<CanvasGroup>();
            if (openButton)  openButton.onClick.AddListener(OnClickOpen);
            if (closeButton) closeButton.onClick.AddListener(OnClickClose);
        }

        void OnEnable(){
            // về trạng thái ẩn + auto-show nếu cần
            SetHiddenInstant();
            if (autoShowOnEnable) ShowTemporarily();
        }

        // ======= Public API =======
        public void SetContent(string levelTitle, string objective){
            if (titleText)     titleText.text     = levelTitle ?? "";
            if (objectiveText) objectiveText.text = string.IsNullOrEmpty(objective) ? "" : objective;
        }

        // hiện rồi tự ẩn sau showDuration
        public void ShowTemporarily(){
            Show();
            if (coAutoHide != null) StopCoroutine(coAutoHide);
            coAutoHide = StartCoroutine(AutoHideAfter(showDuration));
        }

        public void Show(){
            if (coAnim != null) StopCoroutine(coAnim);
            coAnim = StartCoroutine(AnimateTo(shownPos, 1f, true));
        }

        public void Hide(){
            if (coAnim != null) StopCoroutine(coAnim);
            if (coAutoHide != null) { StopCoroutine(coAutoHide); coAutoHide = null; }
            coAnim = StartCoroutine(AnimateTo(hiddenPos, 0f, false));
        }

        // ======= Buttons =======
        void OnClickOpen(){
            ShowTemporarily();
        }

        void OnClickClose(){
            Hide();
        }

        // ======= Internals =======
        void SetHiddenInstant(){
            panel.anchoredPosition = hiddenPos;
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
        }

        IEnumerator AutoHideAfter(float seconds){
            yield return new WaitForSeconds(seconds);
            Hide();
        }

        IEnumerator AnimateTo(Vector2 targetPos, float targetAlpha, bool enableRaycast){
            // enable raycast ngay khi mở
            group.blocksRaycasts = true;
            group.interactable = true;

            Vector2 startPos = panel.anchoredPosition;
            float startAlpha = group.alpha;
            float t = 0f;

            while (t < animTime){
                t += Time.unscaledDeltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / animTime);
                panel.anchoredPosition = Vector2.Lerp(startPos, targetPos, k);
                group.alpha = Mathf.Lerp(startAlpha, targetAlpha, k);
                yield return null;
            }
            panel.anchoredPosition = targetPos;
            group.alpha = targetAlpha;

            // khi ẩn xong thì tắt raycast để không chặn HUD
            if (Mathf.Approximately(targetAlpha, 0f)){
                group.blocksRaycasts = false;
                group.interactable = false;
            }
            coAnim = null;
        }
    }
}
