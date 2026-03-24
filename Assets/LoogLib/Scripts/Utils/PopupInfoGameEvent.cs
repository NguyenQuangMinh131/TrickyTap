using ScriptableObjectArchitecture;
using UnityEngine;

namespace LoogLib.Utils
{
    [System.Serializable]
    [CreateAssetMenu(
        fileName = "PopupInfoGameEvent.asset",
        menuName = SOArchitecture_Utility.GAME_EVENT + "PopupInfo",
        order = 120)]
    public sealed class PopupInfoGameEvent : GameEventBase<PopupInfo>
    {
    }
}