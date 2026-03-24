using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;


namespace TapTap
{
    public class BoardController : MonoBehaviour
    {
        [Header("Config")] public LevelAsset level;
        public TileView tilePrefab;
        public Transform tilesRoot;
        public SpriteRenderer backgroundSR;


        [Header("Generated")] public TileView[,] grid; // [r,c]
        int rows, cols;
        float cell;

        public Sprite dotSprite;            // 1px/white sprite
        public Transform dotsRoot;          // rỗng, để chứa các dot
        [Range(0.05f, 1f)] public float dotSize = 0.25f;
        int remainingTiles;
        public event Action Cleared; 
        public float autoSolveSpeed = 0.03f;
        public bool IsSolving { get; private set; }
        public bool buildAsync = true;
        public int  buildChunk = 150;
        
        // Camera fit sau khi lộ nền
        public TapTap.CameraPanZoom camCtrl;
        [Header("View Item After Reveal")]
        public float viewItemMargin = 0.5f;   // lề fit thêm quanh item (world units)
        public float viewItemZoomOrtho = 0f;  // 0 = chỉ fit; >0 = fit xong zoom nhẹ đến ortho này
        public float viewItemDelay = 0.1f; 
        
        public enum BoosterType { Hint, Bomb, AutoSolve, InfiniteLives }

        [Header("Bonus Progress")]
        [Range(0f, 1f)] public float bonusProgress = 0f;     // 0..1
        [Range(0.01f, 1f)] public float progressPerCollect = 0.25f; // mỗi lần CollectBonus cộng bao nhiêu
        public System.Action<float> OnBonusProgressChanged;   // gửi 0..1
        public System.Action<BoosterType> OnBoosterGranted;   // hiển thị UI khi nhận booster
        public System.Action<BoosterType> OnBoosterUse;   // hiển thị UI khi nhận booster
        
        /*[Header("Booster Inventory")]
        public int boosterHint = 0;
        public int boosterBomb = 0;
        public int boosterAutoSolve = 0;*/

        [Header("Infinite Lives")]
        public float infiniteLivesDuration = 12f; // giây “vô hạn chọn sai”
        bool infiniteLivesActive = false;
        float infiniteLivesRemain = 0f;
        public System.Action<bool,float> OnInfiniteLivesChanged; // (active, remain)
        
        public enum RevealPattern { CenterOut, RowWave, Spiral, Random, FromLastTap }

        [Header("Dot Reveal")]
        public bool useDotReveal = true;
        public RevealPattern revealPattern = RevealPattern.CenterOut;
        [Range(0f, 1f)] public float dotRevealHold = 0.15f;     // giữ dot sau khi hiện
        [Range(0.02f, 0.5f)] public float dotAppearDur = 0.12f; // thời gian 1 dot hiện
        [Range(0.0f, 0.3f)] public float dotStagger = 0.015f;   // độ trễ giữa các dot
        public float dotOverScale = 1.15f; // dot hơi nở rồi co về (overshoot)
        Vector2Int _lastRemovedRC = new Vector2Int(-1,-1); 
        
        [Header("HP")]
        public int maxHP = 3;
        [SerializeField] int hp;  // current
        public System.Action<int,int> OnHPChanged;   // (hp, maxHP)
        public System.Action OnPlayerDead;           // khi HP = 0
        public CameraShaker shaker;
        public int CurrentHP => hp;
        public int MaxHP => maxHP;
        
        [HideInInspector] public bool inputLocked = false;
// Gọi khi Build xong
        void Start()
        {
            if (backgroundSR) FitBackgroundToBoard();
            inputLocked = false;
            InitHP();
        }
        
        void Update()
        {
            if (infiniteLivesActive)
            {
                infiniteLivesRemain -= Time.deltaTime;
                if (infiniteLivesRemain <= 0f)
                {
                    infiniteLivesActive = false;
                    infiniteLivesRemain = 0f;
                    OnInfiniteLivesChanged?.Invoke(false, 0f);
                }
                else
                {
                    OnInfiniteLivesChanged?.Invoke(true, infiniteLivesRemain);
                }
            }
        }

// Trong Build(): sau khi set backgroundSR.sprite = level.background;
        
