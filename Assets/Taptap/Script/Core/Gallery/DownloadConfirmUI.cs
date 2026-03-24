// Assets/_Levels/Runtime/DownloadConfirmUI.cs
using System;
using UnityEngine;
using UnityEngine.UI;

public class DownloadConfirmUI : MonoBehaviour
{
    public Text titleText;
    public Text sizeText;
    public Text etaText;
    public Button btnDownload;
    public Button btnCancel;

    Action _onConfirm, _onCancel;

    void Awake(){
        gameObject.SetActive(false);
    }

    public void Show(string title, long bytes, Action onConfirm, Action onCancel){
        _onConfirm = onConfirm; _onCancel = onCancel;
        if (titleText) titleText.text = title;
        if (sizeText)  sizeText.text  = $"Size: {DownloadEstimator.HumanSize(bytes)}";
        var estSec = DownloadEstimator.EstimateSeconds(bytes);
        if (etaText)  etaText.text   = estSec > 0 ? $"Est. time: {DownloadEstimator.HumanTime(estSec)}" : "";
        btnDownload.onClick.RemoveAllListeners();
        btnCancel.onClick.RemoveAllListeners();
        btnDownload.onClick.AddListener(()=> { Hide(); _onConfirm?.Invoke(); });
        btnCancel.onClick.AddListener(()=> { Hide(); _onCancel?.Invoke();  });
        gameObject.SetActive(true);
    }

    public void Hide(){
        gameObject.SetActive(false);
    }
}