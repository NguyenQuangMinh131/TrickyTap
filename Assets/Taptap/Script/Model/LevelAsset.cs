using UnityEngine;


namespace TapTap {
    [CreateAssetMenu(menuName= "TapGallery/LevelAsset", fileName= "LevelAsset")]
    public class LevelAsset : ScriptableObject {
        [Header("Board")]
        public int rows = 10;
        public int cols = 10;
        public float cellSize = 1f;


        [Header("Art")]
        public Sprite background; // the photo revealed
        public Sprite tileSprite; // block sprite
        public Sprite arrowSprite; // arrow sprite (same for all)


        [Header("Tiles")]
        public TileDef[] tiles; // length == rows*cols by default
    }
}