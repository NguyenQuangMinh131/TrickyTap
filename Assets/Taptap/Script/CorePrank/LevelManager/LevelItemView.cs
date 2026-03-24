// Assets/_Levels/Runtime/LevelItemView.cs

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelItemView : MonoBehaviour
{
    public Image thumbnail;
    public TMP_Text  title;
    public GameObject lockIcon;
    public Button button;

    LevelDef bound;

    public void Bind(LevelDef def, bool unlocked, System.Action onClick){
        bound = def;
        if (thumbnail) thumbnail.sprite = def.thumbnail;
        if (title)     title.text = def.displayName;
        if (lockIcon)  lockIcon.SetActive(!unlocked);
        if (button){
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(()=> onClick?.Invoke());
        }
    }
}