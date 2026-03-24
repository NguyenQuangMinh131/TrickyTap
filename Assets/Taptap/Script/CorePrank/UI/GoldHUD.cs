// Assets/_Prank/Runtime/UI/GoldHUD.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GoldHUD : MonoBehaviour {
    [Header("Refs")]
    public TMP_Text goldText;          // label hiển thị vàng
    public Image    goldIcon;          // tuỳ chọn (icon vàng)
    public Button   addButton;         // tuỳ chọn (nút +)
    public Button   spendButton;       // tuỳ chọn (nút -)

    [Header("Demo Buttons (optional)")]
    public int addAmount = 50;
    public int spendAmount = 50;

    [Header("Effects")]
    public bool pulseOnChange = true;
    public float pulseScale   = 1.08f;
    public float pulseTime    = 0.15f;
    private Vector3 originalScale;
    Coroutine pulseCo;

    void Awake(){
        if (addButton)   addButton.onClick.AddListener(OnClickAdd);
        if (spendButton) spendButton.onClick.AddListener(OnClickSpend);
        originalScale = goldText.transform.localScale;
    }

    void OnEnable(){
        // đăng ký sự kiện
        if (DemoHintPaymentProvider.I != null)
            DemoHintPaymentProvider.I.OnGoldChanged += OnGoldChanged;

        // cập nhật nhãn lúc mở UI
        RefreshLabel(DemoHintPaymentProvider.I ? DemoHintPaymentProvider.I.GetGold() : 0);
    }

    void OnDisable(){
        if (DemoHintPaymentProvider.I != null)
            DemoHintPaymentProvider.I.OnGoldChanged -= OnGoldChanged;
    }

    // ===== Handlers =====
    void OnGoldChanged(int newGold){
        RefreshLabel(newGold);
        if (pulseOnChange) DoPulse();
    }

    void RefreshLabel(int gold){
        if (goldText) goldText.text = gold.ToString("N0"); // 1,234,567
    }

    void DoPulse(){
        if (!goldText) return;
        if (pulseCo != null) StopCoroutine(pulseCo);
        goldText.transform.localScale = originalScale;
        pulseCo = StartCoroutine(PulseCo());
    }

    IEnumerator PulseCo(){
        var t = goldText.transform;
        Vector3 baseScale = t.localScale;
        Vector3 target    = baseScale * pulseScale;

        float tt = 0f;
        while (tt < pulseTime){
            tt += Time.unscaledDeltaTime;
            float k = tt / pulseTime;
            t.localScale = Vector3.Lerp(baseScale, target, k);
            yield return null;
        }
        tt = 0f;
        while (tt < pulseTime){
            tt += Time.unscaledDeltaTime;
            float k = tt / pulseTime;
            t.localScale = Vector3.Lerp(target, baseScale, k);
            yield return null;
        }
        t.localScale = baseScale;
        pulseCo = null;
    }

    // ===== Demo buttons =====
    void OnClickAdd(){
        if (DemoHintPaymentProvider.I == null) return;
        DemoHintPaymentProvider.I.AddGold(addAmount);
    }

    void OnClickSpend(){
        if (DemoHintPaymentProvider.I == null) return;
        if (!DemoHintPaymentProvider.I.SpendGold(spendAmount)){
            // tuỳ chọn: hiển thị thông báo thiếu vàng
            Debug.Log("Not enough gold to spend.");
        }
    }
}
