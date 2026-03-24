using UnityEngine;

[DefaultExecutionOrder(-49)]
public class BgmToggleController : MonoBehaviour {
    public AudioSource bgmSource;
    public ToggleStateSO bgmToggle;

    void Reset(){ bgmSource = GetComponent<AudioSource>(); }

    void OnEnable(){
        if (bgmToggle) bgmToggle.onValueChanged.AddListener(OnBgmChanged);
        ApplyImmediate();
    }
    void OnDisable(){
        if (bgmToggle) bgmToggle.onValueChanged.RemoveListener(OnBgmChanged);
    }
    void OnBgmChanged(bool on){ ApplyImmediate(); }

    public void ApplyImmediate(){
        if (!bgmSource) return;
        bool on = (bgmToggle == null) || bgmToggle.IsOn;
        bgmSource.mute = !on;
        if (on){
            if (bgmSource.clip && !bgmSource.isPlaying) bgmSource.Play();
            bgmSource.UnPause();
        } else {
            bgmSource.Pause();
        }
    }
}