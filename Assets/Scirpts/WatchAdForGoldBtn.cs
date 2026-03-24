using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class WatchAdForGoldBtn : MonoBehaviour
{
    [Header("UI Refs")]
    public Button btnWatchAd;       // Kéo nút xem quảng cáo vào đây
    public TMP_Text txtProgress;    // Kéo cái Text hiển thị số lần (0/5) vào đây

    [Header("Config")]
    public int maxDailyViews = 5;   // Giới hạn 5 lần/ngày
    public int goldAmount = 50;     // Thưởng 50 vàng

    // Key lưu dữ liệu
    private const string KEY_DATE = "AdGold_LastDate";
    private const string KEY_COUNT = "AdGold_ViewCount";

    void Start()
    {
        if (btnWatchAd != null)
        {
            btnWatchAd.onClick.AddListener(OnWatchAdClick);
        }

        CheckDailyReset();
        UpdateUI();
    }

    private void CheckDailyReset()
    {
        string lastDate = PlayerPrefs.GetString(KEY_DATE, "");
        string today = DateTime.Now.ToString("yyyyMMdd");

        // Nếu ngày lưu khác ngày hôm nay -> Reset về 0
        if (lastDate != today)
        {
            PlayerPrefs.SetString(KEY_DATE, today);
            PlayerPrefs.SetInt(KEY_COUNT, 0);
            PlayerPrefs.Save();
        }
    }

    private int GetCurrentCount()
    {
        return PlayerPrefs.GetInt(KEY_COUNT, 0);
    }

    private void UpdateUI()
    {
        int current = GetCurrentCount();

        // Cập nhật Text: (1/5)
        if (txtProgress != null)
        {
            txtProgress.text = $"({current}/{maxDailyViews})";
        }

        // Nếu xem đủ rồi thì tắt nút đi
        if (current >= maxDailyViews)
        {
            if (btnWatchAd != null) btnWatchAd.interactable = false;
        }
        else
        {
            if (btnWatchAd != null) btnWatchAd.interactable = true;
        }
    }

    private void OnWatchAdClick()
    {
        if (GetCurrentCount() >= maxDailyViews) return;

        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowRewarded(() =>
            {
                // --- SỬA ĐOẠN NÀY ---
                
                // Xóa chữ "TapTap." đi, chỉ gọi tên class thôi
                if (DemoHintPaymentProvider.I != null)
                {
                    DemoHintPaymentProvider.I.AddGold(goldAmount);
                }
                else
                {
                    Debug.Log($"Cộng {goldAmount} vàng (Chưa có CurrencyManager)");
                }

                // --------------------

                // 2. Tăng số lần đã xem
                int current = GetCurrentCount();
                PlayerPrefs.SetInt(KEY_COUNT, current + 1);
                PlayerPrefs.Save();

                // 3. Cập nhật UI
                UpdateUI();
            });
        }
    }
    
    // Hàm test reset để bạn thử nghiệm (Chuột phải vào script chọn Reset)
    [ContextMenu("Reset Daily Count")]
    public void TestReset()
    {
        PlayerPrefs.DeleteKey(KEY_DATE);
        PlayerPrefs.DeleteKey(KEY_COUNT);
        Debug.Log("Đã reset lượt xem để test!");
        CheckDailyReset();
        UpdateUI();
    }
}