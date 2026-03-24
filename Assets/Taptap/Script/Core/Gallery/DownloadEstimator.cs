// Assets/_Levels/Runtime/DownloadEstimator.cs
using UnityEngine;

public static class DownloadEstimator
{
    const string PP_AVG_BPS = "DL_AVG_BPS";
    const float  DEFAULT_MBPS = 5f; // mặc định nếu chưa có dữ liệu (5 Mbps)

    // Trả về bps trung bình đã lưu (hoặc mặc định)
    public static double GetAvgBps() {
        double bps = System.Convert.ToDouble(PlayerPrefs.GetString(PP_AVG_BPS, "0"));
        if (bps <= 0) bps = DEFAULT_MBPS * 1024d * 1024d / 8d; // Mbps -> bytes/s
        return bps;
    }

    // seconds = bytes / bps
    public static double EstimateSeconds(long bytes) {
        var bps = GetAvgBps();
        return (bytes <= 0 || bps <= 0) ? 0 : bytes / bps;
    }

    // Cập nhật trung bình động (EMA) sau mỗi lần tải xong
    public static void UpdateAvgBps(double measuredBps, double alpha = 0.25) {
        if (measuredBps <= 1) return;
        var old = GetAvgBps();
        var ema = alpha * measuredBps + (1 - alpha) * old;
        PlayerPrefs.SetString(PP_AVG_BPS, ema.ToString("R"));
        PlayerPrefs.Save();
    }

    public static string HumanSize(long bytes) {
        double b = bytes;
        if (b < 1024) return $"{b:0} B";
        b/=1024; if (b<1024) return $"{b:0.0} KB";
        b/=1024; if (b<1024) return $"{b:0.0} MB";
        b/=1024; return $"{b:0.0} GB";
    }

    public static string HumanTime(double sec) {
        if (sec <= 0.5) return "<1s";
        if (sec < 90)   return $"{sec:0}s";
        var m = System.Math.Floor(sec/60.0);
        var s = System.Math.Floor(sec%60.0);
        return $"{m:0}m {s:00}s";
    }
}