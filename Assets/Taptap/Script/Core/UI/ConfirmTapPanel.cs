using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TapTap {
    public class ConfirmTapPanel : MonoBehaviour {
        [Header("UI")]
        public CanvasGroup cg;           // gán CanvasGroup của panel gốc
        public Image previewImage;       // ảnh preview (Aspect Fit)
        public TMP_Text  titleText;          // tuỳ chọn
        public Button btnPlay;
        public Button btnCancel;

        [Header("Visual")]
        public Material silhouetteMat;   // material dùng shader "UI/SilhouetteByAlpha"
        public Color silhouetteColor = new(0.55f,0.55f,0.55f,1);

        Action _onPlay, _onCancel;
        Material _runtimeMat;

        void Awake(){
            if (btnPlay)   btnPlay.onClick.AddListener(()=>_onPlay?.Invoke());
            if (btnCancel) btnCancel.onClick.AddListener(()=>{ _onCancel?.Invoke(); Hide(); });
            HideImmediate();
        }
        void OnDestroy(){ if (_runtimeMat) Destroy(_runtimeMat); }
        private void OnEnable()
        {
            TapTarget.GlobalBlocked = true;
        }

        private void OnDisable()
        {
            TapTarget.GlobalBlocked = false;
        }
        public void Show(Sprite preview, string title, Action onPlay, Action onCancel){
            _onPlay   = onPlay;
            _onCancel = onCancel;

            if (titleText) titleText.text = string.IsNullOrEmpty(title) ? "Play" : title;

            if (previewImage){
                previewImage.sprite = preview;
                previewImage.SetSpriteFitSize(preview, 360, 360);
                // clone 1 bản material runtime để đổi màu mà không đụng asset
                if (silhouetteMat){
                    if (_runtimeMat == null) _runtimeMat = new Material(silhouetteMat);
                    _runtimeMat.SetColor("_Color", silhouetteColor);
                    previewImage.material = _runtimeMat;
                }
                previewImage.color = Color.white;
            }

            gameObject.SetActive(true);
            StartCoroutine(FadeTo(1, true));
        }

        public void Hide(){ StartCoroutine(FadeTo(0, false)); }
        public void HideImmediate(){
            if (cg){ cg.alpha = 0; cg.blocksRaycasts = false; cg.interactable = false; }
            gameObject.SetActive(false);
        }

        IEnumerator FadeTo(float a, bool enable){
            if (cg){
                cg.blocksRaycasts = enable; cg.interactable = enable;
                float t=0, start=cg.alpha, dur=0.15f;
                while (t<1){ t += Time.unscaledDeltaTime/dur; cg.alpha = Mathf.Lerp(start, a, t); yield return null; }
                cg.alpha = a;
            }
            if (!enable) gameObject.SetActive(false);
        }
    }
}
