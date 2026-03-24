using UnityEngine;
using UnityEngine.UI;

public class NoAdsButton : MonoBehaviour
{
    public HomeSceneManager homeManager; 
    private Button btn;

    void Start()
    {
        btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(OnBuyClick);
        }

        // Nếu mua rồi thì ẩn nút này đi luôn
        CheckStatus();
    }

    void CheckStatus()
    {
        if (AdManager.Instance != null && AdManager.Instance.IsNoAds())
        {
            gameObject.SetActive(false);
        }
    }

    void OnBuyClick()
    {
        if (AdManager.Instance != null)
        {
            // 1. Kích hoạt chế độ No Ads
            AdManager.Instance.BuyNoAds();

            // 2. 👇 QUAN TRỌNG: Tìm cái nút đang bị đẩy lên và bảo nó tụt xuống
            PushUpWithAd[] allButtons = FindObjectsOfType<PushUpWithAd>();
            foreach (var btn in allButtons)
            {
                btn.CheckAndMove(); // Gọi hàm kiểm tra lại vị trí
            }
            
            // 3. Nếu bạn đang dùng logic co giãn màn hình cũ thì cập nhật luôn
            if (homeManager != null)
            {
                homeManager.enabled = false;
                homeManager.enabled = true;
            }

            // 4. Ẩn nút mua hàng đi
            gameObject.SetActive(false);
            
            Debug.Log("Mua thành công! Các nút đã về vị trí cũ.");
        }
    }
}