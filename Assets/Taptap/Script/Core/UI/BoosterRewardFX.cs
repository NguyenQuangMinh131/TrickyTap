using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TapTap;

public class BoosterRewardFX : MonoBehaviour
{
    public TapTap.BoardController board;

    [Header("Anchors (UI)")]
    public RectTransform sourceAnchor;      // icon trên slider
    public RectTransform centerAnchor;      // điểm giữa màn hình (UI)
    public RectTransform flyIconPrefab;     // prefab Image (UI)

    [Header("Icons")]
    public Sprite iconHint;
    public Sprite iconBomb;
    public Sprite iconAutoSolve;
    public Sprite iconInfinite;

    [Header("Timing")]
    public float flyDuration = 0.6f;
    public float startScale = 0.6f;
    public float endScale = 1.2f;

    [Header("Popup")]
    public BoosterPopupUI popup;

    Canvas _canvas;

    void Awake(){
        _canvas = GetComponentInParent<Canvas>();
        if (board) board.OnBoosterGranted += HandleGranted;
    }
    void OnDestroy(){
        if (board) board.OnBoosterGranted -= HandleGranted;
    }

    void HandleGranted(TapTap.BoardController.BoosterType type)
    {
        // spawn icon bay
        var icon = Instantiate(flyIconPrefab, transform);
        var img = icon.GetComponent<Image>();
        img.sprite = MapIcon(type);
        icon.gameObject.SetActive(true);

        // đặt vị trí/scale ban đầu = sourceAnchor
        icon.position = sourceAnchor.position;
        icon.localScale = Vector3.one * startScale;
        SoundManager.I?.BoosterCollect();
        StartCoroutine(FlyCo(icon, type));
    }

    IEnumerator FlyCo(RectTransform icon, TapTap.BoardController.BoosterType type)
    {
        Vector3 p0 = icon.position;
        Vector3 p1 = centerAnchor.position;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.0001f, flyDuration);
            float k = Smooth(t);
            icon.position = Vector3.Lerp(p0, p1, k);
            icon.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, k);
            icon.rotation = Quaternion.Euler(0,0, Mathf.Lerp(0, 25f, k)); // xoay nhẹ
            yield return null;
        }
        // Giữ icon lại để phù hợp popup
        popup.Show(type, MapIcon(type), onClose: ()=> Destroy(icon.gameObject));
    }

    float Smooth(float x) => Mathf.SmoothStep(0f,1f,x);

    Sprite MapIcon(TapTap.BoardController.BoosterType t)
    {
        return t switch {
            TapTap.BoardController.BoosterType.Hint        => iconHint,
            TapTap.BoardController.BoosterType.Bomb        => iconBomb,
            TapTap.BoardController.BoosterType.AutoSolve   => iconAutoSolve,
            TapTap.BoardController.BoosterType.InfiniteLives => iconInfinite,
            _ => iconHint
        };
    }
}
