using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using UnityEngine;

namespace LoogLib.Utils
{

    public class CameraFixedSize : ViewSizeChange
    {

        [Min(1f)]
        public float unitHeight;
        [Min(1f)]
        public float unitWidth;

        [HideInInspector]
        public float UnitPerPx;

        public bool keepWidth = true;

        public GameObjectVariable levelManagerAddress;

        private void Awake()
        {
            Calculate1();
        }
        // Start is called before the first frame update
        void Start()
        {

            Debug.LogFormat("Camera {0}", GetComponent<Camera>().aspect);
        }

        // Update is called once per frame
        void Update()
        {

        }


        private void OnDisable()
        {
            // Calculate();
        }


        [Button]
        public void Calculate()
        {
            //đổi config nếu sai
            if (unitWidth > unitHeight)
            {
                float temp = unitHeight;
                unitHeight = unitWidth;
                unitWidth = temp;
            }
            Camera camera = GetComponent<Camera>();
            var safeArea = GetSafeAreaRect();
            var screenSize = GetScreenSize();
            safeArea = new Rect(0, 0, 1, 1);
            float windowaspect = screenSize.x / screenSize.y;
            float expectHeight = 1f;

            expectHeight = unitWidth / windowaspect;
            camera.orthographicSize = expectHeight / 2f;

            Rect rect = camera.rect;


            rect.width = 1f;
            rect.height = 1f;

            rect.x = (1f - rect.width) / 2f;
            rect.y = 0f + (safeArea.y / screenSize.y);
            camera.rect = rect;
        }

        public override void UpdateViewSize(Vector2 expectViewSize)
        {
            base.UpdateViewSize(expectViewSize);
            unitWidth = expectViewSize.x;
            unitHeight = expectViewSize.y;
            Calculate1();
        }

        [Button]
        public void Calculate1()
        {
            //đổi config nếu sai
            if (unitWidth > unitHeight)
            {
                float temp = unitHeight;
                unitHeight = unitWidth;
                unitWidth = temp;
            }

            Camera camera = GetComponent<Camera>();

            var safeArea = GetSafeAreaRect();
            var screenSize = GetScreenSize();
            safeArea = new Rect(0, 0, screenSize.x, screenSize.y);

            float windowaspect = safeArea.width / safeArea.height;
            //Debug.LogFormat("Camera {0}/{1}/{2}", safeArea, screenSize, Screen.safeArea, windowaspect);
            // return;

            // camera.orthographicSize = (screenSize.y / safeArea.height) * (unitHeight / 2f);
            float maxUnitWidth = unitHeight * windowaspect;
            float ratioHeight = 1f;
            float ratioWidth = 1f;

            camera.aspect = screenSize.x / screenSize.y;
            float unitHeightFull = unitHeight * (screenSize.y / safeArea.height);
            var actualHeight = unitHeight;

            if (maxUnitWidth < unitWidth)  //cant display expect width need recalcualte by width
            {

                //safe area height = unitheight thì height cả screen cần tăng lên
                // camera.orthographicSize = unitHeight / 2;
                actualHeight = (unitWidth / camera.aspect);
                camera.orthographicSize = actualHeight / 2;
                UnitPerPx = unitWidth / safeArea.width;


                Debug.LogFormat("Camera Fixed Size width");
            }
            else
            {
                camera.orthographicSize = (unitHeight / 2f);
                ratioWidth = unitWidth / maxUnitWidth;
                UnitPerPx = unitHeight / safeArea.height;

                Debug.LogFormat("Camera Fixed Size height");
                // camera.aspect = unitWidth / screenSize.y;
                var offsetY = actualHeight * (100f / screenSize.y);
                Debug.Log($"Tuning level manager {actualHeight}/{screenSize.y}/{offsetY}");
                AdjustGameScene(offsetY);
            }
            ratioHeight = unitHeight / unitHeight;

            // Debug.LogFormat("Camera {0}/{1}/{2}", camera.aspect, screenSize, safeArea);

            Rect rect = camera.rect;


            /* rect.width = ratioWidth;
            rect.height = ratioHeight;

            rect.x = (1f - ratioWidth) / 2f;
            // rect.y = 0f + ((safeArea.y + 250f) / screenSize.y);
            rect.y = 0f + ((safeArea.y) / screenSize.y);
            camera.rect = rect;

            Rect rect = camera.rect; */


            rect.width = 1f;
            rect.height = 1f;

            rect.x = 0;
            rect.y = 0;
            camera.rect = rect;
        }

        private void AdjustGameScene(float offsetY)
        {
            if (Application.isPlaying)
            {
                transform.position = transform.position.MMSetY(-offsetY);
            }
            // if (Application.isPlaying && !LogicUtils.IsScriptAddressNull(levelManagerAddress))
            // {
            //     transform.position = Vector3.zero
            //     levelManagerAddress.Value.transform.position = levelManagerAddress.Value.transform.position.MMSetY(offsetY);
            // }
        }

        [Button]
        public void Calculate2()
        {
            //đổi config nếu sai
            if (unitWidth > unitHeight)
            {
                float temp = unitHeight;
                unitHeight = unitWidth;
                unitWidth = temp;
            }

            Camera camera = GetComponent<Camera>();
            var screenSize = GetScreenSize();
            camera.aspect = screenSize.x / screenSize.y;
            camera.orthographicSize = 0.5f * unitWidth * screenSize.y / screenSize.x;

            Rect rect = camera.rect;


            rect.width = 1f;
            rect.height = 1f;

            rect.x = 0;
            rect.y = 0;
            camera.rect = rect;
        }
        public void UpdateDisplay()
        {
            Calculate();
        }

        public Vector2 GetScreenSize()
        {
            Vector2 screenSize = Vector2.one;
#if UNITY_EDITOR
            screenSize = GetMainGameViewSize();
#else
	        screenSize.x = Screen.width;
	        screenSize.y = Screen.height;
#endif
            return screenSize;
        }

        public Rect GetSafeAreaRect()
        {
            Vector2 safeAreaSize = Vector2.one;
            Rect safeRect;
#if UNITY_EDITOR
            safeAreaSize = GetMainGameViewSize();
            safeRect = new Rect(0, 0, safeAreaSize.x, safeAreaSize.y);
#else
	        safeAreaSize.x = Screen.safeArea.width;
	        safeAreaSize.y = Screen.safeArea.height;
	        safeRect = Screen.safeArea;
#endif

            if (safeAreaSize.x == Screen.safeArea.width && safeAreaSize.y > Screen.safeArea.height)
            {
                safeRect = Screen.safeArea;
            }
            return safeRect;
        }

        public static Vector2 GetMainGameViewSize()
        {
            System.Type T = System.Type.GetType("UnityEditor.GameView,UnityEditor");
            System.Reflection.MethodInfo GetSizeOfMainGameView = T.GetMethod("GetSizeOfMainGameView", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            System.Object Res = GetSizeOfMainGameView.Invoke(null, null);
            return (Vector2)Res;
        }

        [Button]
        public void CheckAspect()
        {
            Debug.LogFormat("Aspect Camera " + GetComponent<Camera>().aspect);
        }

        private void OnValidate()
        {
            Calculate1();
        }
    }

}