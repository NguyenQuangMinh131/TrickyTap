using UnityEngine;

public class WingActivator : MonoBehaviour
{
    public GameObject[] wings; // danh sách các wing (gán trong Inspector)
    public float switchInterval = 1f; // thời gian đổi (1 giây)
    private int currentIndex = 0;

    void Start()
    {
        if (wings.Length == 0) return;

        // Ẩn tất cả trừ wing đầu tiên
        for (int i = 0; i < wings.Length; i++)
            wings[i].SetActive(i == 0);

        // Bắt đầu vòng lặp
        InvokeRepeating(nameof(SwitchWing), switchInterval, switchInterval);
    }

    void SwitchWing()
    {
        if (wings.Length == 0) return;

        // Ẩn wing hiện tại
        wings[currentIndex].SetActive(false);

        // Tăng chỉ số, quay lại 0 nếu hết
        currentIndex = (currentIndex + 1) % wings.Length;

        // Bật wing mới
        wings[currentIndex].SetActive(true);
    }
}
