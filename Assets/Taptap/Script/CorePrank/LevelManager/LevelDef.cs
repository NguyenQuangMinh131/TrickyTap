// Assets/_Levels/Runtime/LevelDef.cs
using UnityEngine;

[CreateAssetMenu(menuName="Levels/LevelDef")]
public class LevelDef : ScriptableObject {
    [Header("ID & Addressables")]
    public string levelId;           // duy nhất, vd: "L001"
    public string addressKey;        // key Addressables của Scene (vd: "scn_Level_001")

    [Header("UI")]
    public string displayName;       // tên hiển thị
    public Sprite thumbnail;         // ảnh đại diện

    [Header("Meta")]
    public int order;                // thứ tự trong danh mục
    public string difficulty;        // optional: Easy/Normal/Hard
    public float estMinutes = 2;     // ước lượng thời gian chơi
}