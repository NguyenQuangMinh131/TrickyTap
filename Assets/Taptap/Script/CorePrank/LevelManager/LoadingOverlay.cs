using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LoadingOverlay : MonoBehaviour
{
    [Header("UI Refs")]
    public CanvasGroup panel;     // bắt buộc: panel overlay
    public Slider bar;            // bắt buộc: min 0, max 1
    public TMP_Text label;        // tuỳ chọn

    [Header("Always-On & Fake Options")]
    public bool alwaysShow = true;        // luôn hiển thị overlay
    public bool fakeWhenIdle = true;      // rảnh -> chạy progress giả
    public float fakeSpeed = 0.15f;       // tốc độ tăng giả (0..1 / giây)
    public float fakeDecay = 0.25f;       // khi chuyển từ thật->giả, mượt lại
    public string fakeMessage = "Preparing…";

    [Header("Formatting")]
    public bool logProgress = false;

    // state
    bool _subscribed = false;
    ProgressInfo _last;           // từ LevelManager
    float _fakeP = 0f;            // % fake
    bool _forceFake = false;
    float _forceFakeRemain = 0f;

    void Awake(){
        if (panel){
            panel.alpha = 1f; panel.blocksRaycasts = true; panel.interactable = true;
        }
        if (bar) bar.value = 0f;
        if (label) label.text = fakeMessage;
        DontDestroyOnLoad(gameObject); // để overlay sống xuyên scene (tuỳ thích)
    }

    void OnEnable(){ StartCoroutine(EnsureSubscribed()); }
    void OnDisable(){
        if (_subscribed && LevelManager.I != null)
            LevelManager.I.ProgressChanged -= OnProgress;
        _subscribed = false;
    }

    IEnumerator EnsureSubscribed(){
        while (LevelManager.I == null) yield return null;
        if (!_subscribed){
            LevelManager.I.ProgressChanged += OnProgress;
            _subscribed = true;
            // lấy trạng thái hiện tại
            _last = LevelManager.I.CurrentProgress;
        }
    }

    void Update(){
        // 1) Quyết định dùng tiến độ thật hay giả
        bool busy = IsBusy(_last);
        bool useFake = (!busy && fakeWhenIdle) || _forceFake;

        // 2) Cập nhật giá trị %
        float target = useFake ? StepFake() : Mathf.Clamp01(_last.percent);
        // mượt chuyển thật->giả
        if (useFake && bar) bar.value = Mathf.Lerp(bar.value, target, 1f - Mathf.Exp(-fakeDecay * Time.unscaledDeltaTime));
        else if (bar)       bar.value = target;

        // 3) Cập nhật text
        if (label){
            if (useFake){
                label.text = fakeMessage;
            } else {
                label.text = ComposeLabel(_last);
            }
        }

        // 4) Luôn hiện panel nếu alwaysShow, hoặc theo busy
        if (panel){
            bool show = alwaysShow ? true : busy;
            panel.alpha = show ? 1f : 0f;
            panel.blocksRaycasts = show;
            panel.interactable = show;
        }

        // 5) đếm lùi forceFake (nếu có)
        if (_forceFake){
            _forceFakeRemain -= Time.unscaledDeltaTime;
            if (_forceFakeRemain <= 0f) _forceFake = false;
        }

        if (logProgress){
            Debug.Log($"[Overlay] {(useFake?"FAKE":"REAL")} {(_last.phase)} {bar?.value:P0}");
        }
    }

    // --- API phụ: ép fake N giây (ví dụ khi vào Level Select muốn luôn có cảm giác loading) ---
    public void ForceFake(float seconds = 2f, string msgOverride = null){
        _forceFake = true;
        _forceFakeRemain = Mathf.Max(0.1f, seconds);
        if (!string.IsNullOrEmpty(msgOverride)) fakeMessage = msgOverride;
        // reset nhẹ để nhìn thấy chạy
        _fakeP = Mathf.Min(_fakeP, 0.2f);
        if (bar) bar.value = Mathf.Min(bar.value, 0.2f);
    }

    // --- nhận event thật từ LevelManager ---
    void OnProgress(ProgressInfo p){ _last = p; }

    // --- helper: xác định đang bận thật ---
    bool IsBusy(ProgressInfo p){
        switch (p.phase){
            case LoadPhase.Initialize:
            case LoadPhase.CheckCatalog:
            case LoadPhase.UpdateCatalog:
            case LoadPhase.Download:
            case LoadPhase.LoadScene:
            case LoadPhase.Error:
                return true;
            case LoadPhase.Idle:
            case LoadPhase.Ready:
            default:
                return false;
        }
    }

    // --- tiến độ fake tăng dần; khi gần 0.95 thì dao động ---
    float StepFake(){
        // nếu đang ép fake: tăng đều, chặn max 0.98
        if (_forceFake) {
            _fakeP = Mathf.Min(0.98f, _fakeP + fakeSpeed * Time.unscaledDeltaTime);
            return _fakeP;
        }

        // idle thường: tăng chậm và dao động quanh 0.85–0.97
        float targetMax = 0.97f;
        float targetMin = 0.85f;
        if (_fakeP < targetMin) _fakeP += fakeSpeed * Time.unscaledDeltaTime;
        else {
            // lắc nhẹ 0.2%/s để “có động”
            _fakeP += Mathf.Sin(Time.unscaledTime * 2f) * 0.0025f;
            _fakeP = Mathf.Clamp(_fakeP, targetMin, targetMax);
        }
        return _fakeP;
    }

    string ComposeLabel(ProgressInfo p){
        switch (p.phase){
            case LoadPhase.Initialize:   return string.IsNullOrEmpty(p.message) ? "Initializing…" : p.message;
            case LoadPhase.CheckCatalog: return string.IsNullOrEmpty(p.message) ? "Checking updates…" : p.message;
            case LoadPhase.UpdateCatalog:return string.IsNullOrEmpty(p.message) ? "Updating catalog…" : p.message;
            case LoadPhase.Download: {
                string size = (p.totalBytes > 0) ? LevelManager.HumanSize(p.totalBytes) : "";
                string eta  = (p.etaSeconds >= 0) ? $" • ETA {LevelManager.HumanTime(p.etaSeconds)}" : "";
                return string.IsNullOrEmpty(p.message) ? $"Downloading… {size}{eta}" : $"{p.message}{eta}";
            }
            case LoadPhase.LoadScene:    return string.IsNullOrEmpty(p.message) ? "Loading level…" : p.message;
            case LoadPhase.Ready:        return "Ready";
            case LoadPhase.Error:        return string.IsNullOrEmpty(p.message) ? "Error" : p.message;
            default:                     return p.message ?? "";
        }
    }
}
