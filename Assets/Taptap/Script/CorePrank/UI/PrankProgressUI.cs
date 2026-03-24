// Assets/_Prank/Runtime/UI/PrankProgressUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace TapTap {
    public class PrankProgressUI : MonoBehaviour {
        [Header("Refs")]
        public TMP_Text label;         // ví dụ: "3 / 7"
        public Image fill;             // Image kiểu Filled, FillMethod = Horizontal
        public Slider sliderOptional;  // tuỳ chọn: nếu dùng Slider thay cho Image

        [Header("Anim")]
        public bool animateFill = true;
        public float fillSpeed = 6f;   // càng lớn càng nhanh

        int total = 1;
        int current = 0;
        float target01 = 0f;

        public void SetTotal(int totalSteps){
            total = Mathf.Max(1, totalSteps);
            SetCurrent(current); // refresh
        }

        public void SetCurrent(int currentSteps){
            current = Mathf.Clamp(currentSteps, 0, total);
            target01 = (float)current / total;

            if (label) label.text = $"{current} / {total}";
            if (!animateFill){
                if (fill) fill.fillAmount = target01;
                if (sliderOptional) sliderOptional.value = target01;
            }
        }

        void Update(){
            if (!animateFill) return;
            if (fill){
                fill.fillAmount = Mathf.MoveTowards(fill.fillAmount, target01, fillSpeed * Time.deltaTime);
            }
            if (sliderOptional){
                sliderOptional.value = Mathf.MoveTowards(sliderOptional.value, target01, fillSpeed * Time.deltaTime);
            }
        }
    }
}