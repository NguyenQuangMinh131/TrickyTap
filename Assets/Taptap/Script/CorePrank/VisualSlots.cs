// Assets/_Prank/Runtime/VisualSlots.cs

using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class VisualSlots : MonoBehaviour
{
    [System.Serializable] public struct Slot {
        public string name;            // ví dụ: "Body", "Top", "Bottom", "Icon"
        public SpriteRenderer renderer;
    }
    public Slot[] slots;

    public bool TrySetSprite(string slotName, Sprite sprite){
        for (int i=0;i<slots.Length;i++){
            if (slots[i].name == slotName && slots[i].renderer){
                slots[i].renderer.sprite = sprite;
                return true;
            }
        }
        return false;
    }

    public bool TrySetTint(string slotName, Color color){
        for (int i=0;i<slots.Length;i++){
            if (slots[i].name == slotName && slots[i].renderer){
                slots[i].renderer.color = color;
                return true;
            }
        }
        return false;
    }

    public bool TrySetActionAfterDelay(VisualSlots vs, PrankLevelAsset.VisualOp op, Transform tr, float delay)
    {
        StartCoroutine(DelayOp(vs, op, tr, delay));
        return true;
    }

    private IEnumerator DelayOp(VisualSlots vs, PrankLevelAsset.VisualOp op, Transform tr, float delay)
    {
        yield return new WaitForSeconds(delay);
        switch (op.childOpType){
            case PrankLevelAsset.VisualOpType.SwapSprite:
                if (op.sprite) vs.TrySetSprite(op.slotName, op.sprite);
                break;
            case PrankLevelAsset.VisualOpType.Tint:
                vs.TrySetTint(op.slotName, op.color);
                break;
            case PrankLevelAsset.VisualOpType.DelayAction:
                vs.TrySetActionAfterDelay(vs, op, tr, op.delay);
                break;
            case PrankLevelAsset.VisualOpType.Flip:
                vs.TrySetFlip(op.slotName, op.flipX, op.flipY);
                break;
            case PrankLevelAsset.VisualOpType.Sorting:
                vs.TrySetSorting(op.slotName, op.sortingLayer, op.sortingOrder);
                break;
            case PrankLevelAsset.VisualOpType.SetActive:
                tr.gameObject.SetActive(op.setActive);
                break;
        }
    }

    public bool TrySetFlip(string slotName, bool? flipX, bool? flipY){
        for (int i=0;i<slots.Length;i++){
            if (slots[i].name == slotName && slots[i].renderer){
                if (flipX.HasValue) slots[i].renderer.flipX = flipX.Value;
                if (flipY.HasValue) slots[i].renderer.flipY = flipY.Value;
                return true;
            }
        }
        return false;
    }

    public bool TrySetSorting(string slotName, string layer, int? order){
        for (int i=0;i<slots.Length;i++){
            if (slots[i].name == slotName && slots[i].renderer){
                if (!string.IsNullOrEmpty(layer)) slots[i].renderer.sortingLayerName = layer;
                if (order.HasValue) slots[i].renderer.sortingOrder = order.Value;
                return true;
            }
        }
        return false;
    }

    public bool TrySetEnableCollider(bool enable)
    {
        if (TryGetComponent(out BoxCollider boxCollider))
        {
            boxCollider.enabled = enable;
            return true;
        }
        return false;
    }
}