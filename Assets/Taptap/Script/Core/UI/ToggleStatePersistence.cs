using UnityEngine;

public class ToggleStatePersistence : MonoBehaviour {
    [Header("Refs")]
    public ToggleStateSO sfxToggle;
    public ToggleStateSO bgmToggle;

    const string KEY_SFX = "audio_sfx_on";
    const string KEY_BGM = "audio_bgm_on";

    void Awake(){
        if (sfxToggle){
            bool sfxOn = PlayerPrefs.GetInt(KEY_SFX, 1) == 1;
            sfxToggle.SetSilently(sfxOn);
            sfxToggle.onValueChanged.AddListener(v => {
                PlayerPrefs.SetInt(KEY_SFX, v ? 1 : 0);
                PlayerPrefs.Save();
            });
        }
        if (bgmToggle){
            bool bgmOn = PlayerPrefs.GetInt(KEY_BGM, 1) == 1;
            bgmToggle.SetSilently(bgmOn);
            bgmToggle.onValueChanged.AddListener(v => {
                PlayerPrefs.SetInt(KEY_BGM, v ? 1 : 0);
                PlayerPrefs.Save();
            });
        }
    }
}