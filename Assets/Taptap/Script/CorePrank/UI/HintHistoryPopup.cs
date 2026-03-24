// Assets/_Prank/Runtime/UI/HintHistoryPopup.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;

namespace TapTap {
    [System.Serializable]
    public struct HintRecord {
        public int stepIndex;
        public string bindingId;
        public string text;
        public System.DateTime time;
    }

    public class HintHistoryPopup : MonoBehaviour {
        [Header("Refs")]
        public CanvasGroup group;
        public TMP_Text headerText;
        public TMP_Text currentTitle;
        public TMP_Text currentBody;
        public RectTransform contentRoot;    // ScrollView/Viewport/Content
        public GameObject historyItemPrefab;
        public Button closeButton;

        [Header("Anim")]
        public float fadeTime = 0.2f;

        readonly List<GameObject> _pool = new();

        void Awake(){
            if (group){ group.alpha = 0f; group.blocksRaycasts = false; group.interactable = false; }
            if (closeButton) closeButton.onClick.AddListener(()=> Hide());
        }

        public void Show(string currentStepLabel, string currentHint, IReadOnlyList<HintRecord> history){
            ClearList();

            if (headerText) headerText.text = "Hint";
            if (currentTitle) currentTitle.text = currentStepLabel;     // "Bước hiện tại"
            if (currentBody)  currentBody.text  = string.IsNullOrEmpty(currentHint) ? "(No Hint for this Step)" : currentHint;

            if (history != null){
                for (int i = 0; i < history.Count; i++){
                    var it = history[i];
                    var go = Instantiate(historyItemPrefab, contentRoot);
                    _pool.Add(go);
                    var tms = go.GetComponentsInChildren<TMP_Text>(true);
                    // giả định tms[0] = Title, tms[1] = Body
                    if (tms.Length > 0) tms[0].text = $"Step #{it.stepIndex+1} ({it.bindingId})";
                    if (tms.Length > 1) tms[1].text = it.text;
                }
            }

            StopAllCoroutines();
            StartCoroutine(Fade(1f, true));
        }

        public void Hide(){
            StopAllCoroutines();
            StartCoroutine(Fade(0f, false));
        }

        IEnumerator Fade(float to, bool show){
            if (group){
                //if (show) { gameObject.SetActive(true); }
                float from = group.alpha;
                float t=0;
                while (t < fadeTime){
                    t += Time.unscaledDeltaTime;
                    group.alpha = Mathf.Lerp(from, to, t/fadeTime);
                    yield return null;
                }
                group.alpha = to;
                group.blocksRaycasts = show;
                group.interactable = show;
                //if (!show) gameObject.SetActive(false);
            }
        }

        void ClearList(){
            for (int i = 0; i < _pool.Count; i++){
                if (_pool[i]) Destroy(_pool[i]);
            }
            _pool.Clear();
        }
    }
}