        public void Build()
        {
            Clear();
            rows = level.rows;
            cols = level.cols;
            cell = level.cellSize;
            remainingTiles = 0;

// background
            if (backgroundSR && level.background) backgroundSR.sprite = level.background;

            grid = new TileView[rows, cols];
// place tiles
            foreach (var t in level.tiles)
            {
                var tv = Instantiate(tilePrefab, tilesRoot);
                var pos = GridToWorld(t.r, t.c);
                tv.transform.position = pos;
                tv.transform.localScale = Vector3.one * cell; // simple scale coupling
                tv.Setup(level.tileSprite, level.arrowSprite, t.r, t.c, t.dir);
                var col = SampleColorFromBackground(t.r, t.c);
                tv.arrowSR.color = ArrowTint(col);
                grid[t.r, t.c] = tv;
                remainingTiles++;
            }
            if (backgroundSR && level.background) {
                FitBackgroundToBoard();
                backgroundSR.enabled = false;          // ẩn nền đến khi xong
            }
            
        }
        
        // BoardController.cs (mới) – scale/fit background
        void FitBackgroundToBoard() {
            if (!backgroundSR || !level?.background) return;

            var s = level.background;
            // kích thước sprite (đơn vị world) trước khi scale
            float spriteW = s.rect.width  / s.pixelsPerUnit;
            float spriteH = s.rect.height / s.pixelsPerUnit;

            float boardW = level.cols * level.cellSize;
            float boardH = level.rows * level.cellSize;

            float sx = boardW / spriteW;
            float sy = boardH / spriteH;

            // scale vừa khít cả 2 chiều, giữ pixel correct (không dùng DrawMode)
            backgroundSR.transform.position = transform.position; // đúng tâm board
            backgroundSR.transform.localScale = new Vector3(sx, sy, 1f);
            backgroundSR.sortingOrder = 0; // dưới tile
        }



        public void Clear()
        {
            if (tilesRoot == null) return;
            for (int i = tilesRoot.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(tilesRoot.GetChild(i).gameObject);
            }

            grid = null;
        }


        public Vector3 GridToWorld(int r, int c)
        {
            return transform.position + new Vector3((c - (cols - 1) * 0.5f) * cell, ((rows - 1) * 0.5f - r) * (cell /*- cell*0.13f*/), 0f);
        }


        public bool CanRemove(int r, int c)
        {
            var tv = grid[r, c];
            if (tv == null || tv.removed) return false;


            switch (tv.dir)
            {
                case Dir.Left: return IsClearRow(r, c - 1, -1);
                case Dir.Right: return IsClearRow(r, c + 1, +1);
                case Dir.Up: return IsClearCol(r - 1, c, -1);
                case Dir.Down: return IsClearCol(r + 1, c, +1);
            }

            return false;
        }

        public bool IsBonus(int r, int c)
        {
            var tv = grid[r, c];
            if (tv == null || tv.removed) return false;
            return tv.isBonus;
        }

        bool IsClearRow(int r, int startC, int step)
        {
            for (int cc = startC; cc >= 0 && cc < cols; cc += step)
            {
                var other = grid[r, cc];
                if (other != null && !other.removed) return false;
            }

            return true;
        }

        bool IsClearCol(int startR, int c, int step)
        {
            for (int rr = startR; rr >= 0 && rr < rows; rr += step)
            {
                var other = grid[rr, c];
                if (other != null && !other.removed) return false;
            }

            return true;
        }


        public void Remove(int r, int c) {
            if (!CanRemove(r,c)) return;
            var dotFx = SpawnDotAt(r, c);  
            
            var tv = grid[r, c];
            if (tv.isBonus) CollectBonus();
            Vector3 dir = tv.dir switch {
                Dir.Left => Vector3.left,
                Dir.Right => Vector3.right,
                Dir.Up => Vector3.up,
                Dir.Down => Vector3.down,
                _ => Vector3.right
            };
            dotFx?.Play(dir, distOverride: 0.45f * level.cellSize);
            StartCoroutine(tv.SlideOut(dir));
            OnTileRemovedForScore();
            _lastRemovedRC = new Vector2Int(r,c);
            remainingTiles--;
            if (remainingTiles <= 0) StartCoroutine(RevealBackgroundCo());
        }
        
