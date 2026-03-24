using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace TapTap {
    public class SevenDayRewardPopup : MonoBehaviour {
        [Header("Refs")]
        public CanvasGroup group;
        public TMP_Text titleText;        
        public TMP_Text bodyText;         
        public Button claimButton;      
        public Button claimX2Button;    
        public Button closeButton;

        // 👇 THÊM CÁI NÀY: Danh sách 7 ô quà
        [Header("Day Items")]
        public SevenDayItemUI[] dayItems; 

        [Header("Anim")]
        public float fade = 0.2f;

        SevenDayRewardManager mgr;
        bool open;

        void Awake(){
            if (group){ group.alpha = 0; group.blocksRaycasts = false; group.interactable = false; }
            if (claimButton) claimButton.onClick.AddListener(OnClickClaimNormal);
            if (claimX2Button) claimX2Button.onClick.AddListener(OnClickClaimX2); 
            if (closeButton) closeButton.onClick.AddListener(OnClickClose);
            gameObject.SetActive(false);
        }

        public void Open(SevenDayRewardManager manager, int dayIndex, int goldPerDay, int totalDays){
            mgr = manager;
            gameObject.SetActive(true);
            
            // Hiển thị text
            var dayHuman = Mathf.Clamp(dayIndex + 1, 1, totalDays);
            if (titleText) titleText.text = "Daily Reward";
            if (bodyText)  bodyText.text  = $"Today: +{goldPerDay} gold (Day {dayHuman}/{totalDays})";

            // Kiểm tra xem hôm nay đã nhận chưa
            bool claimedToday = mgr.HasClaimedToday();

            // Cập nhật trạng thái nút
            if (claimButton) claimButton.interactable = !claimedToday;
            if (claimX2Button) claimX2Button.interactable = !claimedToday;

            // 👇 CẬP NHẬT TRẠNG THÁI CÁC Ô (V, Xám, Sáng)
            UpdateDayItemsUI(dayIndex, claimedToday);

            StopAllCoroutines(); StartCoroutine(FadeTo(1f, true));
            open = true;
        }

        // Trong file SevenDayRewardPopup.cs

        void UpdateDayItemsUI(int currentIndex, bool claimedToday)
        {
            if (dayItems == null || dayItems.Length == 0) return;

            for (int i = 0; i < dayItems.Length; i++)
            {
                if (dayItems[i] == null) continue;

                if (i < currentIndex)
                {
                    dayItems[i].SetState(-1); // Quá khứ -> Dấu V
                }
                else if (i > currentIndex)
                {
                    dayItems[i].SetState(1);  // Tương lai -> Xám
                }
                else // i == currentIndex (Ngày hiện tại)
                {
                    if (claimedToday)
                    {
                        // 👇 SỬA DÒNG NÀY: Đổi từ 1 thành -1
                        // Cũ: dayItems[i].SetState(1);  (Bị đen/xám)
                        // Mới:
                        dayItems[i].SetState(-1); // Đã nhận rồi -> Hiện dấu V luôn!
                    }
                    else
                    {
                        dayItems[i].SetState(0); // Chưa nhận -> Sáng
                    }
                }
            }
        }

        void OnClickClaimNormal(){
            if (mgr == null || mgr.HasClaimedToday()) { Close(); return; }
            mgr.ClaimToday(isDouble: false); 
            // Refresh lại UI ngay lập tức để thấy dấu V hiện lên
            UpdateDayItemsUI(mgr.GetDayIndex(), true); 
            DisableButtons();
            Close();
        }

        void OnClickClaimX2(){
            if (mgr == null || mgr.HasClaimedToday()) { Close(); return; }
            if (AdManager.Instance != null) {
                AdManager.Instance.ShowRewarded(() => {
                    mgr.ClaimToday(isDouble: true);
                    // Refresh lại UI
                    UpdateDayItemsUI(mgr.GetDayIndex(), true);
                    DisableButtons();
                    Close();
                });
            } else {
                mgr.ClaimToday(isDouble: false); 
                Close();
            }
        }

        void DisableButtons() {
            if (claimButton) claimButton.interactable = false;
            if (claimX2Button) claimX2Button.interactable = false;
        }

        void OnClickClose(){ Close(); }
        void Close(){
            if (!open) return;
            open = false;
            StopAllCoroutines(); StartCoroutine(FadeTo(0f, false));
        }
        IEnumerator FadeTo(float target, bool show){
            if (show) { group.blocksRaycasts = true; group.interactable = true; }
            float start = group.alpha, t=0;
            while (t < fade){
                t += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(start, target, t/fade);
                yield return null;
            }
            group.alpha = target;
            if (!show){
                group.blocksRaycasts = false; group.interactable = false;
                gameObject.SetActive(false);
            }
        }
    }    
}