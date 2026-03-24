using UnityEngine;
using UnityEngine.Events;

//[RequireComponent(typeof(Collider2D))] // hoặc bỏ hẳn attribute để hỗ trợ cả 3D/2D
public class TapTarget : MonoBehaviour {
    public static bool GlobalBlocked = false; // <— công tắc toàn cục

    public bool interactable = true;
    public UnityEvent onTapped;

    public void SetInteractable(bool v){
        interactable = v;
        // Bật/tắt collider (cả 2D/3D nếu cần)
        var c3d = GetComponent<Collider>();     if (c3d) c3d.enabled = v;
        var c2d = GetComponent<Collider2D>();   if (c2d) c2d.enabled = v;
    }

    public void TryInvoke(){
        if (GlobalBlocked) return;     // <— chặn khi Gallery đang mở
        if (!interactable) return;
        onTapped?.Invoke();
    }

    void OnMouseUpAsButton(){ TryInvoke(); }
    void OnRouterTap(){ TryInvoke(); }
}