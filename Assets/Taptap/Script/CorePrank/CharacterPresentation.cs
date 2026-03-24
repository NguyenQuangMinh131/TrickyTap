// Assets/_Prank/Runtime/CharacterPresentation.cs
using UnityEngine;

public class CharacterPresentation : MonoBehaviour
{
    [System.Serializable]
    public struct Slot {
        public string name;               // vd: "Top", "Bottom", "Body", "Hair"
        public SpriteRenderer renderer;
    }
    public Slot[] slots;

    public void SetSprite(string slotName, Sprite sprite){
        for (int i=0;i<slots.Length;i++){
            if (slots[i].name == slotName && slots[i].renderer){
                slots[i].renderer.sprite = sprite;
                return;
            }
        }
        Debug.LogWarning($"CharacterPresentation: slot '{slotName}' không tồn tại.");
    }
}