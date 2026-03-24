using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "ToggleState", menuName = "UI/Toggle State")]
public class ToggleStateSO : ScriptableObject
{
    [SerializeField] private bool _isOn = true;
    public UnityEvent<bool> onValueChanged;

    public bool IsOn
    {
        get => _isOn;
        set
        {
            if (_isOn == value) return;
            _isOn = value;
            onValueChanged?.Invoke(_isOn);
        }
    }
    
    public void SetSilently(bool v) { _isOn = v; }
}
