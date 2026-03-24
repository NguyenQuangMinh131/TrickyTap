using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InfiniteLivesUI : MonoBehaviour
{
    public TapTap.BoardController board;
    public GameObject root;          // panel/badge để bật/tắt
    public GameObject hearts;          // panel/badge để bật/tắt
    public TextMeshProUGUI label;    // "Vô hạn: 9.8s"
    public Image ring;               // optional: Image type Filled (Radial 360)

    float durationMax;

    void Awake(){
        if (root) root.SetActive(false);
        if (board){
            durationMax = board.infiniteLivesDuration;
            board.OnInfiniteLivesChanged += Handle;
        }
    }
    void OnDestroy(){
        if (board) board.OnInfiniteLivesChanged -= Handle;
    }

    void Handle(bool active, float remain)
    {
        if (!root) return;
        root.SetActive(active);
        hearts.SetActive(!active);
        if (!active) return;

        if (label) label.text = $"{remain:0.0}s";
        if (ring){
            float max = Mathf.Max(0.0001f, durationMax);
            ring.fillAmount = Mathf.Clamp01(remain / max);
        }
    }
}