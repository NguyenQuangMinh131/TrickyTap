// Assets/_Prank/Runtime/Economy/IHintPaymentProvider.cs
using UnityEngine;
public interface IHintPaymentProvider {
    bool HasItem(string itemId, int amount);
    bool ConsumeItem(string itemId, int amount);
    bool HasGold(int amount);
    bool SpendGold(int amount);
    int  GetItemCount(string itemId);
    int  GetGold();
}

// Demo tạm: thay bằng hệ thống kinh tế của bạn