        DotFXTween SpawnDotAt(int r, int c) {
            if (!level.background || !dotSprite || dotsRoot == null) return null;

            var pos = GridToWorld(r, c);

            // Root (neo)
            var root = new GameObject($"dot_{r}_{c}");
            root.transform.SetParent(dotsRoot, worldPositionStays:false);
            root.transform.position = pos + new Vector3(0,0,0.01f);
            root.transform.localScale = Vector3.one; // root = 1

            // Add FX (tự tạo/find child 'visual' + SpriteRenderer)
            var fx = root.AddComponent<TapTap.DotFXTween>();
            var col = SampleColorFromBackground(r, c);

            // scale dot theo cellSize*dotSize nhưng ĐẶT TRÊN CHILD
            float childScale = level.cellSize * dotSize;
            fx.SetSprite(dotSprite, col, childScale);
            fx.SetHomeHere();

            return fx;
        }

        
        Color SampleColorFromBackground(int r, int c) {
            var sprite = level.background;
            var tex = sprite.texture;               // cần Read/Write Enabled
            var rect = sprite.textureRect;
            // map center của ô tới toạ độ texture
            float u = (c + 0.5f) / level.cols;
            float v = (r + 0.5f) / level.rows;
            float px = rect.x + u * rect.width;
            float py = rect.y + (1f - v) * rect.height;

            // Supersample 3x3 mịn hơn
            int ix = Mathf.RoundToInt(px), iy = Mathf.RoundToInt(py);
            Color acc = Color.black; int n=0;
            for (int dy=-1; dy<=1; dy++)
            for (int dx=-1; dx<=1; dx++) {
                int x = Mathf.Clamp(ix+dx, 0, tex.width-1);
                int y = Mathf.Clamp(iy+dy,  0, tex.height-1);
                acc += tex.GetPixel(x,y); n++;
            }
            var col = acc / n;
            // nếu nền có alpha thấp, tăng sáng nhẹ cho dễ thấy
            if (col.a < 0.2f) col = Color.Lerp(col, Color.white, 0.25f);
            col.a = 1f;
            return col;
        }
        
        Color ArrowTint(Color c)
        {
            // tăng sáng + bão hòa nhẹ để mũi tên nổi hơn
            Color.RGBToHSV(c, out var h, out var s, out var v);
            s = Mathf.Clamp01(s * 1.15f);
            v = Mathf.Clamp01(v * 1.25f);
            var o = Color.HSVToRGB(h, s, v);
            o.a = 1f;
            return o;
        }
        
