using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LoogLib.Utils
{

    public class ViewSizeChangeScale : ViewSizeChange
    {
        public Vector2 ratioScale = Vector2.one;
        public override void UpdateViewSize(Vector2 expectViewSize)
        {
            transform.localScale = new Vector2(expectViewSize.x * ratioScale.x, expectViewSize.y * ratioScale.y);
        }
    }

}