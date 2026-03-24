using DG.Tweening;
using UnityEngine;

namespace TapTap {
    /// Tween trên child `visual`: localMove + localScale (root giữ nguyên).
    public class DotFXTween : MonoBehaviour {
        [Header("Visual (child with SpriteRenderer)")]
        public Transform visual; // gán sẵn nếu có prefab; nếu null sẽ tự tìm/auto-create
        SpriteRenderer _sr;

        [Header("Tweaks")]
        public float pullDist   = 0.35f;
        public float pullDur    = 0.3f;
        public float returnDur  = 0.3f;
        public float stretch    = 2.5f;
        public float squash     = 0.3f;
        public Ease  pullEase   = Ease.OutQuad;
        public Ease  returnEase = Ease.OutElastic;
        public float elasticAmp = 0.8f;
        public float elasticFreq= 1.4f;

        Vector3 _baseScale;
        Sequence _seq;

        void Awake() {
            EnsureVisual();
            _baseScale = visual.localScale;
        }

        void EnsureVisual() {
            if (visual == null) {
                // Ưu tiên child có SpriteRenderer
                var sr = GetComponentInChildren<SpriteRenderer>();
                if (sr != null) {
                    visual = sr.transform;
                    _sr = sr;
                    return;
                }
                // Nếu chưa có, tự tạo
                var go = new GameObject("visual");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = Vector3.zero;
                _sr = go.AddComponent<SpriteRenderer>();
                visual = go.transform;
            } else {
                _sr = visual.GetComponent<SpriteRenderer>();
                if (_sr == null) _sr = visual.gameObject.AddComponent<SpriteRenderer>();
            }
        }

        public void SetHomeHere() {
            // Root đứng yên tại đây; visual luôn tween local về (0,0)
            // Không cần lưu _home vì root không di chuyển
        }

        public void SetSprite(Sprite s, Color color, float worldScale) {
            EnsureVisual();
            if (_sr != null) {
                _sr.sprite = s;
                _sr.color  = color;
                _sr.sortingOrder = 10;
            }
            transform.localScale = Vector3.one;          // root scale = 1
            visual.localScale    = Vector3.one * worldScale; // scale đặt trên child
            _baseScale           = visual.localScale;    // scale gốc để về tròn
        }

        /// dir: hướng *world*. Tween sẽ quy đổi về local của root để di chuyển `visual`.
        public void Play(Vector3 dir, float? distOverride = null) {
            EnsureVisual();
            if (dir.sqrMagnitude < 1e-6f) dir = Vector3.right;
            dir.z = 0f; dir.Normalize();

            float dist = distOverride ?? pullDist;
            // Quy đổi hướng về local của root (để move local của visual)
            Vector3 localDir = transform.InverseTransformVector(dir);
            localDir.z = 0f;
            if (localDir.sqrMagnitude < 1e-6f) localDir = Vector3.right;
            localDir.Normalize();

            Vector3 endLocal = localDir * dist;

            // Chọn squash theo trục local mạnh hơn (ngang/dọc)
            bool horizontal = Mathf.Abs(localDir.x) >= Mathf.Abs(localDir.y);
            Vector3 squashScale = horizontal
                ? new Vector3(_baseScale.x * stretch, _baseScale.y * squash, _baseScale.z)
                : new Vector3(_baseScale.x * squash,  _baseScale.y * stretch, _baseScale.z);

            // Kill tween cũ
            _seq?.Kill();
            visual.DOKill();

            // Tạm set default elastic cho phase return
            float oldElastic = DOTween.defaultEaseOvershootOrAmplitude;
            float oldPeriod  = DOTween.defaultEasePeriod;
            DOTween.defaultEaseOvershootOrAmplitude = elasticAmp;
            DOTween.defaultEasePeriod               = elasticFreq;

            // Sequence: kéo ra (localMove+scale) → bật về (localMove+scale)
            _seq = DOTween.Sequence();
            _seq.Append(visual.DOLocalMove(endLocal, pullDur).SetEase(pullEase));
            _seq.Join  (visual.DOScale(squashScale, pullDur).SetEase(pullEase));

            _seq.Append(visual.DOLocalMove(Vector3.zero, returnDur).SetEase(returnEase));
            _seq.Join  (visual.DOScale(_baseScale, returnDur).SetEase(returnEase));

            _seq.OnComplete(() => {
                visual.localPosition = Vector3.zero;
                visual.localScale    = _baseScale;
                DOTween.defaultEaseOvershootOrAmplitude = oldElastic;
                DOTween.defaultEasePeriod               = oldPeriod;
            });
        }

        void OnDisable() {
            _seq?.Kill();
            if (visual != null) {
                visual.DOKill();
                visual.localPosition = Vector3.zero;
                visual.localScale    = _baseScale;
            }
        }
    }
}
