using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if TMP_PRESENT
using TMPro;
#endif

public static class HUDRaycastBlocker
{
    static PointerEventData _ped;
    static readonly List<RaycastResult> _buf = new();

    /// <summary>
    /// Trả true nếu click/chạm đang nằm trên một UI tương tác thuộc các raycaster cho trước.
    /// Chỉ block khi là Selectable (Button/Toggle/...), InputField/TMP_InputField, ScrollRect
    /// hoặc có marker UIBlocksTileTap.
    /// </summary>
    public static bool ShouldBlockGameplayTap(
        Vector2 screenPos,
        IList<GraphicRaycaster> hudRaycasters)
    {
        if (EventSystem.current == null || hudRaycasters == null || hudRaycasters.Count == 0)
            return false;

        _ped ??= new PointerEventData(EventSystem.current);
        _ped.Reset();
        _ped.position = screenPos;

        // Duyệt từng HUD canvas (Overlay hoặc Camera) theo thứ tự bạn set (overlay trên cùng trước)
        for (int i = 0; i < hudRaycasters.Count; i++)
        {
            var gr = hudRaycasters[i];
            if (!gr || !gr.isActiveAndEnabled) continue;

            _buf.Clear();
            gr.Raycast(_ped, _buf);
            if (_buf.Count == 0) continue;

            // Raycast của GraphicRaycaster đã trả theo thứ tự trước–sau (top-most trước)
            for (int k = 0; k < _buf.Count; k++)
            {
                var go = _buf[k].gameObject;
                if (!go) continue;

                // 1) Selectable tương tác (Button/Toggle/Slider/Scrollbar/Dropdown…)
                var sel = go.GetComponentInParent<Selectable>(true);
                if (sel && sel.IsActive() && sel.IsInteractable())
                    return true;

                // 2) Ô nhập
#if TMP_PRESENT
                var tmpInput = go.GetComponentInParent<TMP_InputField>(true);
                if (tmpInput && tmpInput.IsActive() && tmpInput.interactable)
                    return true;
#endif
#pragma warning disable CS0618
                var legacyInput = go.GetComponentInParent<InputField>(true);
                if (legacyInput && legacyInput.IsActive() && legacyInput.interactable)
                    return true;
#pragma warning restore CS0618

                // 3) Kéo list
                var scroll = go.GetComponentInParent<ScrollRect>(true);
                if (scroll && scroll.IsActive() && scroll.enabled)
                    return true;

                // 4) Marker tuỳ chọn (đặt trên item nào bạn muốn nó block)
                if (go.GetComponentInParent<UIBlocksTileTap>(true))
                    return true;

                // Các Image/Text nền không nằm trong nhóm trên ⇒ KHÔNG block
            }
        }
        return false;
    }
}

