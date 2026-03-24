using UnityEngine;
using UnityEngine.UI;

namespace TapTap {
    public class SevenDayItemUI : MonoBehaviour {
        [Header("Refs")]
        public GameObject checkmarkObj; // Kéo cái hình dấu tích V màu xanh vào đây
        public GameObject lockObj;      // (Tùy chọn) Kéo cái lớp phủ màu xám vào đây (nếu có)
        public Image bgImage;           // Kéo cái hình nền của ô quà vào đây
        public CanvasGroup group;       // (Khuyên dùng) Kéo CanvasGroup để làm mờ cả ô

        // Hàm này sẽ được Popup gọi để cập nhật giao diện
        public void SetState(int state) {
            // state: -1 = Đã nhận, 0 = Hôm nay (Sáng), 1 = Tương lai (Xám/Khóa)

            if (state == -1) { 
                // --- TRẠNG THÁI: ĐÃ NHẬN ---
                if(checkmarkObj) checkmarkObj.SetActive(true); // Hiện dấu V
                if(lockObj) lockObj.SetActive(false);
                
                // Vẫn để sáng hoặc hơi tối tùy bạn (ở đây mình để sáng bình thường)
                if(bgImage) bgImage.color = Color.white; 
                if(group) group.alpha = 1f; 
            } 
            else if (state == 0) { 
                // --- TRẠNG THÁI: HÔM NAY (ĐƯỢC NHẬN) ---
                if(checkmarkObj) checkmarkObj.SetActive(false); // Chưa nhận nên tắt V
                if(lockObj) lockObj.SetActive(false);

                // Làm sáng lên nổi bật
                if(bgImage) bgImage.color = Color.white; 
                if(group) group.alpha = 1f; 
            }
            else { 
                // --- TRẠNG THÁI: TƯƠNG LAI (CHƯA ĐẾN) ---
                if(checkmarkObj) checkmarkObj.SetActive(false);
                if(lockObj) lockObj.SetActive(true); // Hiện cái khóa/lớp phủ nếu có

                // Làm tối đi (Xám)
                if(bgImage) bgImage.color = Color.gray; 
                if(group) group.alpha = 0.6f; // Làm mờ đi một chút
            }
        }
    }
}