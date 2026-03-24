// Assets/_Prank/Runtime/UI/ItemHUD.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ItemHUD : MonoBehaviour {
    [Header("Item Config")]
    public string itemId = "hint_ticket"; // ID item cần hiển thị

    [Header("Refs")]
    public TMP_Text countText;     // hiển thị số lượng
    public Image    itemIcon;      // icon (tùy chọn)
    public Button   addButton;     // nút + (tùy chọn)
    public Button   spendButton;   // nút - (tùy chọn)

    [Header("Amounts (demo)")]
    public int addAmount = 1;
    public int spendAmount = 1;

    [Header("Effects")]
    public bool pulseOnChange = true;
    public float pulseScale   = 1.08f;
    public float pulseTime    = 0.15f;

    Coroutine pulseCo;

    void Awake(){
        if (addButton)   addButton.onClick.AddListener(OnClickAdd);
        if (spendButton) spendButton.onClick.AddListener(OnClickSpend);
    }

    void Start()
    {
        #if !CHEAT_APPLY
            if (addButton)   addButton.gameObject.SetActive(false);
            if (spendButton) spendButton.gameObject.SetActive(false);
        #endif 
    }

    void OnEnable(){
        if (DemoHintPaymentProvider.I != null)
            DemoHintPaymentProvider.I.OnItemChanged += OnItemChanged;

        RefreshNow();
    }

    void OnDisable(){
        if (DemoHintPaymentProvider.I != null)
            DemoHintPaymentProvider.I.OnItemChanged -= OnItemChanged;
    }

    // ===== Handlers =====
    void OnItemChanged(string changedItemId, int newCount){
        if (!string.Equals(changedItemId, itemId)) return;
        RefreshLabel(newCount);
        if (pulseOnChange) DoPulse();
    }

    void RefreshNow(){
        int count = DemoHintPaymentProvider.I ? DemoHintPaymentProvider.I.GetItemCount(itemId) : 0;
        RefreshLabel(count);
    }

    void RefreshLabel(int count){
        if (countText) countText.text = count.ToString("N0");
    }

    void DoPulse(){
        if (!countText) return;
        if (pulseCo != null) StopCoroutine(pulseCo);
        pulseCo = StartCoroutine(PulseCo());
    }

    IEnumerator PulseCo(){
        var t = countText.transform;
        Vector3 baseScale = t.localScale;
        Vector3 target    = baseScale * pulseScale;

        float tt = 0f;
        while (tt < pulseTime){
            tt += Time.unscaledDeltaTime;
            t.localScale = Vector3.Lerp(baseScale, target, tt / pulseTime);
            yield return null;
        }
        tt = 0f;
        while (tt < pulseTime){
            tt += Time.unscaledDeltaTime;
            t.localScale = Vector3.Lerp(target, baseScale, tt / pulseTime);
            yield return null;
        }
        t.localScale = baseScale;
        pulseCo = null;
    }

    // ===== Demo buttons =====
    void OnClickAdd(){
        if (DemoHintPaymentProvider.I == null) return;
        DemoHintPaymentProvider.I.AddItem(itemId, addAmount);
    }

    void OnClickSpend(){
        if (DemoHintPaymentProvider.I == null) return;
        if (!DemoHintPaymentProvider.I.ConsumeItem(itemId, spendAmount)){
            Debug.Log($"Not enough '{itemId}' to spend {spendAmount}.");
        }
    }
}
