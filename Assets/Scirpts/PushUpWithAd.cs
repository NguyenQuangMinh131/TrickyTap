using UnityEngine;

public class PushUpWithAd : MonoBehaviour
{
    // Khoảng cách muốn đẩy lên (tính bằng Pixel)
    // Banner thường cao khoảng 150-200 pixel
    public float moveUpAmount = 200f; 

    private RectTransform rectTransform;
    private float originalY;
    private bool isMoved = false;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
        // Lưu vị trí ban đầu của nút
        originalY = rectTransform.anchoredPosition.y;

        // Kiểm tra ngay khi vào game
        CheckAndMove();
    }

    public void CheckAndMove()
    {
        if (AdManager.Instance != null)
        {
            // Nếu VẪN CÒN quảng cáo (Chưa mua gói No Ads)
            if (!AdManager.Instance.IsNoAds())
            {
                // Đẩy nút lên
                MoveUp();
            }
            else
            {
                // Đã mua rồi -> Trả về vị trí cũ
                MoveDown();
            }
        }
    }

    void MoveUp()
    {
        if (!isMoved)
        {
            Vector2 newPos = rectTransform.anchoredPosition;
            newPos.y = originalY + moveUpAmount; // Cộng thêm chiều cao vào Y
            rectTransform.anchoredPosition = newPos;
            isMoved = true;
        }
    }

    void MoveDown()
    {
        if (isMoved)
        {
            Vector2 newPos = rectTransform.anchoredPosition;
            newPos.y = originalY; // Trả về Y gốc
            rectTransform.anchoredPosition = newPos;
            isMoved = false;
        }
    }
}