using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneAdditiveTapGallery : MonoBehaviour, ITapGallery
{
    [SerializeField] private string gallerySceneName = "TapGalleryScene";
    private AsyncOperation _loadingOp;
    private bool _isOpen;
    int _openGuard;
    public void Open(string unlockKey, Action<bool> onComplete)
    {
        if (_isOpen) return;
        _isOpen = true;
        _openGuard++;
        // Chuyển key + callback sang cầu nối
        TapGalleryBridge.Setup(unlockKey, success =>
        {
            // Khi gallery gọi Resolve -> đóng scene + trả kết quả
            CloseScene(success, onComplete);
        });

        // Load additive
        _loadingOp = SceneManager.LoadSceneAsync(gallerySceneName, LoadSceneMode.Additive);
        _loadingOp.completed += op =>
        {
            // Bảo đảm EventSystem không bị trùng (nếu có 2 cái)
            DisableDuplicateEventSystems();
            // Optionally: set active camera/UI sorting nếu cần
        };
    }

    public void Close()
    {
        // Cho phép level chủ động đóng khi cần (hiếm)
        if (!_isOpen) return;
        TapGalleryBridge.Cancel(); // coi như fail/cancel
        // onComplete sẽ gọi CloseScene
    }

    private void CloseScene(bool success, Action<bool> onComplete)
    {
        // Unload additive scene
        var scene = SceneManager.GetSceneByName(gallerySceneName);
        if (scene.IsValid())
        {
            SceneManager.UnloadSceneAsync(scene).completed += _ =>
            {
                _isOpen = false;
                onComplete?.Invoke(success);
            };
        }
        else
        {
            _isOpen = false;
            onComplete?.Invoke(success);
        }
    }

    private void DisableDuplicateEventSystems()
    {
        // Nếu gallery scene có EventSystem riêng, bạn có thể để nguyên.
        // Nhưng nếu bị 2 EventSystem gây lỗi, thì giữ 1 cái:
        var all = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>(true);
        if (all.Length <= 1) return;

        // Ưu tiên giữ cái của scene chính (active scene)
        var activeScene = SceneManager.GetActiveScene();
        bool keptOne = false;
        foreach (var es in all)
        {
            if (!keptOne && es.gameObject.scene == activeScene)
            {
                keptOne = true; // giữ lại
            }
            else
            {
                es.gameObject.SetActive(false);
            }
        }
    }
}
