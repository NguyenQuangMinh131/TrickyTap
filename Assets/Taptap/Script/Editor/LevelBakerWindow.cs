#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace TapTap.Editor {
    public class LevelBakerWindow : EditorWindow {
        // ===== Inputs =====
        Sprite background;
        Sprite tileSprite;
        Sprite arrowSprite;
        int rows = 10, cols = 10;
        float cell = 1f;
        string saveFolder = "Assets/_TapTap/Scriptables/Levels";
        string assetName  = "Level_001";

        // ===== Mask options =====
        bool useAlphaMask = true;
        float alphaThreshold = 0.15f;
        enum SampleMode { Center, Supersample3x3 }
        SampleMode sampleMode = SampleMode.Center;

        // ===== Solver options (Pattern mode) =====
        bool ensureSolvable = true;
        enum SolveStrategy { GreedyRepair, GreedyRepair_ThenBacktrack }
        SolveStrategy strategy = SolveStrategy.GreedyRepair;
        int repairIters = 800; // safety cap
        int backtrackCap = 2000; // states
        bool softRepair = true;

        // ===== Pattern settings =====
        enum PatternStyle { NearestBorder, SpiralIn, SpiralOut, Checker, Radial, FlowField }
        PatternStyle pattern = PatternStyle.SpiralIn;
        float innerComplexity = 0.6f;
        float ringThickness   = 0.25f;
        float noiseProb       = 0.08f;
        int   seed            = 12345;
        System.Random rng;

        // ===== Guarantee mode =====
        enum BakeMode { PatternThenRepair, OrderFirstGuaranteed }
        BakeMode bakeMode = BakeMode.OrderFirstGuaranteed;

        // Tham số thẩm mỹ/độ phức tạp dùng cho cả hai mode
        int   orderStrands = 3;           // xen kẽ cụm
        float orderSwirl   = 0.45f;       // xoắn
        float orderNoise   = 0.25f;       // nhiễu
        [MenuItem("Tools/TapTap/Level Baker")] 
        public static void Open() => GetWindow<LevelBakerWindow>("Level Baker");

        void OnGUI() {
            GUILayout.Label("Level Baker", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            background = (Sprite)EditorGUILayout.ObjectField("Background", background, typeof(Sprite), false);
            tileSprite = (Sprite)EditorGUILayout.ObjectField("Tile Sprite", tileSprite, typeof(Sprite), false);
            arrowSprite= (Sprite)EditorGUILayout.ObjectField("Arrow Sprite", arrowSprite, typeof(Sprite), false);

            rows = EditorGUILayout.IntSlider("Rows", rows, 2, 60);
            cols = EditorGUILayout.IntSlider("Cols", cols, 2, 60);
            cell = EditorGUILayout.Slider("Cell Size", cell, 0.5f, 2.5f);

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Mask (PNG Alpha)", EditorStyles.boldLabel);
            useAlphaMask = EditorGUILayout.Toggle("Use PNG Alpha Mask", useAlphaMask);
            using (new EditorGUI.DisabledScope(!useAlphaMask)) {
                alphaThreshold = EditorGUILayout.Slider("Alpha Threshold", alphaThreshold, 0.0f, 1.0f);
                sampleMode = (SampleMode)EditorGUILayout.EnumPopup("Sampling", sampleMode);
                if (background != null && GUILayout.Button("Ensure Read/Write Enabled for Background")) {
                    EnsureReadable(background);
                }
            }

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Bake Mode", EditorStyles.boldLabel);
            bakeMode = (BakeMode)EditorGUILayout.EnumPopup("Mode", bakeMode);

            if (bakeMode == BakeMode.PatternThenRepair) {
                EditorGUILayout.LabelField("Pattern", EditorStyles.boldLabel);
                pattern = (PatternStyle)EditorGUILayout.EnumPopup("Pattern Style", pattern);
                innerComplexity = EditorGUILayout.Slider("Inner Complexity", innerComplexity, 0f, 1f);
                ringThickness   = EditorGUILayout.Slider("Ring Thickness",   ringThickness,   0f, 0.5f);
                noiseProb       = EditorGUILayout.Slider("Noise Probability", noiseProb, 0f, 0.3f);
                seed            = EditorGUILayout.IntField("Seed", seed);
                softRepair      = EditorGUILayout.Toggle("Soft Repair (keep prefs)", softRepair);

                EditorGUILayout.LabelField("Solver", EditorStyles.boldLabel);
                ensureSolvable = EditorGUILayout.Toggle("Ensure 100% Solvable", ensureSolvable);
                using (new EditorGUI.DisabledScope(!ensureSolvable)) {
                    strategy = (SolveStrategy)EditorGUILayout.EnumPopup("Strategy", strategy);
                    repairIters = EditorGUILayout.IntField("Repair Iterations", repairIters);
                    if (strategy == SolveStrategy.GreedyRepair_ThenBacktrack) {
                        backtrackCap = EditorGUILayout.IntField("Backtrack Cap", backtrackCap);
                    }
                }
            } else {
                EditorGUILayout.LabelField("Order-First Guaranteed (Peeling)", EditorStyles.boldLabel);
                orderStrands = EditorGUILayout.IntSlider("Order Strands", orderStrands, 1, 8);
                orderSwirl   = EditorGUILayout.Slider("Order Swirl", orderSwirl, 0f, 1f);
                orderNoise   = EditorGUILayout.Slider("Order Noise", orderNoise, 0f, 1f);
                seed         = EditorGUILayout.IntField("Seed", seed);
                EditorGUILayout.HelpBox(
                    "Mô phỏng gỡ theo luật thật trong lúc bake. Mỗi bước chỉ gỡ ô đang clear ray tới mép, đồng thời gán hướng đúng. ⇒ Bảo chứng 100% solvable.",
                    MessageType.Info);
            }

            EditorGUILayout.Space(8);
            assetName = EditorGUILayout.TextField("Asset Name", assetName);
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PrefixLabel("Save Folder");
            if (GUILayout.Button(saveFolder, EditorStyles.objectField)) {
                var folder = EditorUtility.OpenFolderPanel("Pick folder inside Assets/", Application.dataPath, "");
                if (!string.IsNullOrEmpty(folder)) {
                    if (folder.StartsWith(Application.dataPath)) {
                        saveFolder = "Assets" + folder.Substring(Application.dataPath.Length);
                    } else {
                        EditorUtility.DisplayDialog("Invalid Folder","Please choose a folder under Assets/","OK");
                    }
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(8);
            using (new EditorGUI.DisabledScope(background == null || tileSprite == null || arrowSprite == null)) {
                if (GUILayout.Button("Bake LevelAsset")) {
                    Bake();
                }
            }
        }

        void Bake() {
            if (!AssetDatabase.IsValidFolder(saveFolder)) {
                Directory.CreateDirectory(saveFolder);
                AssetDatabase.Refresh();
            }

            var asset = ScriptableObject.CreateInstance<TapTap.LevelAsset>();
            asset.rows = rows; asset.cols = cols; asset.cellSize = cell;
            asset.background = background;
            asset.tileSprite = tileSprite;
            asset.arrowSprite = arrowSprite;

            // Build occupancy
            bool[,] occ;
            if (useAlphaMask) {
                if (!EnsureReadable(background)) {
                    EditorUtility.DisplayDialog("Texture not readable", "Enable Read/Write on the Sprite's Texture import settings.", "OK");
                    return;
                }
                occ = BuildMask(background, rows, cols, alphaThreshold, sampleMode);
            } else {
                occ = new bool[rows, cols];
                for (int r=0;r<rows;r++) for (int c=0;c<cols;c++) occ[r,c]=true;
            }

            TapTap.TileDef[] tiles;

            if (bakeMode == BakeMode.OrderFirstGuaranteed) {
                // BẢO CHỨNG: mô phỏng gỡ + gán hướng ngay lúc gỡ
                var dirs = BuildGuaranteedByPeeling(occ, orderStrands, orderSwirl, orderNoise, seed);
                tiles = BuildTiles(occ, dirs);
                Debug.Log($"[Guaranteed] Tiles={tiles.Length}.");
            } else {
                // Pattern → (optional) solver
                var dirs = new TapTap.Dir[rows, cols];
                rng = new System.Random(seed);
                for (int r=0;r<rows;r++) for (int c=0;c<cols;c++) if (occ[r,c]) {
                    var d0 = ChooseDirNearestBorder(r,c,rows,cols);
                    var dp = ChooseDirPattern(r,c,rows,cols, pattern);
                    float inside = InsideFactor(r,c,rows,cols, ringThickness); // 0..1
                    float w = innerComplexity * inside;
                    var blended = Blend(d0, dp, w);
                    if (rng.NextDouble() < noiseProb) blended = RandomDir(blended);
                    dirs[r,c] = blended;
                }
                tiles = ensureSolvable ? SolveAndBuild(occ, dirs, strategy, repairIters, backtrackCap)
                                       : BuildTiles(occ, dirs);
            }

            asset.tiles = tiles;

            var path = Path.Combine(saveFolder, assetName + ".asset");
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
            Debug.Log($"Level baked: {path} (tiles: {tiles.Length})");
        }

        // ======================= Guaranteed peeling =======================
        TapTap.Dir[,] BuildGuaranteedByPeeling(bool[,] occ, int strands, float swirl, float noise, int seed) {
            int R = occ.GetLength(0), C = occ.GetLength(1);
            var alive = (bool[,])occ.Clone();
            var dirs  = new TapTap.Dir[R,C];
            var rnd   = new System.Random(seed);

            // precompute layer & angle for weighting
            int[,] layer = new int[R,C];
            float cx = (C-1)*0.5f, cy = (R-1)*0.5f;
            for (int r=0;r<R;r++) for (int c=0;c<C;c++) if (occ[r,c]) {
                int dr = Mathf.Min(r, R-1-r);
                int dc = Mathf.Min(c, C-1-c);
                layer[r,c] = Mathf.Min(dr, dc);
            }

            // helper: score cho candidate để tạo “hoa văn”
            float Score(int r, int c) {
                // gốc: L nhỏ (viền) trước, nhưng thêm xoắn & strands để phức tạp
                float x = c - cx, y = cy - r;
                float ang = Mathf.Atan2(y, x);
                float rad = Mathf.Sqrt(x*x + y*y);
                float swirlTerm  = ang + swirl * rad * 0.05f;
                // strands: lượng hoá strand index theo góc
                int sIdx = ((int)Mathf.Floor(((swirlTerm + Mathf.PI) / (2*Mathf.PI)) * Mathf.Max(1, strands))) % Mathf.Max(1, strands);
                float strandBias = (float)sIdx / Mathf.Max(1, strands-1 + 1e-5f); // 0..1
                // noise
                float n = (float)rnd.NextDouble() * noise;
                // tổng hợp: ưu tiên layer nhỏ, rồi theo xoắn/strand
                return layer[r,c] + 0.15f * swirlTerm + 0.5f * strandBias + 0.05f * n;
            }

            int total = 0; for (int r=0;r<R;r++) for (int c=0;c<C;c++) if (occ[r,c]) total++;
            int removed = 0;
            int guard = R*C*4;

            while (removed < total && guard-- > 0) {
                // 1) tìm các ô “free” hiện tại và hướng free tương ứng
                var candidates = new List<(int r,int c, TapTap.Dir d, float score)>(128);
                for (int r=0;r<R;r++) for (int c=0;c<C;c++) if (alive[r,c]) {
                    // kiểm 4 hướng, chỉ nhận hướng mà tia tới mép không có alive
                    if (RayClearAlive(alive, r, c, TapTap.Dir.Left))  candidates.Add((r,c, TapTap.Dir.Left,  Score(r,c)));
                    if (RayClearAlive(alive, r, c, TapTap.Dir.Right)) candidates.Add((r,c, TapTap.Dir.Right, Score(r,c)));
                    if (RayClearAlive(alive, r, c, TapTap.Dir.Up))    candidates.Add((r,c, TapTap.Dir.Up,    Score(r,c)));
                    if (RayClearAlive(alive, r, c, TapTap.Dir.Down))  candidates.Add((r,c, TapTap.Dir.Down,  Score(r,c)));
                }

                if (candidates.Count == 0) {
                    // Không còn ô nào clear ra mép -> mask có “đảo kín” (enclave) không thông mép
                    throw new Exception("[LevelBaker] Mask không thể gỡ theo luật (tồn tại vùng kín không thấy mép). Hãy chỉnh PNG hoặc nới alphaThreshold.");
                }

                // 2) sắp xếp để lấy “đường nét” đẹp
                candidates.Sort((a,b) => a.score.CompareTo(b.score));

                // 3) gỡ 1 “wave” nhỏ (cỡ vài ô) để giữ pattern mượt
                int waveCount = Mathf.Clamp(Mathf.CeilToInt(candidates.Count * 0.06f), 1, 12);
                for (int i=0;i<waveCount && removed < total; i++) {
                    var pick = candidates[i];
                    if (!alive[pick.r, pick.c]) continue; // có thể đã bị gỡ bởi lượt trước trong cùng vòng
                    dirs[pick.r, pick.c]   = pick.d;      // gán hướng đúng lúc gỡ
                    alive[pick.r, pick.c]  = false;       // loại khỏi board
                    removed++;
                }
            }

            if (removed != total) {
                throw new Exception($"[LevelBaker] Peeling guard hit ({removed}/{total}). Kiểm tra mask.");
            }
            return dirs;
        }

        bool RayClearAlive(bool[,] alive, int r, int c, TapTap.Dir d) {
            int R = alive.GetLength(0), C = alive.GetLength(1);
            switch (d) {
                case TapTap.Dir.Left:  for (int cc=c-1; cc>=0; cc--) if (alive[r,cc]) return false; return true;
                case TapTap.Dir.Right: for (int cc=c+1; cc<C;  cc++) if (alive[r,cc]) return false; return true;
                case TapTap.Dir.Up:    for (int rr=r-1; rr>=0; rr--) if (alive[rr,c]) return false; return true;
                case TapTap.Dir.Down:  for (int rr=r+1; rr<R;  rr++) if (alive[rr,c]) return false; return true;
            }
            return false;
        }

        // ======================= Solver (Pattern mode) =======================
        TapTap.TileDef[] SolveAndBuild(bool[,] occ, TapTap.Dir[,] dirs, SolveStrategy strat, int maxRepair, int backCap) {
            int R = occ.GetLength(0), C = occ.GetLength(1);
            var alive = new bool[R,C];
            for (int r=0;r<R;r++) for (int c=0;c<C;c++) alive[r,c] = occ[r,c];

            var order = new List<(int r,int c)>();
            int total = CountTrue(occ);
            int iter = 0;

            while (order.Count < total && iter++ < maxRepair) {
                bool anyRemoved = false;
                for (int r=0;r<R;r++) for (int c=0;c<C;c++) if (alive[r,c]) {
                    if (IsRayClear(alive, r, c, dirs[r,c])) {
                        alive[r,c] = false; order.Add((r,c)); anyRemoved = true;
                    }
                }
                if (order.Count == total) break;
                if (anyRemoved) continue;

                var stuckList = CollectStuck(alive, dirs);
                if (stuckList.Count == 0) break;

                (int rr,int cc, TapTap.Dir bestDir, float score) best = (-1,-1, TapTap.Dir.Right, float.MaxValue);
                foreach (var (rr,cc) in stuckList) {
                    foreach (var d in FourDirs()) {
                        if (d == dirs[rr,cc]) continue;
                        int blockers = RayBlockers(alive, rr, cc, d);
                        float inside = InsideFactor(rr,cc, R,C, ringThickness);
                        float axisPenalty = SameAxis(d, dirs[rr,cc]) ? 0.1f : 0.6f;
                        float prefPenalty = (softRepair ? inside : 0f);
                        float s = blockers + axisPenalty + prefPenalty;
                        if (s < best.score) best = (rr,cc,d,s);
                    }
                }
                if (best.rr>=0) dirs[best.rr, best.cc] = best.bestDir;
            }

            if (order.Count < total && strat == SolveStrategy.GreedyRepair_ThenBacktrack) {
                BacktrackSolve(alive, dirs, order, backtrackCap);
            }

            if (order.Count < total) {
                Debug.LogWarning($"Solver stopped early: {order.Count}/{total}. Result may still be solvable at runtime but expected 100%.");
            } else {
                Debug.Log($"Solved removal order length = {order.Count}");
            }
            return BuildTiles(occ, dirs);
        }

        int CountTrue(bool[,] a){ int n=0; for(int r=0;r<a.GetLength(0);r++) for(int c=0;c<a.GetLength(1);c++) if(a[r,c]) n++; return n; }

        List<(int r,int c)> CollectStuck(bool[,] alive, TapTap.Dir[,] dirs) {
            var list = new List<(int,int)>();
            int R = alive.GetLength(0), C = alive.GetLength(1);
            for (int r=0;r<R;r++) for (int c=0;c<C;c++) if (alive[r,c]) if (!IsRayClear(alive, r, c, dirs[r,c])) list.Add((r,c));
            return list;
        }

        bool BacktrackSolve(bool[,] aliveStart, TapTap.Dir[,] dirs, List<(int r,int c)> order, int cap) {
            int R = aliveStart.GetLength(0), C = aliveStart.GetLength(1);
            var stack = new Stack<(bool[,] alive, TapTap.Dir[,] dirs, List<(int,int)> order)>();
            stack.Push(((bool[,])aliveStart.Clone(), (TapTap.Dir[,])dirs.Clone(), new List<(int,int)>(order)));
            int visited = 0;

            while (stack.Count>0 && visited++<cap) {
                var (a, d, o) = stack.Pop();
                bool progressed = true;
                while (progressed) {
                    progressed = false;
                    for (int r=0;r<R;r++) for (int c=0;c<C;c++) if (a[r,c]) {
                        if (IsRayClear(a,r,c,d[r,c])) { a[r,c]=false; o.Add((r,c)); progressed=true; }
                    }
                }
                if (AllFalse(a)) {
                    order.Clear(); order.AddRange(o);
                    for (int r=0;r<R;r++) for (int c=0;c<C;c++) dirs[r,c]=d[r,c];
                    return true;
                }
                int sr=-1, sc=-1; FindFirstStuck(a,d,ref sr,ref sc);
                if (sr<0) continue;
                foreach (var nd in FourDirs()) if (nd != d[sr,sc]) {
                    var a2 = (bool[,])a.Clone();
                    var d2 = (TapTap.Dir[,])d.Clone();
                    d2[sr,sc] = nd;
                    stack.Push((a2,d2,new List<(int,int)>(o)));
                }
            }
            return false;
        }

        bool AllFalse(bool[,] a){ for(int r=0;r<a.GetLength(0);r++) for(int c=0;c<a.GetLength(1);c++) if(a[r,c]) return false; return true; }
        void FindFirstStuck(bool[,] a, TapTap.Dir[,] d, ref int sr, ref int sc){ int R=a.GetLength(0),C=a.GetLength(1); for(int r=0;r<R;r++) for(int c=0;c<C;c++) if(a[r,c] && !IsRayClear(a,r,c,d[r,c])) { sr=r; sc=c; return; } }

        TapTap.TileDef[] BuildTiles(bool[,] occ, TapTap.Dir[,] dirs) {
            int R=occ.GetLength(0), C=occ.GetLength(1);
            var list = new List<TapTap.TileDef>();
            for (int r=0;r<R;r++) for (int c=0;c<C;c++) if (occ[r,c]) list.Add(new TapTap.TileDef{ r=r, c=c, dir=dirs[r,c] });
            return list.ToArray();
        }

        bool IsRayClear(bool[,] alive, int r, int c, TapTap.Dir dir) {
            int R = alive.GetLength(0), C = alive.GetLength(1);
            switch (dir) {
                case TapTap.Dir.Left:  for (int cc=c-1; cc>=0; cc--) if (alive[r,cc]) return false; return true;
                case TapTap.Dir.Right: for (int cc=c+1; cc<C;  cc++) if (alive[r,cc]) return false; return true;
                case TapTap.Dir.Up:    for (int rr=r-1; rr>=0; rr--) if (alive[rr,c]) return false; return true;
                case TapTap.Dir.Down:  for (int rr=r+1; rr<R;  rr++) if (alive[rr,c]) return false; return true;
            }
            return false;
        }

        int RayBlockers(bool[,] alive, int r, int c, TapTap.Dir dir) {
            int R=alive.GetLength(0), C=alive.GetLength(1), cnt=0;
            switch (dir) {
                case TapTap.Dir.Left:  for (int cc=c-1; cc>=0; cc--) { if (alive[r,cc]) cnt++; else break; } break;
                case TapTap.Dir.Right: for (int cc=c+1; cc<C;  cc++) { if (alive[r,cc]) cnt++; else break; } break;
                case TapTap.Dir.Up:    for (int rr=r-1; rr>=0; rr--) { if (alive[rr,c]) cnt++; else break; } break;
                case TapTap.Dir.Down:  for (int rr=r+1; rr<R;  rr++) { if (alive[rr,c]) cnt++; else break; } break;
            }
            return cnt;
        }

        // ======================= Mask =======================
        bool[,] BuildMask(Sprite sprite, int R, int C, float aThresh, SampleMode mode) {
            var tex = sprite.texture; var rect = sprite.textureRect;
            var occ = new bool[R, C];
            for (int r=0;r<R;r++) for (int c=0;c<C;c++) {
                float u=(c+0.5f)/C, v=(r+0.5f)/R;
                float px = rect.x + u*rect.width;
                float py = rect.y + (1f - v)*rect.height;
                occ[r,c] = SampleAlpha(tex, px, py, aThresh, mode);
            }
            return occ;
        }

        bool SampleAlpha(Texture2D tex, float px, float py, float aThresh, SampleMode mode) {
            if (mode == SampleMode.Center) {
                var col = tex.GetPixel((int)px, (int)py); return col.a >= aThresh;
            } else {
                int ix=Mathf.RoundToInt(px), iy=Mathf.RoundToInt(py); int hits=0;
                for(int dy=-1; dy<=1; dy++) for(int dx=-1; dx<=1; dx++) {
                    var c = tex.GetPixel(Mathf.Clamp(ix+dx,0,tex.width-1), Mathf.Clamp(iy+dy,0,tex.height-1));
                    if (c.a >= aThresh) hits++;
                }
                return hits>=5;
            }
        }

        // ======================= Direction helpers =======================
        TapTap.Dir ChooseDirNearestBorder(int r, int c, int R, int C) {
            int top=r, bottom=(R-1)-r, left=c, right=(C-1)-c;
            int vMin = Mathf.Min(top, bottom);
            int hMin = Mathf.Min(left, right);
            if (vMin <= hMin) return (top < bottom) ? TapTap.Dir.Up : TapTap.Dir.Down;
            else              return (left < right) ? TapTap.Dir.Left : TapTap.Dir.Right;
        }
        System.Collections.Generic.IEnumerable<TapTap.Dir> FourDirs(){ yield return TapTap.Dir.Up; yield return TapTap.Dir.Down; yield return TapTap.Dir.Left; yield return TapTap.Dir.Right; }

        float InsideFactor(int r, int c, int R, int C, float ring) {
            float dr = Mathf.Min(r, R-1-r);
            float dc = Mathf.Min(c, C-1-c);
            float d  = Mathf.Min(dr/(R*0.5f), dc/(C*0.5f));
            return Mathf.Clamp01((d - (1f - ring)) / ring);
        }

        TapTap.Dir ChooseDirPattern(int r, int c, int R, int C, PatternStyle style) {
            switch (style) {
                case PatternStyle.SpiralIn:
                case PatternStyle.SpiralOut: {
                    float cx = (C-1)*0.5f, cy = (R-1)*0.5f;
                    float x = c - cx, y = cy - r;
                    var radial = new Vector2(x, y).normalized;
                    var tangential = new Vector2(-radial.y, radial.x);
                    float k = (style==PatternStyle.SpiralIn)? -1f : +1f;
                    var v = (radial * 0.4f + tangential * 0.6f * k).normalized;
                    return VecToDir(v);
                }
                case PatternStyle.Checker:
                    return ((r + c) % 2 == 0) ? TapTap.Dir.Left : TapTap.Dir.Up;
                case PatternStyle.Radial: {
                    float cx = (C-1)*0.5f, cy = (R-1)*0.5f;
                    var v = new Vector2(c - cx, cy - r).normalized;
                    return VecToDir(v);
                }
                case PatternStyle.FlowField: {
                    float u = (float)c/(C-1+1e-5f), v = (float)r/(R-1+1e-5f);
                    var vec = new Vector2(Mathf.Sin(u*6.28f), Mathf.Cos(v*6.28f)).normalized;
                    return VecToDir(vec);
                }
                default:
                    return ChooseDirNearestBorder(r,c,R,C);
            }
        }

        TapTap.Dir Blend(TapTap.Dir a, TapTap.Dir b, float w01) {
            return (UnityEngine.Random.value < w01) ? b : a;
        }

        TapTap.Dir RandomDir(TapTap.Dir keep) {
            var sameAxis = (keep==TapTap.Dir.Left||keep==TapTap.Dir.Right);
            if (UnityEngine.Random.value < 0.8f)
                return sameAxis ? ((UnityEngine.Random.value<0.5f)?TapTap.Dir.Left:TapTap.Dir.Right)
                                : ((UnityEngine.Random.value<0.5f)?TapTap.Dir.Up:TapTap.Dir.Down);
            else
                return sameAxis ? ((UnityEngine.Random.value<0.5f)?TapTap.Dir.Up:TapTap.Dir.Down)
                                : ((UnityEngine.Random.value<0.5f)?TapTap.Dir.Left:TapTap.Dir.Right);
        }

        TapTap.Dir VecToDir(Vector2 v) {
            if (Mathf.Abs(v.x) > Mathf.Abs(v.y))
                return (v.x >= 0) ? TapTap.Dir.Right : TapTap.Dir.Left;
            else
                return (v.y >= 0) ? TapTap.Dir.Up : TapTap.Dir.Down;
        }
        
        bool SameAxis(TapTap.Dir a, TapTap.Dir b) {
            bool axA = (a==TapTap.Dir.Left || a==TapTap.Dir.Right);
            bool axB = (b==TapTap.Dir.Left || b==TapTap.Dir.Right);
            return axA==axB;
        }

        // ======================= Ensure Readable =======================
        bool EnsureReadable(Sprite s) {
            var path = AssetDatabase.GetAssetPath(s);
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            if (ti == null) return false;
            bool changed = false;
            if (!ti.isReadable) { ti.isReadable = true; changed = true; }
            if (changed) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            return ((Texture2D)s.texture).isReadable;
        }
    }
}
#endif
