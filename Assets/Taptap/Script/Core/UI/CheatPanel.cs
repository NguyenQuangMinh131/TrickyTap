using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CheatPanel : MonoBehaviour
{
    [Header("Refs (optional)")]
    public GameObject root;             // Panel bật/tắt hiển thị
    public Button btnUnlockAll;
    public Button btnResetAll;
    public Button btnAddGold;
    public TMP_Text statusText;         // Hiện trạng thái nhanh
    public LevelSelectController levelSelectController;
    [Header("Toggle Hotkey (Editor)")]
    public KeyCode toggleKey = KeyCode.F12;

    void Awake()
    {
        // Gán sự kiện nếu chưa gán trong Inspector
        if (btnUnlockAll) btnUnlockAll.onClick.AddListener(OnUnlockAllClicked);
        if (btnResetAll)  btnResetAll.onClick.AddListener(OnResetAllClicked);
        if (btnAddGold)  btnAddGold.onClick.AddListener(OnAddGoldClicked);
    }

    private void OnAddGoldClicked()
    {
        DemoHintPaymentProvider.I.AddGold(100);
    }

    void Start()
    {
        UpdateStatusText();
        if (root) root.SetActive(false); // ẩn mặc định
#if !CHEAT_APPLY
            if (btnUnlockAll) btnUnlockAll.gameObject.SetActive(false);
            if (btnResetAll) btnResetAll.gameObject.SetActive(false);
            if (btnAddGold) btnAddGold.gameObject.SetActive(false);
#endif 
    }

    private void OnEnable()
    {
        TapTarget.GlobalBlocked = true;
    }

    private void OnDisable()
    {
        TapTarget.GlobalBlocked = false;
    }

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(toggleKey))
        {
            if (root) root.SetActive(!root.activeSelf);
        }
#endif
    }

    public void OnUnlockAllClicked()
    {
        if (LevelManager.I == null) { Debug.LogWarning("CheatPanel: LevelManager.I null"); return; }
        LevelManager.I.UnlockAllLevels();
        UpdateStatusText();
        // Nếu đang ở Level Select, gọi reload UI nếu bạn có; nếu đang ingame thì tuỳ logic
        Debug.Log("[CheatPanel] Unlocked all levels.");
        levelSelectController.Build();
    }

    public void OnResetAllClicked()
    {
        if (LevelManager.I == null) { Debug.LogWarning("CheatPanel: LevelManager.I null"); return; }
        LevelManager.I.ResetAllLevels();
        UpdateStatusText();

        // Option: quay lại màn Level Select cho rõ ràng
        LevelManager.I.LoadLevelSelect();

        Debug.Log("[CheatPanel] Reset all levels.");
        levelSelectController.Build();
    }

    void UpdateStatusText()
    {
        if (!statusText) return;
        int unlockedTo = PlayerPrefs.GetInt("LV_UNLOCK_TO", 1);
        string last = PlayerPrefs.GetString("LV_LAST", "-");
        statusText.text = $"UnlockedTo: {unlockedTo} | Last: {last}";
    }
}