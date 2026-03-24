using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class TapBlockUtil
{
    static readonly List<RaycastResult> _uiHits = new();

    /// <summary>
    /// Trả true nếu tại screenPos, có UI đang render TRÊN target (chặn tap).
    /// Không cần log danh sách; chỉ so “trên/dưới”.
    /// </summary>
    public static bool IsCoveredByUI(GameObject target, Vector2 screenPos, List<GraphicRaycaster> limitRaycasters = null)
    {
        var es = EventSystem.current;
        if (es == null) return false;

        // 1) Raycast UI: lấy hit trên cùng (đầu danh sách)
        var ped = new PointerEventData(es) { position = screenPos };
        _uiHits.Clear();

        if (limitRaycasters != null && limitRaycasters.Count > 0)
        {
            foreach (var gr in limitRaycasters)
            {
                if (!gr || !gr.isActiveAndEnabled) continue;
                gr.Raycast(ped, _uiHits);
            }
        }
        else
        {
            // Tự tìm tất cả raycaster active
            var all = Object.FindObjectsOfType<GraphicRaycaster>(includeInactive: false);
            foreach (var gr in all)
            {
                if (!gr || !gr.isActiveAndEnabled) continue;
                gr.Raycast(ped, _uiHits);
            }
        }

        if (_uiHits.Count == 0) return false;

        // UI đầu tiên là cái render "trên cùng"
        var top = _uiHits[0];
        var topGO = top.gameObject;

        // 2) Canvas mode check
        var cv = top.module ? top.module.GetComponent<Canvas>() : topGO.GetComponentInParent<Canvas>();
        if (cv != null && cv.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            // Overlay luôn trên world → chặn
            return !IsSameUiHierarchy(target, topGO);
        }

        // 3) Lấy thông tin "thứ tự render" của target (SpriteRenderer/MeshRenderer)
        GetRenderOrder(target, out int tLayerId, out int tLayerOrder, out int tDepth, out Camera tCam);

        // 4) Lấy thông tin thứ tự render của hit UI
        // RaycastResult có sẵn sorting info
        int uiLayerId    = SortingLayer.NameToID(SortingLayer.IDToName(top.sortingLayer)); // giữ nguyên id
        int uiLayerOrder = top.sortingOrder;
        int uiDepth      = top.depth;

        // Nếu Canvas ScreenSpaceCamera → cùng camera với UI module
        // Không cần bắt buộc cùng camera; thứ tự so theo layer/order/depth là đủ.

        // 5) So sánh: layer priority -> sortingOrder -> depth
        if (CompareSorting(uiLayerId, uiLayerOrder, uiDepth, tLayerId, tLayerOrder, tDepth) > 0)
        {
            // UI ở "trên" target → chặn
            // Trừ khi target cũng là con của chính UI đó (bấm lên UI của target)
            return !IsSameUiHierarchy(target, topGO);
        }

        return false;
    }

    static bool IsSameUiHierarchy(GameObject a, GameObject b)
    {
        // Nếu target cũng nằm trong cùng cây UI (ví dụ tap vào chính nút của mình) thì đừng coi là "bị chặn".
        if (!a || !b) return false;
        var ra = a.GetComponentInParent<RectTransform>();
        var rb = b.GetComponentInParent<RectTransform>();
        if (!ra || !rb) return false;
        return ra == rb || ra.IsChildOf(rb) || rb.IsChildOf(ra);
    }

    static void GetRenderOrder(GameObject go, out int layerId, out int order, out int depth, out Camera cam)
    {
        layerId = 0; order = 0; depth = 0; cam = null;

        // Ưu tiên SpriteRenderer
        if (go.TryGetComponent<SpriteRenderer>(out var sr))
        {
            layerId = sr.sortingLayerID;
            order   = sr.sortingOrder;
            depth   = 0; // không dùng cho sprite
            // camera không cần
            return;
        }

        // MeshRenderer có thể dùng SortingLayer/SO nếu set
        if (go.TryGetComponent<Renderer>(out var r))
        {
            layerId = r.sortingLayerID;
            order   = r.sortingOrder;
            depth   = 0;
            return;
        }

        // Nếu là UI chính nó:
        var rt = go.GetComponentInParent<RectTransform>();
        if (rt)
        {
            // Thử lấy Canvas & Graphic (gần nhất) để suy ra
            var g = go.GetComponentInParent<Graphic>();
            if (g)
            {
                layerId = g.canvas.sortingLayerID;
                order   = g.canvas.sortingOrder;
                // depth gần đúng theo hierarchy, khó chuẩn hóa ⇒ dùng 0
                depth   = 0;
                return;
            }
        }

        // Không có renderer ⇒ coi như nằm "dưới" (order thấp)
        layerId = 0; order = int.MinValue; depth = int.MinValue;
    }

    static int CompareSorting(int aLayer, int aOrder, int aDepth, int bLayer, int bOrder, int bDepth)
    {
        // So theo thứ tự Unity: SortingLayer.value (thứ tự do user sắp xếp), rồi sortingOrder, rồi depth
        int la = SortingLayer.GetLayerValueFromID(aLayer);
        int lb = SortingLayer.GetLayerValueFromID(bLayer);
        if (la != lb) return la.CompareTo(lb);
        if (aOrder != bOrder) return aOrder.CompareTo(bOrder);
        return aDepth.CompareTo(bDepth);
    }
}
