using UnityEngine;

[CreateAssetMenu(menuName="TapOnly/LevelDef")]
public class TapOnlyLevelDef : ScriptableObject {
    [Header("Identity")]
    public string levelId;                 // duy nhất (vd: "tap_001")
    public string displayName;
    public Sprite thumbnail;               // ảnh đại diện trong gallery

    [Header("Content")]
    public TapTap.LevelAsset levelAsset;   // LevelAsset đã bake (TapTap namespace từ bộ của bạn)
    public string addressKey;  
    

    [Header("Meta")]
    public string themeTag;                // "Halloween", "Christmas", ...
    public int order;                      // để sort
}