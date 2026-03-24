using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public static class UIRaycastFilter
{
    static PointerEventData _ped;
    static readonly List<RaycastResult> _hits = new();

    /// <summary>
    /// Trả true nếu đang trúng một UI có "thứ hạng vẽ" cao hơn thresholdCanvas,
    /// hoặc là Canvas Overlay (nếu allowOverlay = true).
    /// Tuỳ chọn chỉ chấp nhận các UI có gắn marker (ví dụ UIBlocksTileTap) để chặn.
    /// </summary>
    public static bool IsPointerOverHigherUI(
        Vector2 screenPos,
        Canvas thresholdCanvas,
        bool allowOverlay = true,
        bool requireMarker = false)
    {
        if (EventSystem.current == null) return false;

        _ped ??= new PointerEventData(EventSystem.current);
        _ped.position = screenPos;

        _hits.Clear();
        EventSystem.current.RaycastAll(_ped, _hits);
        if (_hits.Count == 0) return false;

        // Lấy "giá trị sắp xếp hiệu dụng" của canvas threshold
        GetEffectiveSort(thresholdCanvas, out var thrIsOverlay, out var thrLayerVal, out var thrOrder);

        foreach (var rr in _hits)
        {
            var go = rr.gameObject;
            if (!go) continue;

            if (requireMarker && !go.GetComponentInParent<UIBlocksTileTap>(true))
                continue; // bỏ qua phần tử không có marker

            var c = go.GetComponentInParent<Canvas>(true);
            if (!c) continue;

            GetEffectiveSort(c, out var isOverlay, out var layerVal, out var order);

            // Overlay luôn cao hơn tất cả
            if (isOverlay) return allowOverlay;

            // Nếu threshold là overlay: chỉ block nếu cũng là overlay (đã xử lý ở trên) ⇒ còn lại không block
            if (thrIsOverlay) continue;

            // So layer/order: chỉ chặn khi CAO HƠN (không tính bằng)
            if (layerVal > thrLayerVal) return true;
            if (layerVal == thrLayerVal && order > thrOrder) return true;
        }
        return false;
    }

    /// <summary>
    /// Tính "thứ hạng vẽ hiệu dụng" của một Canvas:
    /// - Với Overlay: isOverlay=true (cao nhất, không dùng layer/order)
    /// - Với Camera/World: dùng SortingLayerValue + sortingOrder của canvas hiệu dụng (root hoặc canvas overrideSorting gần nhất).
    /// </summary>
    static void GetEffectiveSort(Canvas c, out bool isOverlay, out int layerVal, out int order)
    {
        isOverlay = false; layerVal = int.MinValue; order = int.MinValue;
        if (!c) return;

        // Lấy canvas hiệu dụng (canvas gần nhất trong chain có overrideSorting, nếu không thì rootCanvas)
        var eff = c;
        var p = c;
        while (p)
        {
            if (p.overrideSorting) eff = p;
            p = p.transform.parent ? p.transform.parent.GetComponentInParent<Canvas>(false) : null;
        }
        if (!eff) eff = c.rootCanvas ? c.rootCanvas : c;

        if (eff.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            isOverlay = true;
            return;
        }

        layerVal = SortingLayer.GetLayerValueFromID(eff.sortingLayerID);
        order = eff.sortingOrder;
    }
}

