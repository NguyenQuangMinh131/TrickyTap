using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class UIToggle : MonoBehaviour
{
    [Header("UI Elements")]
    public Image redImage;
    public Image greenImage;
    public Button toggleButton;

    [Header("Scriptable State")]
    public ToggleStateSO toggleState;

    [Header("Events")]
    public UnityEvent onToggleOn;
    public UnityEvent onToggleOff;

    private void OnEnable()
    {
        if (toggleButton == null)
            toggleButton = GetComponent<Button>();

        if (toggleButton != null)
            toggleButton.onClick.AddListener(OnButtonClicked);

        if (toggleState != null)
            toggleState.onValueChanged.AddListener(OnStateChanged);

        UpdateUI(toggleState != null ? toggleState.IsOn : false);
    }

    private void OnDisable()
    {
        if (toggleButton != null)
            toggleButton.onClick.RemoveListener(OnButtonClicked);

        if (toggleState != null)
            toggleState.onValueChanged.RemoveListener(OnStateChanged);
    }

    private void OnButtonClicked()
    {
        if (toggleState != null)
        {
            toggleState.IsOn = !toggleState.IsOn;
            Debug.Log($"[UIToggle] {name} set state: {(toggleState.IsOn ? "ON" : "OFF")}");
        }
        else
        {
            Debug.LogWarning($"[UIToggle] {name} has no ToggleStateSO assigned!");
        }
    }

    private void OnStateChanged(bool isOn)
    {
        UpdateUI(isOn);

        Debug.Log($"[UIToggle] {name} state changed → {(isOn ? "ON" : "OFF")}");

        if (isOn)
            onToggleOn.Invoke();
        else
            onToggleOff.Invoke();
    }

    private void UpdateUI(bool isOn)
    {
        if (redImage != null) redImage.enabled = !isOn;
        if (greenImage != null) greenImage.enabled = isOn;
    }
}
