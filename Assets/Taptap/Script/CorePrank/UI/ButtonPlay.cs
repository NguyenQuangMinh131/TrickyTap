using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonPlay : MonoBehaviour
{
    public TMP_Text textLevel;
    public Button playButton;
    // Start is called before the first frame update
    void Start()
    {
        if (LevelManager.I == null) return;
        var level = LevelManager.I.GetCurrentLevel();
        textLevel.text = level.displayName;
        playButton.onClick.AddListener(OnClickPlay);
    }

    private void OnClickPlay()
    {
        var def = LevelManager.I.GetCurrentLevel();
        LevelManager.I.PlayLevel(def);
    }
}
