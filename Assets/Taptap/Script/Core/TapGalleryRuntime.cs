using UnityEngine;

namespace TapTap {
    public class TapGalleryRuntime : MonoBehaviour {
        [Header("Refs in Scene")]
        public BoardController board;     // gán BoardController trong scene
        public LevelLoader loader;        // gán LevelLoader (để set levelToLoad)
        public Camera cam;                // MainCamera; optional
        public CameraPanZoom cameraPanZoom;
        [Header("Registry")]
        public TapGalleryRegistry registry; // gán asset registry

        void Start() {
            TapTarget.GlobalBlocked = true;
            // lấy key do Prank scene truyền sang
            var key = TapGalleryBridge.RequestKey; // từ cầu nối
            if (registry == null) {
                Debug.LogError("TapGalleryRuntime: registry chưa gán!");
                FailEarly();
                return;
            }

            var level = registry.Get(key);
            if (level == null) {
                Debug.LogError($"TapGalleryRuntime: không tìm thấy LevelAsset cho key '{key}'");
                FailEarly();
                return;
            }

            // nạp đúng level
            loader.levelToLoad = level;
            loader.board = board;
            loader.cam = cam ? cam : Camera.main;
            //loader.SendMessage("Start"); // hoặc gọi trực tiếp: loader.Start() nếu bạn để public; hoặc refactor thành LoadNow()
            loader.LoadNow();
            OnTapLevelStart(level);
            // lắng nghe hoàn thành
            board.Cleared += OnCleared;
        }

        void OnDestroy() {
            if (board != null) board.Cleared -= OnCleared;
        }

        void OnCleared() {
            // báo về Prank scene là xong
            TapGalleryBridge.Resolve(true);
        }

        void FailEarly() {
            TapGalleryBridge.Resolve(false);
        }
        
        void OnTapLevelStart(LevelAsset level)
        {
            if (!cameraPanZoom) cameraPanZoom = Camera.main.GetComponent<TapTap.CameraPanZoom>();

            float w = level.cols * level.cellSize;
            float h = level.rows * level.cellSize;
            Vector2 center = board.transform.position;

            var rect = new Rect(center.x - w*0.5f, center.y - h*0.5f, w, h);

            if (cameraPanZoom.fitOnTapStart)
                cameraPanZoom.FitAndZoom(rect, 0);
        }
    }
}