        IEnumerator RevealBackgroundCo()
        {
            // Bật/cấu hình nền: để alpha 0 lúc đầu
            if (backgroundSR) {
                backgroundSR.enabled = true;
                var bc = backgroundSR.color; bc.a = 0f; backgroundSR.color = bc;
                backgroundSR.sortingOrder = 10; // trên tiles
            }

            if (!useDotReveal) {
                // Nhánh cũ: chỉ fade out dot hiện có
                var srs = dotsRoot ? dotsRoot.GetComponentsInChildren<SpriteRenderer>() : new SpriteRenderer[0];
                float t = 0f, dur = 0.4f;
                var startCols = new Color[srs.Length];
                for (int i=0;i<srs.Length;i++) startCols[i] = srs[i].color;
                while (t < 1f) {
                    t += Time.deltaTime / dur;
                    float a = 1f - t;
                    for (int i=0;i<srs.Length;i++) { var c = startCols[i]; c.a = a; srs[i].color = c; }
                    yield return null;
                }
                if (dotsRoot) dotsRoot.gameObject.SetActive(false);
                // Fit & Zoom (giữ nguyên đoạn cũ)
                yield return DoCameraViewAfterReveal();
                Cleared?.Invoke();
                yield break;
            }

            // ==== NEW: Reveal bằng dot ====

            // 1) Đảm bảo có FULL lưới dot (kể cả ô không spawn trước đó)
            var allDots = EnsureFullDotMosaic(); // trả về danh sách (r,c, sr, root, visualScale)

            // 2) Chuẩn bị dot alpha=0, scale=0
            foreach (var d in allDots) {
                var c = d.sr.color; c.a = 0f; d.sr.color = c;
                d.root.localScale = Vector3.one;            // root = 1
                d.visual.localScale = Vector3.zero;         // visual sẽ tween scale
            }

            // 3) Tính delay theo pattern
            Vector2 centerRC = new Vector2((rows-1)/2f, (cols-1)/2f);
            float maxDelay = 0f;
            foreach (var d in allDots) {
                float delay = ComputeStagger(d.r, d.c, revealPattern, centerRC, _lastRemovedRC, dotStagger);
                d.delay = delay;
                if (delay > maxDelay) maxDelay = delay;
            }

            // 4) Stagger tween dot: scale 0 -> overScale -> 1, alpha 0 -> 1
            foreach (var d in allDots) {
                var sr = d.sr;
                var visual = d.visual;

                // scale overshoot
                Sequence seq = DOTween.Sequence();
                seq.AppendInterval(d.delay);
                seq.Append(visual.DOScale(Vector3.one * (dotOverScale * d.baseScale), dotAppearDur * 0.65f).SetEase(Ease.OutQuad));
                seq.Append(visual.DOScale(Vector3.one * d.baseScale, dotAppearDur * 0.35f).SetEase(Ease.OutQuad));

                // alpha in song song
                var c = sr.color; c.a = 0f; sr.color = c;
                sr.DOFade(1f, dotAppearDur).SetDelay(d.delay).SetEase(Ease.Linear);
            }

            // 5) Đợi tất cả dot hiện xong + giữ một nhịp
            yield return new WaitForSeconds(maxDelay + dotAppearDur + dotRevealHold);

            // 6) Crossfade: nền alpha 0 -> 1, dot alpha 1 -> 0
            float cross = 0.35f;
            if (backgroundSR) backgroundSR.DOFade(1f, cross).SetEase(Ease.InOutSine);

            foreach (var d in allDots) d.sr.DOFade(0f, cross).SetEase(Ease.InOutSine);

            yield return new WaitForSeconds(cross);

            // 7) Ẩn dot
            if (dotsRoot) dotsRoot.gameObject.SetActive(false);

            // Camera fit & zoom như cũ
            yield return DoCameraViewAfterReveal();

            Cleared?.Invoke();
        }

        IEnumerator DoCameraViewAfterReveal()
        {
            if (camCtrl != null)
            {
                yield return new WaitForSeconds(viewItemDelay);
                FitAndZoom();
            }
            // cho camera một nhịp (nếu cần)
            yield return new WaitForSeconds(3f);
        }

        private void FitAndZoom()
        {
            float oldMargin = camCtrl.fitMargin;
            camCtrl.fitMargin = viewItemMargin;
            var rect = GetBoardWorldRect();
            camCtrl.FitAndZoom(rect, viewItemZoomOrtho);
            camCtrl.fitMargin = oldMargin;
        }
        
        public IEnumerator BombAt(int r, int c, float radiusCells = 2f, bool ignoreCanRemove = true)
        {
            inputLocked = true;
            FitAndZoom();
            var warningDur = 2f;
            yield return new WaitForSeconds(0.5f);
            float rr2 = radiusCells * radiusCells;
            List<Tuple<TileView, float>> bombTileViews = new ();
            for (int i=0;i<level.rows;i++)
            for (int j=0;j<level.cols;j++) {
                var tv = grid[i,j];
                if (!tv || tv.removed) continue;
                
                float d2 = (i-r)*(i-r) + (j-c)*(j-c);
                if (d2 <= rr2) {
                    if (ignoreCanRemove || CanRemove(i,j)) {
                        HighlightBombAt(i, j, null, warningDur/2);
                        bombTileViews.Add(Tuple.Create(tv, d2));
                    }
                }
            }
            yield return new WaitForSeconds(warningDur);
            if (bombTileViews.Count > 0)
            {
                for (int i = 0; i < bombTileViews.Count; i++)
                {
                    var tv = bombTileViews[i].Item1;
                    var d2 = bombTileViews[i].Item2;
                    var row = tv.r;
                    var col = tv.c;
                    var dotFx = SpawnDotAt(row,col);
                    Vector3 dir = (GridToWorld(row,col) - GridToWorld(r,c)).normalized;
                    float pull = level.cellSize * 0.35f * Mathf.Clamp01(1f - Mathf.Sqrt(d2)/radiusCells);
                    dotFx?.Play(dir, distOverride: 0.45f * level.cellSize);
                    StartCoroutine(tv.SlideOut(Vector3.up * 0.1f)); // hướng “văng” nhẹ
                    remainingTiles--;
                }
            }
            
            if (remainingTiles <= 0) StartCoroutine(RevealBackgroundCo());
            // TODO: hook VFX/SFX tại GridToWorld(r,c)
            inputLocked = false;
        }
        
