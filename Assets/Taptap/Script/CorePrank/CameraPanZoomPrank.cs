// Assets/_Prank/Runtime/CameraPanZoom.cs
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Camera))]
public class CameraPanZoomPrank : MonoBehaviour
{
    public float zoomSpeed = 6f;
    public float minOrtho = 3f, maxOrtho = 24f;
    public float panSpeed  = 1.0f;

    // World-bounds tính từ Background (đã trừ viewport)
    Rect _clampRect;           // biên thực sự có thể đặt tâm camera vào
    Camera cam;

    void Awake(){
        cam = GetComponent<Camera>();
        cam.orthographic = true;
    }

    // ====== Thiết lập bounds từ Background ======
    public void SetWorldBounds(Bounds worldBounds, float padding){
        // Lưu bounds gốc; _clampRect sẽ cập nhật mỗi frame theo orthographicSize/aspect
        _rawBounds = new Rect(
            worldBounds.min.x - padding,
            worldBounds.min.y - padding,
            worldBounds.size.x + 2*padding,
            worldBounds.size.y + 2*padding
        );
        UpdateClampRect();
        ClampToBoundsInstant();
    }

    Rect _rawBounds; // bounds phẳng 2D (x,y,w,h)

    void Update(){
        // --- Zoom ---
        float zoomDelta = 0f;

#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f) zoomDelta = -scroll * zoomSpeed * 10f;
#endif
        if (Input.touchCount >= 2){
            // Pinch
            var t0 = Input.GetTouch(0); var t1 = Input.GetTouch(1);
            if (t1.phase != TouchPhase.Began){
                float prev = (t0.position - t0.deltaPosition - (t1.position - t1.deltaPosition)).magnitude;
                float curr = (t0.position - t1.position).magnitude;
                zoomDelta = -(curr - prev) * 0.01f * zoomSpeed;
            }
        }
        if (Mathf.Abs(zoomDelta) > 0.0001f){
            ZoomAt(ScreenToWorld(GetZoomAnchor()), zoomDelta);
            UpdateClampRect();
            ClampToBoundsInstant();
        }

        // --- Pan ---
        Vector3 panDelta = Vector3.zero;

#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        // Kéo bằng chuột phải, không ảnh hưởng tap chuột trái
        if (Input.GetMouseButton(1) && !IsPointerOverUI()){
            if (!_dragActive){
                _dragActive = true; _lastWorld = ScreenToWorld(Input.mousePosition);
            } else {
                var w = ScreenToWorld(Input.mousePosition);
                panDelta = (_lastWorld - w) * panSpeed;
                _lastWorld = w;
            }
        } else _dragActive = false;
#endif

        // Mobile: 2 ngón pan (1 ngón để tap)
        if (Input.touchCount == 2){
            var t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began){ _lastWorld = ScreenToWorld(t.position); _dragActive = true; }
            else if (t.phase == TouchPhase.Moved && !IsPointerOverUI()){
                var w = ScreenToWorld(t.position);
                panDelta = (_lastWorld - w) * panSpeed;
                _lastWorld = w;
            }
        }

        if (panDelta.sqrMagnitude > 0f){
            transform.position += new Vector3(panDelta.x, panDelta.y, 0f);
            ClampToBoundsInstant();
        }
    }

    // viewport-anchored zoom (zoom về điểm giữa màn hình hoặc con trỏ)
    Vector3 GetZoomAnchor(){
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        return Input.mousePosition;
#else
        if (Input.touchCount >= 2) return 0.5f*(Input.GetTouch(0).position + Input.GetTouch(1).position);
        return new Vector3(Screen.width*0.5f, Screen.height*0.5f, 0f);
#endif
    }

    Vector3 _lastWorld; bool _dragActive;

    Vector3 ScreenToWorld(Vector3 sp){
        var w = cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, -cam.transform.position.z));
        w.z = 0; return w;
    }

    void ZoomAt(Vector3 worldCenter, float delta){
        float old = cam.orthographicSize;
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize + delta, minOrtho, maxOrtho);
        float k = cam.orthographicSize / old;
        transform.position = worldCenter + (transform.position - worldCenter) * k;
    }

    // Recompute clamp rect = rawBounds trừ nửa kích thước viewport
    void UpdateClampRect(){
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        _clampRect = new Rect(
            _rawBounds.xMin + halfW,
            _rawBounds.yMin + halfH,
            _rawBounds.width  - 2*halfW,
            _rawBounds.height - 2*halfH
        );
        // Nếu background nhỏ hơn viewport → ghim tại tâm
        if (_clampRect.width < 0) { _clampRect.x = _rawBounds.center.x; _clampRect.width = 0; }
        if (_clampRect.height< 0) { _clampRect.y = _rawBounds.center.y; _clampRect.height= 0; }
    }

    void ClampToBoundsInstant(){
        var p = transform.position;
        p.x = Mathf.Clamp(p.x, _clampRect.xMin, _clampRect.xMax);
        p.y = Mathf.Clamp(p.y, _clampRect.yMin, _clampRect.yMax);
        transform.position = p;
    }

    bool IsPointerOverUI(){
        if (EventSystem.current == null) return false;
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        return EventSystem.current.IsPointerOverGameObject();
#else
        if (Input.touchCount > 0) return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        return false;
#endif
    }
}
