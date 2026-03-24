using System.Collections;
using UnityEngine;

namespace TapTap {
    [RequireComponent(typeof(Camera))]
    public class CameraPanZoom : MonoBehaviour {
        [Header("Zoom")]
        public float zoomSpeed = 5f;
        public float minOrtho = 3f;
        public float maxOrtho = 30f;

        [Header("Pan")]
        public float panSpeed = 1f;                // hệ số pan theo pixel
        public Rect bounds = new Rect(-50,-50,100,100);

        [Header("Fit & Zoom on start")]
        public bool fitOnTapStart = true;
        public float fitMargin = 0.5f;
        public float fitDuration = 0.35f;
        public float zoomInOrtho = 6f;
        public float zoomDuration = 0.25f;
        public float zoomDelayAfterFit = 0.08f;

        [Header("Clamp Options")]
        public bool enableClamp = true;
        public bool lockWhenOversized = false;
        public bool restrictZoomToBounds = true;  // <-- thêm mới: chặn zoom-out vượt bounds
        public float boundsPadding = 0f;          // <-- padding nhỏ nếu cần (world units)

        Camera cam;
        Coroutine animCo;

        // drag state (OLD input)
        bool dragging;
        int  dragBtn = -1;                 // 0/1/2
        Vector2 prevMousePos;              // pixel
        Vector2 lastTouchPos;              // pixel

        void Awake() {
            cam = GetComponent<Camera>();
            cam.orthographic = true;
            if (transform.position.z >= -0.01f) {
                var p = transform.position; p.z = -10f; transform.position = p;
            }
        }

        void Update() {
            if (restrictZoomToBounds) {
                float dynMax = MaxOrthoByBounds();
                if (cam.orthographicSize > dynMax) cam.orthographicSize = dynMax;
            }
            HandlePan_Old();
            HandleZoom_Old();
            ClampToBounds();
        }

        // ===================== OLD INPUT (chuột + 1 ngón) =====================
        void HandlePan_Old() {
            float worldPerPixel = (2f * cam.orthographicSize) / Mathf.Max(1, Screen.height);

            // --- Mouse ---
            if (!dragging && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))) {
                for (int b=0;b<=2;b++) if (Input.GetMouseButtonDown(b)) { dragBtn = b; break; }
                dragging     = true;
                prevMousePos = (Vector2)Input.mousePosition;
            }

            if (dragging && dragBtn >= 0) {
                if (Input.GetMouseButton(dragBtn)) {
                    Vector2 now = (Vector2)Input.mousePosition;
                    Vector2 pixelDelta = now - prevMousePos;
                    prevMousePos = now;

                    if (pixelDelta.sqrMagnitude > 0f) {
                        Vector3 worldDelta = new Vector3(-pixelDelta.x * worldPerPixel * panSpeed,
                                                         -pixelDelta.y * worldPerPixel * panSpeed, 0f);
                        transform.position += worldDelta;
                    }
                }
                if (Input.GetMouseButtonUp(dragBtn)) {
                    dragging = false; dragBtn = -1;
                }
            }

