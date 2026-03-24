using UnityEngine;
using Firebase;
using Firebase.Extensions;

public class FirebaseInit : MonoBehaviour
{
    void Start()
    {
        // Kiểm tra xem máy điện thoại có đủ điều kiện chạy Google Play Services không
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
            var dependencyStatus = task.Result;

            if (dependencyStatus == DependencyStatus.Available) {
                // Thành công! Firebase đã sẵn sàng
                FirebaseApp app = FirebaseApp.DefaultInstance;
                Debug.Log("Kết nối Firebase thành công!");
                
                // Bật thống kê Analytics
                Firebase.Analytics.FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
            } else {
                // Lỗi
                Debug.LogError("Lỗi kết nối Firebase: " + dependencyStatus);
            }
        });
    }
}