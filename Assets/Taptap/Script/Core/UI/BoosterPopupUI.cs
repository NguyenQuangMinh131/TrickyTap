using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class BoosterPopupUI : MonoBehaviour
{
    [Header("Refs")]
    public TapTap.BoardController board;
    public GameObject root;          // panel popup
    public Image icon;
    public TextMeshProUGUI title;
    public Button btnClaim;
    public Button btnClaimX2;

    Action _onClose;
    TapTap.BoardController.BoosterType _type;

    void Awake(){
        root.SetActive(false);
        btnClaim.onClick.AddListener(OnClaim);
        btnClaimX2.onClick.AddListener(OnClaimX2);
    }

    public void Show(TapTap.BoardController.BoosterType type, Sprite boosterIcon, Action onClose)
    {
        _type = type;
        _onClose = onClose;

        if (icon)  icon.sprite = boosterIcon;
        if (title) title.text = TitleText(type);
        if (board) board.inputLocked = true; 
        root.SetActive(true);
    }

    string TitleText(TapTap.BoardController.BoosterType t)
    {
        return t switch {
            TapTap.BoardController.BoosterType.Hint          => "Claim Item: Hint",
            TapTap.BoardController.BoosterType.Bomb          => "Claim Item: Bomb",
            TapTap.BoardController.BoosterType.AutoSolve     => "Claim Item: Quick Solve",
            TapTap.BoardController.BoosterType.InfiniteLives => "Claim: Infinite Lives x5 mins",
            _ => "Claim Item"
        };
    }

    void OnClaim()
    {
        // đã được cộng ở BoardController.GrantBooster trước đó → chỉ đóng popup
        Close();
    }

    void OnClaimX2()
    {
        // giả lập xem quảng cáo thành công → x2
        // Tùy ý: chèn SDK ads ở đây, rồi callback Success() gọi DoubleReward();
        DoubleReward();
        Close();
    }

    void DoubleReward()
    {
        switch (_type)
        {
            case TapTap.BoardController.BoosterType.Hint:
            case TapTap.BoardController.BoosterType.Bomb:
            case TapTap.BoardController.BoosterType.AutoSolve:
                board.AddBooster(_type, 1);                 // ❗️persist + bắn OnItemChanged
                break;
            case TapTap.BoardController.BoosterType.InfiniteLives:
                board.ActivateInfiniteLives(board.infiniteLivesDuration); // gia hạn thêm
                break;
        }
    }

    void Close()
    {
        root.SetActive(false);
        if (board) board.inputLocked = false; 
        _onClose?.Invoke();
        _onClose = null;
    }
}
