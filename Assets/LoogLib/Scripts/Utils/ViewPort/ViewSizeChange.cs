using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace LoogLib.Utils
{

    public class ViewSizeChange : MonoBehaviour
    {
        public UnityEvent OnUpdateViewSize;
        public virtual void UpdateViewSize(Vector2 expectViewSize)
        {
            OnUpdateViewSize?.Invoke();
        }

        public static void UpdateAllViewSize(Vector2 expectViewSize)
        {
            foreach (var item in FindObjectsOfType<ViewSizeChange>())
            {
                item.UpdateViewSize(expectViewSize);
            }
        }
    }

}