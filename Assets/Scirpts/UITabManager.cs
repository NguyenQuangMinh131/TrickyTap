using UnityEngine;
using UnityEngine.UI;

public class UITabManager : MonoBehaviour
{
    [System.Serializable]
    public class Tab
    {
        public string name;
        public GameObject content; // panel hiển thị
        public Button button;      // nút bấm
    }

    [Header("Tabs")]
    public Tab[] tabs;

    private int currentIndex = -1;

    void Start()
    {
        
        // Gắn sự kiện click cho từng nút
        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i;
            if (tabs[i].button != null)
                tabs[i].button.onClick.AddListener(() => SwitchTo(index));
        }

        // Bắt đầu với tab đầu tiên (hoặc tab bạn muốn)
        if (tabs.Length > 0)
            SwitchTo(0);
    }

    public void SwitchTo(int index)
    {
        if (index == currentIndex) return;

        for (int i = 0; i < tabs.Length; i++)
        {
            bool isActive = (i == index);
            if (tabs[i].content != null)
                tabs[i].content.SetActive(isActive);

            // Nếu bạn muốn đổi màu nút khi chọn
            if (tabs[i].button != null)
            {
                var colors = tabs[i].button.colors;
                colors.normalColor = isActive ? new Color(0.7f, 0.9f, 1f) : Color.white;
                tabs[i].button.colors = colors;
            }
        }

        currentIndex = index;
        Debug.Log($"[UITabManager] Switched to tab: {tabs[index].name}");
    }
}
