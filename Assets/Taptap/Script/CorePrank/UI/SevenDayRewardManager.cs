using System;
using UnityEngine;

namespace TapTap {
    public class SevenDayRewardManager : MonoBehaviour {
        public static SevenDayRewardManager I { get; private set; }

        [Header("Config")]
        public int goldPerDay = 50;
        public int totalDays = 7;

        [Header("UI")]
        public SevenDayRewardPopup popup;   // kéo prefab popup vào đây

        // PlayerPrefs keys
        const string K_STARTED     = "seven_started_yyyyMMdd";
        const string K_LAST_CLAIM  = "seven_last_claim_yyyyMMdd";
        const string K_INDEX       = "seven_day_index";     // 0..6
        const string K_CLAIMS      = "seven_claims_count";  // số lần claim (để tham khảo)

        static bool s_ShownThisSession = false;

        void Awake(){
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this;
            DontDestroyOnLoad(gameObject);
            EnsureInit();
        }

        private void Start()
        {
            ShowIfDue();
        }

        void EnsureInit(){
            if (!PlayerPrefs.HasKey(K_STARTED)) {
                var today = TodayStr();
                PlayerPrefs.SetString(K_STARTED, today);
                PlayerPrefs.SetInt(K_INDEX, 0);
                PlayerPrefs.SetInt(K_CLAIMS, 0);
                PlayerPrefs.DeleteKey(K_LAST_CLAIM);
            }
        }

        string TodayStr() => DateTime.Now.ToString("yyyyMMdd");

        public bool HasClaimedToday(){
            var last = PlayerPrefs.GetString(K_LAST_CLAIM, "");
            return last == TodayStr();
        }

        public int GetDayIndex(){  // 0..6
            return Mathf.Clamp(PlayerPrefs.GetInt(K_INDEX, 0), 0, totalDays-1);
        }

        public void ShowIfDue(){
            if (s_ShownThisSession) return;         // chỉ 1 lần / session
            var receivedToday = HasClaimedToday();
            if (receivedToday) return;          // đã nhận hôm nay -> không hiện
            if (!popup) return;

            s_ShownThisSession = true;
            var idx = GetDayIndex();
            popup.Open(this, idx, goldPerDay, totalDays);
        }

        public void ShowManual()
        {
            if (!popup) return;
            var idx = GetDayIndex();
            // Lưu ý: Đoạn này logic cũ của bạn là idx-1, mình giữ nguyên nhé
            popup.Open(this, idx - 1, goldPerDay, totalDays);
        }

        // 👇 SỬA ĐOẠN NÀY: Thêm tham số isDouble
        public void ClaimToday(bool isDouble = false){
            if (HasClaimedToday()) return;

            // 1. Tính toán lượng vàng
            int finalReward = goldPerDay;
            if (isDouble)
            {
                finalReward *= 2; // Nhân đôi nếu xem quảng cáo
            }

            // 2. Cộng vàng
            if (DemoHintPaymentProvider.I != null)
                DemoHintPaymentProvider.I.AddGold(finalReward);

            Debug.Log($"Đã nhận thưởng ngày: {finalReward} vàng (X2: {isDouble})");

            // 3. Cập nhật tiến độ (Giữ nguyên logic cũ)
            var idx = GetDayIndex();
            idx = (idx + 1) % totalDays;
            PlayerPrefs.SetInt(K_INDEX, idx);
            PlayerPrefs.SetInt(K_CLAIMS, PlayerPrefs.GetInt(K_CLAIMS,0) + 1);
            PlayerPrefs.SetString(K_LAST_CLAIM, TodayStr());
        }
        // -----------------------------------------------------
        // 👇 THÊM ĐOẠN NÀY ĐỂ RESET DỮ LIỆU
        // -----------------------------------------------------
        
        [ContextMenu("🔴 RESET: Về Ngày 1 + 0 Vàng")]
        public void ResetAllData()
        {
            // 1. Xóa dữ liệu ngày điểm danh
            PlayerPrefs.DeleteKey(K_STARTED);
            PlayerPrefs.DeleteKey(K_LAST_CLAIM);
            PlayerPrefs.DeleteKey(K_INDEX);
            PlayerPrefs.DeleteKey(K_CLAIMS);

            // 2. Xóa Vàng
            // (Lưu ý: Bạn phải biết chính xác Key lưu vàng của bạn là gì)
            // Nếu dùng DemoHintPaymentProvider, thường nó lưu vào PlayerPrefs.
            // Ví dụ ở đây mình thử xóa các key phổ biến, bạn check lại code lưu vàng nhé:
            PlayerPrefs.DeleteKey("gold"); 
            PlayerPrefs.DeleteKey("currency");
            PlayerPrefs.DeleteKey("TOTAL_GOLD"); 

            // Lưu lại
            PlayerPrefs.Save();
            
            // Reset biến check trong phiên chơi này
            s_ShownThisSession = false;

            Debug.Log("✅ Đã Reset! Hãy tắt game bật lại để thấy hiệu quả.");
        }
        // ---------------------------------------------------------
        // 👇 CODE CHEAT ĐỂ TEST (Dán vào cuối file Manager)
        // ---------------------------------------------------------

        [ContextMenu("⏩ SKIP: Qua ngày hôm sau (Thông minh)")]
        public void CheatSkipNextDay()
        {
            // Kiểm tra xem hôm nay đã bấm nhận chưa
            if (HasClaimedToday())
            {
                // TRƯỜNG HỢP 1: Đã nhận quà rồi
                // Lúc nhận quà code đã tự tăng Index lên rồi, nên giờ chỉ cần xóa cái chặn thời gian thôi
                PlayerPrefs.DeleteKey(K_LAST_CLAIM);
                Debug.Log("Logic: Đã nhận quà -> Chỉ xóa chặn ngày (Mở khóa ngày tiếp theo).");
            }
            else
            {
                // TRƯỜNG HỢP 2: Chưa nhận quà mà muốn bỏ qua luôn
                // Tăng Index lên 1 đơn vị
                int current = GetDayIndex();
                int nextDay = (current + 1) % totalDays;
                PlayerPrefs.SetInt(K_INDEX, nextDay);
                
                // Xóa chặn thời gian
                PlayerPrefs.DeleteKey(K_LAST_CLAIM);
                Debug.Log($"Logic: Chưa nhận quà -> Buộc nhảy index từ {current + 1} sang {nextDay + 1}.");
            }

            PlayerPrefs.Save();
            
            // Reset để Popup hiện lại được ngay
            s_ShownThisSession = false; 
        }
    }
    
}