            // --- One-finger touch ---
            if (Input.touchCount == 1) {
                var t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Began) {
                    lastTouchPos = t.position;
                } else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) {
                    Vector2 pixelDelta = t.position - lastTouchPos;
                    lastTouchPos = t.position;

                    Vector3 worldDelta = new Vector3(-pixelDelta.x * worldPerPixel * panSpeed,
                                                     -pixelDelta.y * worldPerPixel * panSpeed, 0f);
                    transform.position += worldDelta;
                }
            } else if (Input.touchCount == 0) {
                // kết thúc kéo khi rời tay
                if (dragging && dragBtn < 0) dragging = false;
            }
        }

        void HandleZoom_Old() {
            // Chuột: wheel zoom tại con trỏ
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.0001f) {
                Vector3 pivot = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Mathf.Abs(cam.transform.position.z)));
                ZoomAt(pivot, -scroll * zoomSpeed * 10f);
            }

            // Touch: pinch 2 ngón
            if (Input.touchCount >= 2) {
                var t0 = Input.GetTouch(0);
                var t1 = Input.GetTouch(1);
                float prevDist = (t0.position - t0.deltaPosition - (t1.position - t1.deltaPosition)).magnitude;
                float currDist = (t0.position - t1.position).magnitude;
                float delta = currDist - prevDist;

                Vector2 mid = 0.5f * (t0.position + t1.position);
                Vector3 pivot = cam.ScreenToWorldPoint(new Vector3(mid.x, mid.y, Mathf.Abs(cam.transform.position.z)));
                ZoomAt(pivot, -delta * 0.01f * zoomSpeed);
            }
        }

        // ===================== CORE =====================
        void ZoomAt(Vector3 worldCenter, float delta) {
            float old = cam.orthographicSize;
            float target = Mathf.Clamp(old + delta, minOrtho, restrictZoomToBounds ? MaxOrthoByBounds() : maxOrtho);
            if (Mathf.Approximately(target, old)) return;

            float k = target / old;
            var pos = transform.position;
            cam.orthographicSize = target;
            transform.position = worldCenter + (pos - worldCenter) * k;

            ClampToBounds();
        }

        void ClampToBounds() {
            if (!enableClamp) return;
            if (bounds.width <= 0f || bounds.height <= 0f) return;

            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;

            float pad = Mathf.Max(0f, boundsPadding);

            bool overX = (halfW * 2f) >= (bounds.width  - 2f * pad) - 1e-4f;
            bool overY = (halfH * 2f) >= (bounds.height - 2f * pad) - 1e-4f;

            var p = transform.position;

            if (overX) {
                if (lockWhenOversized) p.x = bounds.center.x; // neo tâm trục X
                // else: cho trượt tự do (không khuyến nghị)
            } else {
                float minX = bounds.xMin + halfW + pad;
                float maxX = bounds.xMax - halfW - pad;
                p.x = Mathf.Clamp(p.x, minX, maxX);
            }

            if (overY) {
                if (lockWhenOversized) p.y = bounds.center.y; // neo tâm trục Y
            } else {
                float minY = bounds.yMin + halfH + pad;
                float maxY = bounds.yMax - halfH - pad;
                p.y = Mathf.Clamp(p.y, minY, maxY);
            }

            transform.position = p;
        }


        // ===================== FIT SEQUENCE =====================
        public void FitAndZoom(Rect worldBounds, float targetZoomOrtho) {
            if (animCo != null) StopCoroutine(animCo);
            animCo = StartCoroutine(FitAndZoomCo(worldBounds, targetZoomOrtho));
        }

        IEnumerator FitAndZoomCo(Rect r, float targetZoomOrtho) {
            float targetFitOrtho = OrthoToFit(r, fitMargin);
            Vector3 targetPos = new Vector3(r.center.x, r.center.y, transform.position.z);

            yield return SmoothMoveZoom(targetPos, targetFitOrtho, fitDuration);

            if (targetZoomOrtho > 0f) {
                yield return new WaitForSeconds(zoomDelayAfterFit);
                float zOrtho = Mathf.Clamp(targetZoomOrtho, minOrtho, maxOrtho);
                yield return SmoothMoveZoom(targetPos, zOrtho, zoomDuration);
            }

            animCo = null;
        }

        float OrthoToFit(Rect r, float margin) {
            float halfH = r.height * 0.5f + margin;
            float halfW = (r.width * 0.5f + margin) / cam.aspect;
            return Mathf.Clamp(Mathf.Max(halfH, halfW), minOrtho, maxOrtho);
        }

        IEnumerator SmoothMoveZoom(Vector3 targetPos, float targetOrtho, float dur) {
            if (restrictZoomToBounds) targetOrtho = Mathf.Min(targetOrtho, MaxOrthoByBounds());

            float t = 0f;
            Vector3 p0 = transform.position;
            float o0 = cam.orthographicSize;

            while (t < 1f) {
                t += Time.deltaTime / Mathf.Max(0.0001f, dur);
                float k = Mathf.SmoothStep(0f, 1f, t);

                // Lerp từng frame + clamp từng frame
                float stepOrtho = Mathf.Lerp(o0, targetOrtho, k);
                if (restrictZoomToBounds) stepOrtho = Mathf.Min(stepOrtho, MaxOrthoByBounds());
                cam.orthographicSize = stepOrtho;

                transform.position = Vector3.Lerp(p0, targetPos, k);
                ClampToBounds();
                yield return null;
            }
        }
        
        float MaxOrthoByBounds() {
            // Trả về giá trị orthographicSize tối đa sao cho viewport không vượt bounds
            // ortho <= min( bounds.height/2, bounds.width/(2*aspect) )
            if (bounds.width <= 0f || bounds.height <= 0f) return maxOrtho;

            float pad = Mathf.Max(0f, boundsPadding);
            float halfH = (bounds.height * 0.5f) - pad;
            float halfW = (bounds.width  * 0.5f) - pad;
            if (halfH <= 0f || halfW <= 0f) return minOrtho; // bounds quá nhỏ

            float limitByH = halfH;
            float limitByW = halfW / cam.aspect;
            return Mathf.Min(maxOrtho, Mathf.Max(minOrtho, Mathf.Min(limitByH, limitByW)));
        }
    }
}
