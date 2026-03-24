using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace LoogLib.Utils
{


    public class FpsCounter : MonoBehaviour
        // , FpsInfoSupply
    {
        public static FpsCounter Instance;
        [SerializeField] private TextMeshProUGUI _fpsText;
        [SerializeField] private float _hudRefreshRate = 1f;

        private float _timer;


        private int fps;

        void Awake()
        {
            Instance = this;
            // TQCFirebaseManager.fptInfoSupply = this;
            gameObject.SetActive(false);

#if DEV
			gameObject.SetActive(true);
#endif
#if RELEASE
			gameObject.SetActive(false);
#endif
        }

        private void Update()
        {
            if (Time.unscaledTime > _timer)
            {
                fps = (int)(1f / Time.unscaledDeltaTime);
                UpdateDisplay();
                _timer = Time.unscaledTime + _hudRefreshRate;
            }
        }

        private void UpdateDisplay()
        {
            if (_fpsText != null && _fpsText.gameObject.activeInHierarchy)
            {
                _fpsText.text = "FPS: " + fps;
            }
        }

        public static int GetFPS()
        {
            if (Instance != null)
            {
                return Instance.fps;
            }
            return -1;
        }

        public int GetCurrentFps()
        {
            return FpsCounter.GetFPS();
        }
    }

}