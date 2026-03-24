using System;
using System.Collections.Generic;
using UnityEngine;
using SpaceShip.Core; // Giữ lại namespace cũ của bạn nếu cần

public class PlayerData : MonoBehaviour
{
    // --- 1. SINGLETON (Để gọi PlayerData.Instance ở bất cứ đâu) ---
    public static PlayerData Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Giữ object này sống qua các Scene
            Load(); // Tự động tải dữ liệu khi game bật
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // --- 2. DỮ LIỆU CẦN LƯU ---
    public SaveLevelData saveLevelData = new SaveLevelData();
    
    // Giữ lại Inventory cũ của bạn
    public Inventory inventory;
    public Inventory Inventory
    {
        get
        {
            if (inventory == null) inventory = new Inventory();
            return inventory;
        }
    }

    // --- 3. HÀM LƯU & TẢI (QUAN TRỌNG) ---
    private const string SAVE_KEY = "GameSaveData";

    public void Save()
    {
        // Chuyển class SaveLevelData thành chuỗi JSON và lưu lại
        string json = JsonUtility.ToJson(saveLevelData);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
        // Debug.Log("Saved: " + json); // Bật lên nếu muốn test xem lưu gì
    }

    public void Load()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            string json = PlayerPrefs.GetString(SAVE_KEY);
            saveLevelData = JsonUtility.FromJson<SaveLevelData>(json);
        }
        else
        {
            // Nếu chưa chơi bao giờ, tạo mới
            saveLevelData = new SaveLevelData();
        }
    }
}

[Serializable]
public class SaveLevelData
{
    // Level cao nhất đã mở khóa (để hiện ở menu chọn bài)
    public int unlockedLevel = 1;

    // --- CÁI MỚI: LƯU TIẾN TRÌNH ĐANG CHƠI DỞ ---
    
    // Đang chơi dở level nào? (-1 là không có)
    public int playingLevelIndex = -1; 
    
    // Danh sách các bước (stepIndex) đã làm xong trong level đó
    public List<int> doneSteps = new List<int>(); 
}