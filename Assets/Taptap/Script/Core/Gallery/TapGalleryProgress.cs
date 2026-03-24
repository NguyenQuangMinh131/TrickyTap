using UnityEngine;

public static class TapGalleryProgress {
    const string PP_PREFIX_DONE = "tap_done_";
    const string PP_PREFIX_SIZE = "tap_size_"; // lưu size label đã gán lần đầu (tuỳ chọn)

    public static bool IsDone(string levelId) => PlayerPrefs.GetInt(PP_PREFIX_DONE + levelId, 0) == 1;
    public static void MarkDone(string levelId){ PlayerPrefs.SetInt(PP_PREFIX_DONE + levelId, 1); PlayerPrefs.Save(); }

    public static string ClassifySize(TapTap.LevelAsset asset){
        // Ưu tiên số lượng tile thực tế nếu bake theo mask; nếu không, dùng rows*cols
        int n = (asset.tiles != null && asset.tiles.Length > 0) ? asset.tiles.Length : asset.rows * asset.cols;
        // Ngưỡng gợi ý — bạn có thể chỉnh
        if (n <=  64) return "XS";
        if (n <= 144) return "S";
        if (n <= 256) return "M";
        if (n <= 400) return "L";
        return "XL";
    }
}