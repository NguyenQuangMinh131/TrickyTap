using UnityEngine;

namespace TapTap {
    [CreateAssetMenu(menuName = "TapGallery/Registry", fileName = "TapGalleryRegistry")]
    public class TapGalleryRegistry : ScriptableObject {
        [System.Serializable]
        public struct Entry {
            public string key;          // vd: "unlock_blanket_shape"
            public LevelAsset level;    // LevelAsset tương ứng
        }

        public Entry[] entries;

        public LevelAsset Get(string k) {
            if (entries == null) return null;
            for (int i = 0; i < entries.Length; i++) {
                if (entries[i].key == k) return entries[i].level;
            }
            return null;
        }
    }
}