// Assets/_Prank/Runtime/UI/SafeAreaFitter.cs
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour {
    RectTransform rt;
    Rect lastSafe;
    Vector2 lastRes;
    ScreenOrientation lastOri;

    void OnEnable(){
        rt = GetComponent<RectTransform>();
        Apply();
    }

    void Update(){
        if (Application.isEditor) Apply();
        if (Screen.safeArea != lastSafe || 
            lastRes.x != Screen.width || lastRes.y != Screen.height ||
            lastOri != Screen.orientation){
            Apply();
        }
    }

    void Apply(){
        if (!rt) rt = GetComponent<RectTransform>();
        var sa = Screen.safeArea;
        var w = Screen.width;
        var h = Screen.height;

        Vector2 anchorMin = sa.position;
        Vector2 anchorMax = sa.position + sa.size;
        anchorMin.x /= w; anchorMin.y /= h;
        anchorMax.x /= w; anchorMax.y /= h;

        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        lastSafe = sa;
        lastRes = new Vector2(w, h);
        lastOri = Screen.orientation;
    }
}