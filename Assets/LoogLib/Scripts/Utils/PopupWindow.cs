using System;
using EazyEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LoogLib.Utils
{

    public class PopupWindow : MonoBehaviour
    {
        public PopupInfoGameEvent popupInfoGameEvent;

        private PopupInfo _activePopupInfo;

        private bool isOpen = false;

        public TextMeshProUGUI txtTitle;
        public TextMeshProUGUI txtMes;

        public Button okBtn;
        public Button cancelBtn;
        public GameObject background;

        private string titleDefault;
        private string mesDefault;

        public UIElement dialogUIElement;

        public bool IsOpen => dialogUIElement.gameObject.activeInHierarchy;

        private int selection = 0;

        void Awake()
        {
            titleDefault = txtTitle.text;
            mesDefault = txtMes.text;
        }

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
            popupInfoGameEvent?.AddListener(OnPopupInfoChanged);
        }

        void OnDisable()
        {
            popupInfoGameEvent?.RemoveListener(OnPopupInfoChanged);
        }

        public void Show()
        {
            dialogUIElement.show();
        }

        public void Hide()
        {
            dialogUIElement.close();
        }
        private void OnPopupInfoChanged(PopupInfo info)
        {
            if (_activePopupInfo == info) return;
            if (_activePopupInfo != null)
            {
                ClosePopup();
            }
            if (info == null)
            {
                if (IsOpen)
                {
                    ClosePopup();
                }
                return;
            }
            _activePopupInfo = info;
            txtTitle.text = string.IsNullOrEmpty(info.title) ? titleDefault : info.title;
            txtMes.text = string.IsNullOrEmpty(info.message) ? mesDefault : info.message;
            okBtn.GetComponentInChildren<TextMeshProUGUI>().text = info.okText;
            cancelBtn.GetComponentInChildren<TextMeshProUGUI>().text = info.cancelText;
            okBtn.gameObject.SetActive(true);
            cancelBtn.gameObject.SetActive(!string.IsNullOrEmpty(info.cancelText) || info.onCancel != null);
            selection = 0;
            background.SetActive(true);
            Show();
        }

        public void OnCloseDone()
        {
            if (selection == 1) _activePopupInfo?.onOk?.Invoke();
            else if (selection == -1) _activePopupInfo?.onCancel?.Invoke();
            _activePopupInfo?.onClose?.Invoke();
            _activePopupInfo = null;
        }

        public void PressOk()
        {
            selection = 1;

        }

        public void PressCancel()
        {
            selection = -1;

        }
        public void ClosePopup()
        {

        }

        public static PopupInfo CopyInfoToTarget(PopupInfo source, PopupInfo target)
        {
            if (source == null) return target;

            if (source.title != null) target.title = source.title;
            if (source.message != null) target.message = source.message;
            if (source.okText != null) target.okText = source.okText;
            if (source.cancelText != null) target.cancelText = source.cancelText;
            if (source.onClose != null) target.onClose = source.onClose;
            if (source.onOk != null) target.onOk = source.onOk;
            if (source.onCancel != null) target.onCancel = source.onCancel;
            return target;
        }

    }


    [System.Serializable]
    public class PopupInfo
    {
        public string title;
        public string message;

        public string okText = "OK";
        public string cancelText;
        public Action onClose;
        public Action onOk;
        public Action onCancel;
    }
}