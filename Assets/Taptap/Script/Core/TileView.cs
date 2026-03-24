using System.Collections;
using TapTap;
using UnityEngine;


namespace TapTap {
    [RequireComponent(typeof(BoxCollider2D))]
    public class TileView : MonoBehaviour {
        [Header("Refs")]
        public SpriteRenderer blockSR; // body
        public SpriteRenderer paintSR;
        public SpriteRenderer arrowSR;  // arrow overlay
        public bool isBonus;
        public GameObject magicSpark;
    
        [HideInInspector] public int r, c;
        [HideInInspector] public Dir dir;
        [HideInInspector] public bool removed;
        

        public void Setup(Sprite block, Sprite arrow, int r, int c, Dir d) {
            this.r = r; this.c = c; this.dir = d; this.removed = false;
            blockSR.sprite = block;
            arrowSR.sprite = arrow;
            arrowSR.transform.localEulerAngles = DirToEuler(d);
            paintSR.color = new Color32(187, 233, 255, 255);
            SetIsBonus(false);
        }


        static Vector3 DirToEuler(Dir d) => d switch {
            Dir.Right => new Vector3(0,0, -90f),
            Dir.Left => new Vector3(0,0, 90f),
            Dir.Up => new Vector3(0,0, 0f),
            Dir.Down => new Vector3(0,0, 180f),
            _ => Vector3.zero
        };


        public IEnumerator SlideOut(Vector3 worldDir, float distance = 10f, float dur = 0.35f) {
            if (removed) yield break;
            removed = true;
            var start = transform.position;
            var end = start + worldDir.normalized * distance;
            float t = 0f;
            while (t < 1f) {
                t += Time.deltaTime / dur;
                transform.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0f,1f,t));
                yield return null;
            }
            gameObject.SetActive(false);
        }
        
        public void Pulse(float scale=1.06f, float dur=0.08f) { StartCoroutine(PulseCo(scale,dur)); }
        IEnumerator PulseCo(float scale, float dur){
            var t = 0f; var start = transform.localScale; var up = start * scale;
            while (t < 1f){ t += Time.deltaTime/dur; transform.localScale = Vector3.Lerp(start, up, t); yield return null; }
            t = 0f; while (t < 1f){ t += Time.deltaTime/dur; transform.localScale = Vector3.Lerp(up, start, t); yield return null; }
        }
        
        // === Helpers for Auto Solve ===
        public void RemoveAnimated(float distance = 10f, float dur = 0.2f)
        {
            // Dùng hướng của tile, không cần check CanRemove
            StartCoroutine(SlideOut(DirToVec(dir), distance, dur));
        }

        static Vector3 DirToVec(Dir d) => d switch {
            Dir.Left  => Vector3.left,
            Dir.Right => Vector3.right,
            Dir.Up    => Vector3.up,
            Dir.Down  => Vector3.down,
            _ => Vector3.right
        };

        public void SetIsBonus(bool bonus)
        {
            isBonus = bonus;
            magicSpark.SetActive(bonus);
        }
    }
}