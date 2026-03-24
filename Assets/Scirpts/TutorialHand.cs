using UnityEngine;
using TapTap; // Namespace chứa LevelPrankController

public class TutorialHand : MonoBehaviour
{
    [Header("Cấu hình")]
    public int targetLevelIndex = 0; // Mặc định 0 là Màn 1
    public float moveSpeed = 8f;
    public Vector3 handOffset = new Vector3(0.5f, -0.5f, 0); // Vị trí tay lệch một chút để không che đồ vật

    [Header("Refs")]
    // Kéo ảnh bàn tay vào đây (hoặc để trống nó tự lấy trên cùng object)
    public SpriteRenderer handSprite; 

    private LevelPrankController controller;

    void Start()
    {
        // === 1. KIỂM TRA LEVEL ===
        // Nếu không phải Level mục tiêu (Màn 1) -> Tắt object này luôn
        if (LevelManager.I != null && LevelManager.I.CurrentIndex != targetLevelIndex)
        {
            gameObject.SetActive(false);
            return;
        }

        if (handSprite == null) handSprite = GetComponent<SpriteRenderer>();
        
        // Tìm controller quản lý màn chơi
        controller = FindObjectOfType<LevelPrankController>();
    }

    void Update()
    {
        // Kiểm tra an toàn
        if (!gameObject.activeInHierarchy) return;
        
        // Tìm lại controller nếu bị mất kết nối (do load scene chậm)
        if (controller == null)
        {
            controller = FindObjectOfType<LevelPrankController>();
            if (controller == null) return;
        }

        // === 2. LOGIC ẨN TAY KHI BẬN (Màn Tap / Hội thoại) ===
        // Yêu cầu: Biến 'busy' bên LevelPrankController phải là PUBLIC
        if (controller.busy)
        {
            if (handSprite.enabled) handSprite.enabled = false;
            return;
        }

        if (controller.loader == null || controller.loader.Loaded == null) return;

        // 3. Tìm bước tiếp theo cần chỉ
        int nextStep = FindNextStepToPoint();

        // 4. Nếu không tìm thấy (hoặc đã làm xong hết) -> Ẩn tay
        if (nextStep == -1)
        {
            if (handSprite.enabled) handSprite.enabled = false;
            return;
        }

        // 5. Nếu tìm thấy -> Hiện tay và bay đến
        if (!handSprite.enabled) handSprite.enabled = true;

        // Lấy vị trí của đồ vật trong bước đó
        string bindingId = controller.loader.Loaded.steps[nextStep].bindingId;
        
        if (controller.loader.boundTransforms.TryGetValue(bindingId, out Transform target))
        {
            // Tính toán vị trí đến
            Vector3 dest = target.position + handOffset;
            
            // Di chuyển mượt mà (Lerp)
            transform.position = Vector3.Lerp(transform.position, dest, Time.deltaTime * moveSpeed);
            
            // Hiệu ứng nhấp nhô (Animation code)
            float bob = Mathf.Sin(Time.time * 10f) * 0.1f;
            transform.position += new Vector3(bob, -bob, 0) * 0.2f; // Nhún nhẹ
        }
    }

    // Hàm tìm bước khả dụng đầu tiên chưa làm
    int FindNextStepToPoint()
    {
        if (PlayerData.Instance == null) return -1;

        var doneSteps = PlayerData.Instance.saveLevelData.doneSteps;
        var allSteps = controller.loader.Loaded.steps;

        for (int i = 0; i < allSteps.Length; i++)
        {
            // Điều kiện để chỉ tay:
            // 1. Bước này chưa làm (!Contains)
            // 2. Các bước phụ thuộc (nếu có) đã làm xong rồi (IsDependencyMet)
            if (!doneSteps.Contains(i) && IsDependencyMet(i, doneSteps))
            {
                return i; // Trả về index của bước cần chỉ
            }
        }
        return -1; // Không còn bước nào
    }

    bool IsDependencyMet(int index, System.Collections.Generic.List<int> doneList)
    {
        var step = controller.loader.Loaded.steps[index];
        // Nếu không phụ thuộc gì cả -> OK luôn
        if (step.dependsOn == null || step.dependsOn.Length == 0) return true;

        // Nếu có phụ thuộc, kiểm tra xem các bước cha đã xong chưa
        foreach (var d in step.dependsOn)
        {
            if (!doneList.Contains(d)) return false;
        }
        return true;
    }
}