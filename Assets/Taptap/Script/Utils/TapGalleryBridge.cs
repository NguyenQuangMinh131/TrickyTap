using System;

public static class TapGalleryBridge
{
    // dữ liệu yêu cầu
    public static string RequestKey { get; private set; }

    // callback trả kết quả cho loader
    private static Action<bool> _onComplete;

    public static bool HasPending => _onComplete != null;

    // Gọi từ loader (Level scene)
    public static void Setup(string key, Action<bool> onComplete)
    {
        RequestKey  = key;
        _onComplete = onComplete;
    }

    // Gọi từ Tap Gallery scene khi xong
    public static void Resolve(bool success)
    {
        try { _onComplete?.Invoke(success); }
        finally
        {
            RequestKey  = null;
            _onComplete = null;
        }
        TapTarget.GlobalBlocked = false;
    }

    // Gọi khi cancel/thoát giữa chừng
    public static void Cancel()
    {
        Resolve(false);
    }
}