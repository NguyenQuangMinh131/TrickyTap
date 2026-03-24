// Assets/_Prank/Runtime/UI/HintController.cs
using UnityEngine;
using TMPro;
using System.Collections;

namespace TapTap {
    public class HintController : MonoBehaviour {
        public CanvasGroup group;
        public TMP_Text text;
        public RectTransform panel;
        public Camera worldCam;
        public float fade = 0.25f;
        public float showTime = 4f;

        Transform followTarget;
        Vector3   followOffset;

        public void ShowAt(Transform t, string msg, Vector3 worldOffset){
            if (!worldCam) worldCam = Camera.main;
            StopAllCoroutines();
            followTarget = t;
            followOffset = worldOffset;
            text.text = msg;
            StartCoroutine(ShowRoutine());
        }

        public void ShowOverlay(string msg){
            StopAllCoroutines();
            followTarget = null;
            text.text = msg;
            StartCoroutine(ShowRoutine());
        }

        void LateUpdate(){
            if (followTarget){
                Vector3 pos = followTarget.position + followOffset;
                Vector3 screen = worldCam.WorldToScreenPoint(pos);
                panel.position = screen;
            }
        }

        IEnumerator ShowRoutine(){
            yield return Fade(1f);
            yield return new WaitForSeconds(showTime);
            yield return Fade(0f);
        }

        IEnumerator Fade(float target){
            float start = group.alpha, t=0;
            while (t<fade){
                t += Time.deltaTime;
                group.alpha = Mathf.Lerp(start, target, t/fade);
                yield return null;
            }
            group.alpha = target;
        }
    }
}