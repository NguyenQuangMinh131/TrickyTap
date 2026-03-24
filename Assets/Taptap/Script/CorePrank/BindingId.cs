// Assets/_Prank/Binding/BindingId.cs
using UnityEngine;

public class BindingId : MonoBehaviour {
    [SerializeField] string id; // ví dụ: "alarm", "blanket", "char_body", "door"
    public string Id => id;
}