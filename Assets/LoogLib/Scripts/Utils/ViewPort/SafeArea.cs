using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace LoogLib.Utils
{

    [RequireComponent(typeof(RectTransform))]
    public class SafeArea : MonoBehaviour
    {

        private void Awake()
        {
            UpdateDisplay();
        }

        [Button]
        public void UpdateDisplay()
        {
            Vector2 pxSize;
#if UNITY_EDITOR
            pxSize = GetMainGameViewSize();
#else
	        pxSize.x = Screen.width;
	        pxSize.y = Screen.height;
#endif

            var rectTranform = GetComponent<RectTransform>();
            if (!isDeviceView())
            {
                rectTranform.anchorMin = Vector2.zero;
                rectTranform.anchorMax = Vector2.one;
                return;
            }

            var safeArea = Screen.safeArea;
            var anchorMin = safeArea.position;
            var anchorMax = anchorMin + safeArea.size;

            // Debug.LogFormat("Safe Area {0}/{1}/{2}/{3}", anchorMin, safeArea.height, safeArea.size, pxSize.y);

            anchorMin.x /= pxSize.x;
            anchorMin.y /= pxSize.y;
            anchorMax.x /= pxSize.x;
            anchorMax.y /= pxSize.y;

            rectTranform.anchorMin = anchorMin;
            rectTranform.anchorMax = anchorMax;
        }

        public void UpdateDisplayBackup()
        {
            var rectTranform = GetComponent<RectTransform>();
            var safeArea = Screen.safeArea;
            var anchorMin = safeArea.position;
            var anchorMax = anchorMin + safeArea.size;

            // Debug.LogFormat("Safe Area {0}/{1}/{2}/{3}", anchorMin, safeArea.height, safeArea.size, Screen.height);

            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;

            rectTranform.anchorMin = anchorMin;
            rectTranform.anchorMax = anchorMax;
        }
        private bool isDeviceView()
        {
            Vector2 pxSize;
#if UNITY_EDITOR
            pxSize = GetMainGameViewSize();
#else
	        pxSize.x = Screen.safeArea.width;
	        pxSize.y = Screen.safeArea.height;;
#endif
            if (pxSize.x == Screen.safeArea.width && pxSize.y > Screen.safeArea.height)
            {
                return true;
            }
            return false;
        }

        public static Vector2 GetMainGameViewSize()
        {
            System.Type T = System.Type.GetType("UnityEditor.GameView,UnityEditor");
            System.Reflection.MethodInfo GetSizeOfMainGameView = T.GetMethod("GetSizeOfMainGameView", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            System.Object Res = GetSizeOfMainGameView.Invoke(null, null);
            return (Vector2)Res;
        }

    }

}