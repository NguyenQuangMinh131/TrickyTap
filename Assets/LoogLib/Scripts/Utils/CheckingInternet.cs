using System;
using System.Collections;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace LoogLib.Utils
{

    public class CheckingInternet : MonoBehaviour
    {
        public GameEvent eventStartChecking;
        public float periodCheck = 1f;

        public bool waitConnect = true;

        private bool _isChecking = false;

        public PopupWindow popupWindow;
        // public bool isWaitConnect = true;
        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        void OnEnable()
        {
            eventStartChecking?.AddListener(StartCheckInternet);
        }

        void OnDisable()
        {
            eventStartChecking?.RemoveListener(StartCheckInternet);
        }

        public void StartCheckInternet()
        {
            if (_isChecking) return;
            StartCoroutine(WaitInternetConnect());
        }

        private IEnumerator WaitInternetConnect()
        {
            _isChecking = true;
            do
            {
                if (!IsConnectInternet())
                {
                    Debug.Log("Internet Off");
                    if (!popupWindow.IsOpen)
                    {
                        ShowNotification();
                    }
                    yield return new WaitForSeconds(periodCheck);
                }
                else
                {
                    Debug.Log("Internet On");
                    HideNotification();
                    break;
                }
            } while (waitConnect);
            _isChecking = false;
        }

        private void HideNotification()
        {
            popupWindow.Hide();
        }

        private void ShowNotification()
        {
            popupWindow.Show();
        }

        public bool IsConnectInternet()
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                // Additional platform-specific checks for internet connectivity can be added here
                return true;
            }
            else
            {
                return false;
            }
        }
    }

}