        public bool TryPickRandomSolvable(out int rr, out int cc) {
            var list = new System.Collections.Generic.List<(int,int)>();
            for (int r=0;r<level.rows;r++)
            for (int c=0;c<level.cols;c++) if (grid[r,c] && !grid[r,c].removed && CanRemove(r,c)) list.Add((r,c));
            if (list.Count==0){ rr=cc=-1; return false; }
            var p = list[Random.Range(0, list.Count)]; rr=p.Item1; cc=p.Item2; return true;
        }
        
        public bool TryPickRandomAvailable(out int rr, out int cc) {
            var list = new System.Collections.Generic.List<(int,int)>();
            for (int r=0;r<level.rows;r++)
            for (int c=0;c<level.cols;c++) if (grid[r,c] && !grid[r,c].removed && !IsBonus(r,c)) list.Add((r,c));
            if (list.Count==0){ rr=cc=-1; return false; }
            var p = list[Random.Range(0, list.Count)]; rr=p.Item1; cc=p.Item2; return true;
        }
        
        public float comboWindow = 1.0f;
        float lastRemoveTime = -999f; int comboCount = 0; int bestCombo = 0;

        void OnTileRemovedForScore() {
            float now = Time.time;
            comboCount = (now - lastRemoveTime <= comboWindow) ? comboCount + 1 : 1;
            lastRemoveTime = now;
            bestCombo = Mathf.Max(bestCombo, comboCount);
            // TODO: tính điểm/nhân combo & UI popup
            if (bestCombo >= 5)
            {
                bestCombo = 0;
                comboCount = 0;
                var r = 0;
                var c = 0;
                TryPickRandomAvailable(out r, out c);
                HighlightBonusAt(r,c);
                Debug.Log($"highlighted bonus at {r} {c}");
            }
        }
        
        public Sprite highlightSprite; // 1 sprite tròn mềm (additive càng đẹp)

        private TileView GetTileAt(int r, int c)
        {
            if(r < 0 || r >= level.rows || c < 0 || c >= level.cols) return null;
            if(grid == null || grid[r,c].removed) return null;
            return grid[r,c];
        }
        public void HighlightBonusAt(int r, int c, Color? color = null, float dur=0.6f) {
            
            var col = color ?? Color.yellow; 
            var tileAt = GetTileAt(r,c);
            if (tileAt == null) return;
            tileAt.SetIsBonus(true);
            var sr = tileAt.paintSR;
            sr.color = new Color32(255, 255, 0, 255);
            //float s0 = level.cellSize * 0.6f, s1 = level.cellSize * 1.4f;
            //StartCoroutine(HighlightCo(go.transform, sr, s0, s1, dur));
        }

        public void CollectBonus()
        {
            bonusProgress = Mathf.Clamp01(bonusProgress + progressPerCollect);
            OnBonusProgressChanged?.Invoke(bonusProgress);

            if (bonusProgress >= 1f)
            {
                bonusProgress -= 1f; // reset vòng mới
                OnBonusProgressChanged?.Invoke(bonusProgress);

                // chọn booster ngẫu nhiên (có thể chỉnh tỉ lệ)
                BoosterType reward = RollBooster();
                GrantBooster(reward);
                OnBoosterGranted?.Invoke(reward);
            }
        }
        
        BoosterType RollBooster()
        {
            // Tỉ lệ ví dụ: Hint 35%, Bomb 25%, AutoSolve 20%, Infinite 20%
            float r = Random.value;
            if (r < 0.45f) return BoosterType.Hint;
            if (r < 0.80f) return BoosterType.Bomb;
            if (r < 0.90f) return BoosterType.AutoSolve;
            return BoosterType.InfiniteLives;
        }

        void GrantBooster(BoosterType t)
        {
            switch (t)
            {
                case BoosterType.Hint:
                case BoosterType.Bomb:
                case BoosterType.AutoSolve:
                    AddBooster(t, 1);                 // ❗️persist + bắn OnItemChanged
                    break;
                case BoosterType.InfiniteLives:
                    ActivateInfiniteLives(infiniteLivesDuration);
                    break;
            }
        }

