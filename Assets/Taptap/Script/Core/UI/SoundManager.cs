using UnityEngine;

namespace TapTap {
    [DefaultExecutionOrder(-50)] // chạy sớm hơn UI
    public class SoundManager : MonoBehaviour {
        public static SoundManager I;

        [Header("Audio Sources")]
        public AudioSource sfxSource;

        [Header("Toggles")]
        public ToggleStateSO sfxToggle;   // drag đúng asset SFX_Toggle vào đây

        [Header("Clips")]
        public AudioClip tapRight, tapWrong, removeTile, bomb, boosterCollect;

        void Awake() {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this;
            DontDestroyOnLoad(gameObject);

            // Đảm bảo có AudioListener
            if (FindFirstObjectByType<AudioListener>() == null) {
                var cam = Camera.main;
                if (cam) cam.gameObject.AddComponent<AudioListener>();
                else { var go = new GameObject("TempAudioListener"); go.AddComponent<AudioListener>(); DontDestroyOnLoad(go); }
            }

            AudioListener.pause = false;
            AudioListener.volume = 1f;
        }

        void OnEnable() {
            if (sfxToggle != null) sfxToggle.onValueChanged.AddListener(OnSfxToggleChanged);

            // Fallback lần đầu cài: nếu không có PlayerPrefs thì bật ON
            if (sfxToggle != null && !PlayerPrefs.HasKey("audio_sfx_on")) {
                sfxToggle.SetSilently(true);
            }

            ApplySfxToggleImmediate();
            LogAudioState("OnEnable");
        }

        void OnDisable() {
            if (sfxToggle != null) sfxToggle.onValueChanged.RemoveListener(OnSfxToggleChanged);
        }

        void OnSfxToggleChanged(bool on) {
            ApplySfxToggleImmediate();
            LogAudioState("ToggleChanged");
        }

        void ApplySfxToggleImmediate() {
            if (!sfxSource) return;
            bool on = (sfxToggle == null) || sfxToggle.IsOn;
            sfxSource.mute = !on;
            sfxSource.ignoreListenerPause = true; // tránh bị pause toàn cục
            if (!on) sfxSource.Stop();            // dừng ngay tiếng đang kêu
        }

        void LogAudioState(string tag) {
#if UNITY_ANDROID
            bool hasListener = (FindFirstObjectByType<AudioListener>() != null);
            string toggleStr = (sfxToggle != null ? sfxToggle.IsOn.ToString() : "(null)");
            string srcStr    = (sfxSource != null ? "ok" : "NULL");
            bool   mute      = (sfxSource != null && sfxSource.mute);
            float  vol       = (sfxSource != null ? sfxSource.volume : 0f);
            int    clipCnt   = (tapRight ? 1 : 0) + (tapWrong ? 1 : 0) + (removeTile ? 1 : 0) + (bomb ? 1 : 0) + (boosterCollect ? 1 : 0);

            Debug.Log(
                $"[SFX][{tag}] hasListener={hasListener} " +
                $"toggle={toggleStr} source={srcStr} mute={mute} vol={vol} clips={clipCnt}"
            );
#endif
        }

        public void PlaySfx(AudioClip clip, float volume = 1f, float pitch = 1f) {
            if (!clip || !sfxSource) { Debug.LogWarning("[SFX] Missing clip/source"); return; }
            if (sfxToggle && !sfxToggle.IsOn) return;
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(clip, volume);
        }

        public void TapRight()      => PlaySfx(tapRight,   0.9f, Random.Range(0.95f,1.05f));
        public void TapWrong()      => PlaySfx(tapWrong,   0.9f, Random.Range(0.9f, 1.1f));
        public void RemoveTile()    => PlaySfx(removeTile, 0.9f);
        public void Bomb()          => PlaySfx(bomb,       1f);
        public void BoosterCollect()=> PlaySfx(boosterCollect, 1f);
    }
}
