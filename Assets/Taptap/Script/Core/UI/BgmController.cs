using UnityEngine;

public class BgmController : MonoBehaviour {
    [Header("Refs")]
    public AudioSource bgmSource;    // kéo AudioSource phát nhạc nền
    public ToggleStateSO bgmToggle;  // kéo SO BGM vào

    void OnEnable(){
        if (bgmToggle != null) bgmToggle.onValueChanged.AddListener(OnBgmToggleChanged);
        ApplyBgmToggle();
    }
    void OnDisable(){
        if (bgmToggle != null) bgmToggle.onValueChanged.RemoveListener(OnBgmToggleChanged);
    }

    void OnBgmToggleChanged(bool on){ ApplyBgmToggle(); }

    public void PlayClip(AudioClip clip, float volume = 0.2f, bool loop = true){
        if (!bgmSource) return;
        bgmSource.clip  = clip;
        bgmSource.volume= volume;
        bgmSource.loop  = loop;

        if (clip){
            if (bgmToggle == null || bgmToggle.IsOn){
                if (!bgmSource.isPlaying) bgmSource.Play();
                bgmSource.mute = false; // phòng hờ
            } else {
                // người dùng đang tắt BGM
                bgmSource.mute = true;  // hoặc bgmSource.Pause();
            }
        }
    }

    void ApplyBgmToggle(){
        if (!bgmSource) return;
        bool on = (bgmToggle == null) || bgmToggle.IsOn;
        // Bạn có thể chọn: mute (giữ thời điểm phát) hoặc Pause/UnPause
        bgmSource.mute = !on;
        // Nếu muốn pause hẳn:
        // if (on) { if (bgmSource.clip && !bgmSource.isPlaying) bgmSource.Play(); }
        // else bgmSource.Pause();
    }
}