        public void ActivateInfiniteLives(float duration)
        {
            infiniteLivesActive = true;
            infiniteLivesRemain = duration;
            OnInfiniteLivesChanged?.Invoke(true, infiniteLivesRemain);
        }
        
        public void HighlightHintAt(int r, int c, Color? color = null, float dur=0.6f) {
            var go = new GameObject($"hint_{r}_{c}");
            go.transform.SetParent(dotsRoot, false);
            go.transform.position = GridToWorld(r,c) + new Vector3(0,0,0.02f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = highlightSprite ?? dotSprite;
            sr.sortingOrder = 12; // dưới tile
            var col = color ?? SampleColorFromBackground(r,c);
            //col = Color.Lerp(col, Color.white, 0.35f); col.a = 0.9f; 
            var tileAt = GetTileAt(r,c);
            if (tileAt == null) return;
            //var sr = tileAt.paintSR;
            sr.color = new Color32(0, 255, 0, 255);
            float s0 = level.cellSize * 0.6f, s1 = level.cellSize * 1.4f;
            StartCoroutine(HighlightCo(go.transform, sr, s0, s1, dur));
        }
        
        public void HighlightBombAt(int r, int c, Color? color = null, float dur=0.6f) {
            var go = new GameObject($"boom_{r}_{c}");
            go.transform.SetParent(dotsRoot, false);
            go.transform.position = GridToWorld(r,c) + new Vector3(0,0,0.02f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = highlightSprite ?? dotSprite;
            sr.sortingOrder = 12; // dưới tile
            var col = color ?? SampleColorFromBackground(r,c);
            //col = Color.Lerp(col, Color.white, 0.35f); col.a = 0.9f; 
            var tileAt = GetTileAt(r,c);
            if (tileAt == null) return;
            //var sr = tileAt.paintSR;
            sr.color = new Color32(255, 0, 0, 255);
            float s0 = level.cellSize * 0.6f, s1 = level.cellSize * 1.4f;
            StartCoroutine(HighlightCo(go.transform, sr, s0, s1, dur));
        }
        
        IEnumerator HighlightCo(Transform t, SpriteRenderer sr, float s0, float s1, float dur){
            float t0=0f; t.localScale = Vector3.one * s0;
            while (t0 < 1f)
            {
                t0+=Time.deltaTime/dur; 
                t.localScale = Vector3.one*Mathf.Lerp(s0,s1,t0); 
                var c=sr.color; 
                c.a=1f-t0; 
                sr.color=c; 
                yield return null;
            }

            t0 = 0f;
            
            while (t0 < 1f)
            {
                t0+=Time.deltaTime/dur; 
                t.localScale = Vector3.one*Mathf.Lerp(s0,s1,t0); 
                var c=sr.color; 
                c.a=1f-t0; 
                sr.color=c; 
                yield return null;
            }
            Destroy(t.gameObject);
        }
        
        public void AutoSolve()
        {
            if (IsSolving) return;
            if (!HasBooster(BoosterType.AutoSolve)) return;
            if (!ConsumeBooster(BoosterType.AutoSolve)) return;
            if (IsSolving) return;
            FitAndZoom();
            StartCoroutine(AutoSolveRoutine());
            OnBoosterUse?.Invoke(BoosterType.AutoSolve);
        }

        IEnumerator AutoSolveRoutine()
        {
            IsSolving = true;

            // Lấy tất cả TileView trong board mini
            var tiles = GetComponentsInChildren<TapTap.TileView>(includeInactive:false);

            // Giải hết: không kiểm tra CanRemove, gọi RemoveAnimated()
            foreach (var tv in tiles)
            {
                if (tv && !tv.removed)
                {
                    tv.RemoveAnimated(distance:8f, dur:0.12f);
                    var dotFx = SpawnDotAt(tv.r, tv.c);
                    Vector3 dir = tv.dir switch {
                        Dir.Left  => Vector3.left,
                        Dir.Right => Vector3.right,
                        Dir.Up    => Vector3.up,
                        Dir.Down  => Vector3.down,
                        _ => Vector3.right
                    };
                    dotFx?.Play(dir, distOverride: 0.40f * level.cellSize);
                    remainingTiles--;
                    yield return new WaitForSeconds(autoSolveSpeed);
                }
            }

            // Chờ một nhịp cho animation rớt xong
            yield return new WaitForSeconds(0.3f);

            IsSolving = false;
            // TODO: gọi callback hoàn thành mini-game
            // OnMiniTapComplete?.Invoke(success:true);
            OnAutoSolveComplete();
            Debug.Log("Auto solve complete (mini tap).");
        }

        void OnAutoSolveComplete()
        {
            Debug.Log("Auto solve complete!");
            // TODO: trigger event hoặc load màn kế
            if (remainingTiles <= 0) StartCoroutine(RevealBackgroundCo());
        }
        
        Rect GetBoardWorldRect()
        {
            if (level == null) return new Rect(transform.position, Vector2.zero);
            float w = level.cols * level.cellSize;
            float h = level.rows * level.cellSize;
            var center = (Vector2)transform.position;
            return new Rect(center.x - w*0.5f, center.y - h*0.5f, w, h);
        }
        
        public void UseBombRandom()
        {
            if (!HasBooster(BoosterType.Bomb)) return;
            if (!ConsumeBooster(BoosterType.Bomb)) return;
            var reward = BoosterType.Bomb;
            OnBoosterUse?.Invoke(reward);
            if (TryPickRandomAvailable(out var r, out var c))
                StartCoroutine(BombAt(r, c, radiusCells: 2.5f, ignoreCanRemove:true));
        }

        public void UseHint()
        {
            if (!HasBooster(BoosterType.Hint)) return;
            if (!ConsumeBooster(BoosterType.Hint)) return; 
            var reward = BoosterType.Hint;
            OnBoosterUse?.Invoke(reward);
            var r = 0;
            var c = 0;
            FitAndZoom();
            TryPickRandomSolvable(out r, out c);
            HighlightHintAt(r, c);
        }

        List<DotNode> EnsureFullDotMosaic()
        {
            if (!dotsRoot) {
                var dr = new GameObject("DotsRoot"); dr.transform.SetParent(transform, false);
                dotsRoot = dr.transform;
            }
            dotsRoot.gameObject.SetActive(true);

            // map nhanh để không spawn trùng
            var existing = new Dictionary<(int,int), DotNode>(rows*cols);
            foreach (var sr in dotsRoot.GetComponentsInChildren<SpriteRenderer>(includeInactive:false)) {
                var root = sr.transform.parent != null ? sr.transform.parent : sr.transform;
                // cố gắng parse tên "dot_r_c"
                var name = root.name;
                if (name.StartsWith("dot_")) {
                    var parts = name.Split('_');
                    if (parts.Length >= 3 && int.TryParse(parts[1], out int rr) && int.TryParse(parts[2], out int cc)) {
                        var node = new DotNode {
                            r = rr, c = cc,
                            root = root,
                            visual = sr.transform,
                            sr = sr,
                            baseScale = sr.transform.localScale.x
                        };
                        existing[(rr,cc)] = node;
                    }
                }
            }

            var list = new List<DotNode>(rows*cols);
            for (int r=0;r<rows;r++)
            for (int c=0;c<cols;c++) {
                if (existing.TryGetValue((r,c), out var node)) {
                    // đảm bảo màu đúng (nếu trước đó là dot từ remove/bomb)
                    node.sr.color = SampleColorFromBackground(r,c);
                    if (Mathf.Approximately(node.baseScale, 0f)) {
                        node.baseScale = level.cellSize * dotSize;
                    }
                    list.Add(node);
                    continue;
                }

                // spawn mới (root + child visual)
                var pos = GridToWorld(r,c);
                var root = new GameObject($"dot_{r}_{c}").transform;
                root.SetParent(dotsRoot, false);
                root.position = pos + new Vector3(0,0,0.01f);
                root.localScale = Vector3.one;

                var visualGO = new GameObject("visual");
                visualGO.transform.SetParent(root, false);
                var sr = visualGO.AddComponent<SpriteRenderer>();
                sr.sprite = dotSprite;
                sr.sortingOrder = 10;
                sr.color = SampleColorFromBackground(r,c);

                float childScale = level.cellSize * dotSize;
                visualGO.transform.localScale = Vector3.one * childScale;

                list.Add(new DotNode {
                    r=r, c=c,
                    root=root,
                    visual=visualGO.transform,
                    sr=sr,
                    baseScale=childScale,
                    delay=0f
                });
            }
            return list;
        }

        float ComputeStagger(int r, int c, RevealPattern pattern, Vector2 centerRC, Vector2Int lastRC, float baseStagger)
        {
            switch (pattern)
            {
                case RevealPattern.CenterOut:
                {
                    float dr = r - centerRC.x;
                    float dc = c - centerRC.y;
                    float dist = Mathf.Sqrt(dr*dr + dc*dc);
                    return dist * baseStagger;
                }
                case RevealPattern.RowWave:
                {
                    // theo hàng, mỗi hàng trễ thêm 1 nấc; ziczac theo c cho sinh động
                    float rowDelay = r * baseStagger * 1.5f;
                    float colOffset = (c % 2 == 0 ? 0f : baseStagger*0.5f);
                    return rowDelay + colOffset;
                }
                case RevealPattern.Spiral:
                {
                    // gần tâm hiện trước, cùng với góc
                    float dr = r - centerRC.x;
                    float dc = c - centerRC.y;
                    float dist = Mathf.Sqrt(dr*dr + dc*dc);
                    float ang  = Mathf.Atan2(dr, dc); // dùng r trước c để tạo “xoáy”
                    float angNorm = (ang + Mathf.PI) / (2f * Mathf.PI); // 0..1
                    return dist * baseStagger + angNorm * baseStagger * 2.0f;
                }
                case RevealPattern.Random:
                {
                    return Random.value * baseStagger *  rows * 0.8f;
                }
                case RevealPattern.FromLastTap:
                default:
                {
                    Vector2 src = (lastRC.x >= 0) ? new Vector2(lastRC.x, lastRC.y) : centerRC;
                    float dr = r - src.x;
                    float dc = c - src.y;
                    float dist = Mathf.Sqrt(dr*dr + dc*dc);
                    return dist * baseStagger;
                }
            }
        }
        
        public void InitHP(int? overrideMax = null)
        {
            if (overrideMax.HasValue) maxHP = Mathf.Max(1, overrideMax.Value);
            hp = maxHP;
            OnHPChanged?.Invoke(hp, maxHP);
        }

        public void ReviveHP(int hp = 1)
        {
            this.hp = hp;
            OnHPChanged?.Invoke(hp, maxHP);
        }

// Gọi khi người chơi "tap sai" (sai đáp án, hoặc tap vào tile không gỡ được)
        public void ReportWrongAction(int dmg = 1)
        {
            // Không trừ khi đang "vô hạn máu"
            if (infiniteLivesActive) { return; }

            if (hp <= 0) return;
            hp = Mathf.Max(0, hp - Mathf.Max(1, dmg));
            OnHPChanged?.Invoke(hp, maxHP);
            if (shaker != null) shaker.Shake(0.18f, 0.15f, 35f);
            if (hp == 0)
            {
                // TODO: fail flow / mở popup thua / gợi ý dùng booster
                OnPlayerDead?.Invoke();
                Debug.Log("[HP] Player dead.");
            }
        }
        DemoHintPaymentProvider P => DemoHintPaymentProvider.I;
        public int GetBoosterCount(BoosterType t) {
            var id = TapTap.BoosterIds.Of(t);
            return string.IsNullOrEmpty(id) || P == null ? 0 : P.GetItemCount(id);
        }

        bool HasBooster(BoosterType t, int amount = 1) {
            var id = TapTap.BoosterIds.Of(t);
            return !string.IsNullOrEmpty(id) && P != null && P.HasItem(id, amount);
        }

        bool ConsumeBooster(BoosterType t, int amount = 1) {
            var id = TapTap.BoosterIds.Of(t);
            return !string.IsNullOrEmpty(id) && P != null && P.ConsumeItem(id, amount);
        }

        public void AddBooster(BoosterType t, int amount = 1) {
            var id = TapTap.BoosterIds.Of(t);
            if (!string.IsNullOrEmpty(id) && P != null) P.AddItem(id, amount);
        }
    }
    
    class DotNode {
        public int r, c;
        public Transform root;
        public Transform visual;
        public SpriteRenderer sr;
        public float baseScale; // scale local của visual khi “đứng yên”
        public float delay;
    }
}
