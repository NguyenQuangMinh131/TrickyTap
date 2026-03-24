using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TapProbe : MonoBehaviour {
    Camera cam;
    void Awake(){ cam = Camera.main; }
    void Update(){
#if UNITY_ANDROID || UNITY_IOS
        if (Input.touchCount>0 && Input.GetTouch(0).phase==TouchPhase.Began){
            var p = Input.GetTouch(0).position;
            var w = cam.ScreenToWorldPoint(p);
            var hit = Physics2D.OverlapPoint(w);
            Debug.Log(hit ? $"[Probe] Hit: {hit.name}" : "[Probe] Hit: none");
        }
#endif
    }
}

