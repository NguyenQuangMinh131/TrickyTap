using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class TapOnlyItemView : MonoBehaviour {
    [Header("Main")]
    public Image imgThumb;
    public Text  txtName;

    [Header("Badges")]
    public GameObject ribbonNew;        // góc trái: "New"
    public GameObject badgeSizeRoot;    // góc phải tròn
    public TMP_Text      badgeSizeText;

    [Header("Lock / Download")]
    public GameObject dimOverlay;       // làm mờ nền (optional)
    public GameObject cloudIcon;        // icon "needs download" (optional)
    public TMP_Text      cloudSizeText;

    [Header("Materials")]
    public Material silhouetteMat;      // gán mat_ui_silhouette.mat

    [Header("Colors")]
    public Color unlockedThumbTint = Color.white;
    public Color lockedSilhouetteColor = new Color(0.55f,0.55f,0.55f,1);

    public Button btn;

    TapOnlyLevelDef _def;

    public void Bind(TapOnlyLevelDef def, UnityAction onClick){
        _def = def;

        if (imgThumb)
        {
            imgThumb.sprite = def.thumbnail;
            imgThumb.SetSpriteFitSize(def.thumbnail, 200, 200);
        }
        if (txtName)  txtName.text    = def.displayName;

        // Badge size: nếu có LevelAsset local, phân loại luôn; còn dùng Addressables sẽ cập nhật sau
        if (badgeSizeRoot && badgeSizeText){
            string size = (def.levelAsset != null) ? TapGalleryProgress.ClassifySize(def.levelAsset) : "";
            badgeSizeRoot.SetActive(!string.IsNullOrEmpty(size));
            badgeSizeText.text = size;
        }

        // "New" ribbon: tuỳ logic của bạn (vd: lần đầu xuất hiện hoặc trong 7 ngày)
        bool isNew = IsNew(def);
        if (ribbonNew) ribbonNew.SetActive(isNew);

        // Trạng thái Locked vs Unlocked theo tiến độ
        bool done = TapGalleryProgress.IsDone(def.levelId);
        ApplyLockedVisual(!done);

        // Cloud info reset
        if (cloudIcon) cloudIcon.SetActive(false);
        if (cloudSizeText) cloudSizeText.text = "";

        if (btn){
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(onClick);
        }
    }

    public void SetRemoteSize(long bytes){
        if (!cloudIcon && !cloudSizeText) return;
        bool show = bytes > 0;
        if (cloudIcon) cloudIcon.SetActive(show);
        if (cloudSizeText) cloudSizeText.text = show ? DownloadEstimator.HumanSize(bytes) : "";
    }

    public void SetBadgeSize(string label){
        if (badgeSizeRoot && badgeSizeText){
            badgeSizeRoot.SetActive(!string.IsNullOrEmpty(label));
            badgeSizeText.text = label;
        }
    }

    public void ApplyLockedVisual(bool locked){
        if (!imgThumb) return;

        if (locked){
            if (silhouetteMat){
                // set màu silhouette qua material (property _Color)
                var mat = Instantiate(silhouetteMat);
                mat.SetColor("_Color", lockedSilhouetteColor);
                imgThumb.material = mat;
            }
            imgThumb.color = Color.white;                 // để alpha từ sprite giữ nguyên
            if (dimOverlay) dimOverlay.SetActive(true);
        } else {
            imgThumb.material = null;                     // back to default UI material
            imgThumb.color = unlockedThumbTint;
            if (dimOverlay) dimOverlay.SetActive(false);
        }
    }

    bool IsNew(TapOnlyLevelDef def){
        // Ví dụ: đánh "New" cho 7 ngày đầu kể từ khi lần đầu thấy item
        string key = "tap_seen_" + def.levelId;
        if (!PlayerPrefs.HasKey(key)){
            PlayerPrefs.SetInt(key, 1); PlayerPrefs.Save();
            return true; // lần đầu hiển thị
        }
        return false;
    }
    
    
}
