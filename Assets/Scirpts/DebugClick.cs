using UnityEngine;

public class DebugClick : MonoBehaviour
{
    private void OnMouseDown()
    {
        Debug.Log("Clicked on: " + gameObject.name);
    }
}
