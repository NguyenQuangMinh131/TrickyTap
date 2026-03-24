// DemoHintPaymentProvider.cs (bổ sung event + SetItemCount + emit tại Add/Consume)
using System;
using UnityEngine;

public class DemoHintPaymentProvider : MonoBehaviour, IHintPaymentProvider {
    public static DemoHintPaymentProvider I { get; private set; }

    public const string GOLD_KEY = "gold";

    // ĐÃ CÓ:
    public event Action<int> OnGoldChanged;

    // NEW: phát khi 1 item cụ thể đổi (itemId, newCount)
    public event Action<string,int> OnItemChanged;

    void Awake() {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    // ========== IHintPaymentProvider ==========
    public bool HasItem(string itemId, int amount) => GetItemCount(itemId) >= amount;

    public bool ConsumeItem(string itemId, int amount) {
        int c = GetItemCount(itemId);
        if (c < amount) return false;
        SetItemCount(itemId, c - amount);   // emit sự kiện
        return true;
    }

    public bool HasGold(int amount) => GetGold() >= amount;

    public bool SpendGold(int amount) {
        if (amount <= 0) return true;
        int g = GetGold();
        if (g < amount) return false;
        SetGold(g - amount);
        return true;
    }

    public int GetItemCount(string itemId) => PlayerPrefs.GetInt($"item_{itemId}", 0);
    public int GetGold() => PlayerPrefs.GetInt(GOLD_KEY, 0);

    // ========== Helpers ==========
    public void AddItem(string itemId, int amount) {
        if (amount <= 0) return;
        SetItemCount(itemId, GetItemCount(itemId) + amount);
    }

    public void AddGold(int amount) {
        if (amount == 0) return;
        SetGold(Mathf.Max(0, GetGold() + amount));
    }

    public void SetGold(int value) {
        int v = Mathf.Max(0, value);
        PlayerPrefs.SetInt(GOLD_KEY, v);
        OnGoldChanged?.Invoke(v);
    }

    // NEW: API chuẩn để set và phát sự kiện item
    public void SetItemCount(string itemId, int value) {
        int v = Mathf.Max(0, value);
        PlayerPrefs.SetInt($"item_{itemId}", v);
        OnItemChanged?.Invoke(itemId, v);
    }

    public void ResetAll() {
        PlayerPrefs.DeleteKey(GOLD_KEY);
        OnGoldChanged?.Invoke(0);
        // PlayerPrefs.DeleteAll(); // nếu muốn xoá hết (debug)
    }
}
