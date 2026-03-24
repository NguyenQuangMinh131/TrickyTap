using UnityEngine;

public class HomeSceneManager : MonoBehaviour
{
    private static bool isFirstHomeSceneLoad = true;

    void OnEnable()
    {
        // Kiểm tra xem AdManager đã sẵn sàng chưa
        if (AdManager.Instance != null)
        {
            // 👇 THÊM DÒNG NÀY: Bắt buộc tải và hiện Banner ngay khi vào Home
            AdManager.Instance.LoadBanner(); 
            
            // Hiện MREC
            // AdManager.Instance.ShowMrec(); 

            // App Open (Chỉ chạy 1 lần)
            // if (isFirstHomeSceneLoad)
            // {
            //     Debug.Log("First time loading HomeScene. Showing AppOpen Ad.");
            //     AdManager.Instance.ShowAppOpenAdIfAvailable();
            //     isFirstHomeSceneLoad = false;
            // }
        }
    }

    void OnDisable()
    {
        if (AdManager.Instance != null)
        {
            // 🔽 BANNER: Tạm thời tắt dòng này vì AdManager mới không có hàm HideBanner.
            // Banner sẽ luôn hiện ở dưới đáy màn hình kể cả khi sang màn chơi (nếu bạn muốn thế).
            // AdManager.Instance.HideBanner(); 

            // 🔽 MREC: Ẩn MREC đi khi rời khỏi màn hình Home (để vào chơi game không bị che)
            AdManager.Instance.HideMrec();
        }
    }
}