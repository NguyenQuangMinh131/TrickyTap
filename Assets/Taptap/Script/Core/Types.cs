using UnityEngine;


namespace TapTap {
    public enum Dir { Left, Right, Up, Down }


    [System.Serializable]
    public struct TileDef {
        public int r, c; // grid row/col
        public Dir dir; // slide direction
    }
}