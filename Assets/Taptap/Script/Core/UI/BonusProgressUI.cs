using UnityEngine;
using UnityEngine.UI;
using TMPro; // nếu dùng TMP

public class BonusProgressUI : MonoBehaviour
{
    public TapTap.BoardController board;
    public Slider slider;
    public TextMeshProUGUI rewardLabel; // optional

    void Awake()
    {
        if (board != null)
        {
            board.OnBonusProgressChanged += HandleProgress;
            board.OnBoosterGranted += HandleReward;
            board.OnInfiniteLivesChanged += HandleInfinite;
        }
    }
    void OnDestroy()
    {
        if (board != null)
        {
            board.OnBonusProgressChanged -= HandleProgress;
            board.OnBoosterGranted -= HandleReward;
            board.OnInfiniteLivesChanged -= HandleInfinite;
        }
    }
    void Start()
    {
        HandleProgress(board ? board.bonusProgress : 0f);
    }

    void HandleProgress(float v)
    {
        if (slider) slider.value = v; // nhớ set Slider.min=0, max=1
    }

    void HandleReward(TapTap.BoardController.BoosterType t)
    {
        if (rewardLabel) rewardLabel.text = t switch {
            TapTap.BoardController.BoosterType.Hint => "Nhận: Gợi ý",
            TapTap.BoardController.BoosterType.Bomb => "Nhận: Bom",
            TapTap.BoardController.BoosterType.AutoSolve => "Nhận: Giải nhanh",
            TapTap.BoardController.BoosterType.InfiniteLives => "Nhận: Vô hạn máu",
            _ => ""
        };
        // TODO: animate text fade out nếu muốn
    }

    void HandleInfinite(bool active, float remain)
    {
        // Optional: hiển thị đếm ngược ngay trên UI (badge/timer)
        // Ví dụ: đổi màu viền slider khi đang vô hạn
        if (rewardLabel) {
            if (active) rewardLabel.text = $"Vô hạn còn {remain:0}s";
        }
    }
}