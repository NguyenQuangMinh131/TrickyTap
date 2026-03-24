using UnityEngine;


namespace TapTap {
    public class LevelLoader : MonoBehaviour {
        public BoardController board;
        public LevelAsset levelToLoad;
        public Camera cam;


        void Start() {
            board.level = levelToLoad;
            board.Build();
            FitCamera();
        }
        
        public void LoadNow() {
            board.level = levelToLoad;
            board.Build();
            FitCamera();
        }

        void FitCamera() {
            if (!cam) cam = Camera.main;
            if (cam.orthographic) {
// simple fit by rows (vertical size)
                float h = board.level.rows * board.level.cellSize;
                cam.orthographicSize = Mathf.Max(3f, h * 0.6f);
            }
        }
    }
}