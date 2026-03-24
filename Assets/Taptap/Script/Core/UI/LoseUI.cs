using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoseUI : MonoBehaviour
{
    [Header("Refs")]
    public TapTap.BoardController board;
    public GameObject root;
    public Button btnRevive;
    public Button btnClose;

    void Start()
    {
        if(btnClose) btnClose.onClick.AddListener(OnClose);
        if(btnRevive) btnRevive.onClick.AddListener(OnRevive);
    }

    public void OnClose()
    {
        // 1. Lấy Level hiện tại để gửi cho AdManager kiểm tra
        int currentLevelNumber = 0; 

        if (LevelManager.I != null)
        {
            LevelDef currentLevelDef = LevelManager.I.GetCurrentLevel(); 
            if (currentLevelDef != null)
            {
                currentLevelNumber = currentLevelDef.order;
            }
        }
        else
        {
            // Nếu test riêng Scene mà không có LevelManager thì mặc định là 0
            Debug.LogWarning("LevelManager is null, defaulting level to 0");
        }

        // 2. Gọi AdManager
        if (AdManager.Instance != null)
        {
            // Gọi hàm TryShow... để nó tự check (Level >= 6 và Timer > 30s mới hiện)
            AdManager.Instance.TryShowInterstitial(() => 
            {
                // Callback này chạy khi: Tắt quảng cáo HOẶC Bị chặn (không hiện)
                TapGalleryBridge.Resolve(false);
            }, currentLevelNumber);
        }
        else
        {
            // Trường hợp lỗi không có AdManager, vẫn cho game chạy tiếp
            TapGalleryBridge.Resolve(false);
        }
    }

    private void OnRevive()
    {
        if (AdManager.Instance != null)
        {
            // Quảng cáo thưởng (Hồi sinh)
            AdManager.Instance.ShowRewarded(() => 
            {
                root.SetActive(false);
                board.ReviveHP();
            });
        }
        else
        {
            // Test mode: Hồi sinh luôn nếu không có ads
            Debug.Log("No AdManager, Free Revive!");
            root.SetActive(false);
            board.ReviveHP();
        }
    }

    void OnEnable()
    {
        board.inputLocked = true;
        board.OnPlayerDead += Show;
    }

    void OnDisable()
    {
        board.inputLocked = false;
        board.OnPlayerDead -= Show;
        
        // 🔽 Code AdManager mới tự quản lý Banner (Load là hiện luôn), 
        // nên ta không cần gọi Hide ở đây để tránh lỗi.
        // if (AdManager.Instance != null) AdManager.Instance.HideBanner();
    }

    public void Show()
    {
        // 🔽 Tương tự, Banner đã hiện sẵn ở dưới rồi.
        // if (AdManager.Instance != null) AdManager.Instance.ShowBanner();
        
        root.SetActive(true);
    }
}