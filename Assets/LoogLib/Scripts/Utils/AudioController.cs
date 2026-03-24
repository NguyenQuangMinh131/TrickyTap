using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace LoogLib.Utils
{

    [Serializable]
    public class AudioClipData
    {
        public string id;
        [OnValueChanged("UpdateId")] public AudioClip audioFile;


        private void UpdateId()
        {
            id = audioFile.name;
        }
    }



    public class AudioController : MonoBehaviour
    {
        [BoxGroup("Singleton")] public static AudioController Instance { get; private set; }


        [BoxGroup("References"), SerializeField] protected AudioSource bgPlayer;
        [BoxGroup("References"), SerializeField] protected AudioSource sfxPlayer;
        [BoxGroup("References"), SerializeField] protected AudioSource[] sfxPlayers;
        [BoxGroup("References"), SerializeField] protected AudioSource sfxLoop;
        [BoxGroup("References"), SerializeField] protected AudioSource engineSoundPlayer;


        [BoxGroup("Audio Clip Database"), SerializeField] protected List<AudioClipData> audioClipDatabase = new();

        [BoxGroup("Data Storage")] private Coroutine engineSoundCoroutine;
        [BoxGroup("Data Storage")] private bool engineStarted;
        [BoxGroup("Data Storage")] private bool engineIdle;

        // public GameStateVariable gameStateVariable;
        // public UserSettingsConfigVariable userSettingsConfigVariable;

        private UserSettingsConfig UserSettings; //=> userSettingsConfigVariable.Value;

        public bool MusicOn => UserSettings.musicOn;
        public bool SfxOn => UserSettings.sfxOn;
        public bool VibrationOn => UserSettings.vibrationOn;

        private List<AudioSource> allAudios = new List<AudioSource>();


        #region Lifecycle Functions

        private void Awake()
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            allAudios.Clear();
            allAudios.Add(bgPlayer);
            allAudios.Add(sfxPlayer);
            allAudios.AddRange(sfxPlayers);
            allAudios.Add(sfxLoop);
        }


        private void OnEnable()
        {
            // gameStateVariable?.AddListener(OnGameStateChanged);
            // userSettingsConfigVariable?.AddListener(OnUserSettingConfigChanged);
        }


        private void OnDisable()
        {
            // gameStateVariable?.RemoveListener(OnGameStateChanged);
            // userSettingsConfigVariable?.RemoveListener(OnUserSettingConfigChanged);
        }

        #endregion


        #region Audio Triggers

        public static void PlayMusicProxy(string _id)
        {
            if (Instance != null)
            {
                Instance.PlayMusic(_id);
            }
        }

        public void PlayMusic(string _id)
        {
            if (!UserSettings.musicOn)
                return;

            var targetClip = GetAudioClipFile(_id);
            Debug.LogFormat("AudioController PlayMusic {0}", _id);
            if (bgPlayer.clip && bgPlayer.clip.Equals(targetClip))
            {
                if (!bgPlayer.isPlaying)
                {
                    bgPlayer.Play();
                }
            }
            else if (targetClip != null)
            {
                bgPlayer.clip = targetClip;
                bgPlayer.Play();
            }
        }

        public static void PlaySfxProxy(string _id)
        {
            if (Instance != null)
            {
                Instance.PlaySfx(_id);
            }
        }

        public static void PlaySfxLoopProxy(string _id)
        {
            if (Instance != null)
            {
                Instance.PlaySfxLoop(_id);
            }
        }

        public static void StopSfxLoopProxy()
        {
            Debug.LogFormat("AudioController StopSfxLoopProxy");
            if (Instance != null)
            {
                Instance.StopSfxLoop();
            }
        }
        public void PlaySfx(string _id)
        {
            if (!UserSettings.sfxOn)
                return;

            Debug.LogFormat("AudioController PlaySfx {0}", _id);
            // sfxPlayer.PlayOneShot(GetAudioClipFile(_id));
            foreach (var player in sfxPlayers)
            {
                if (!player.isPlaying)
                {
                    player.PlayOneShot(GetAudioClipFile(_id));
                    return;
                }
            }
            if (sfxPlayers.Length > 0)
            {
                sfxPlayers[0].PlayOneShot(GetAudioClipFile(_id));
            }
        }

        private string sfxLoopPlayingClipId;
        public void PlaySfxLoop(string _id)
        {
            if (!UserSettings.musicOn)
                return;

            if (sfxLoopPlayingClipId?.Equals(_id) ?? false) return;

            Debug.LogFormat("AudioController PlaySfxLoop {0}", _id);
            var targetClip = GetAudioClipFile(_id);
            if (sfxLoop.clip && sfxLoop.clip.Equals(targetClip))
            {
                if (!sfxLoop.isPlaying)
                {
                    sfxLoopPlayingClipId = _id;
                    sfxLoop.Play();
                }
            }
            else if (targetClip != null)
            {
                sfxLoopPlayingClipId = _id;
                sfxLoop.clip = targetClip;
                sfxLoop.Play();
            }
        }

        public void StopSfxLoop()
        {
            sfxLoopPlayingClipId = string.Empty;
            sfxLoop.Stop();
        }


        public void StopMusic()
        {
            bgPlayer.Stop();
        }


        private void PlayEngineSound(string _id)
        {
            var clip = GetAudioClipFile(_id);
            if (clip != null)
            {
                engineSoundPlayer.clip = clip;
                engineSoundPlayer.Play();
            }
        }

        #endregion


        #region Engine Sound Handle

        public void StartEngineSound()
        {
            if (!UserSettings.sfxOn)
            {
                return;
            }

        }





        #endregion


        #region Utilities

        /*private void OnGameStateChanged(GameState gameState)
        {
            switch (gameState)
            {
                case GameState.StartLevel:
                    PlayMusic("music_ingame");
                    break;
                case GameState.Home:
                    PlayMusic("music_menu");
                    break;
                default:
                    break;
            }
        }*/

        private void OnUserSettingConfigChanged()
        {
            if (UserSettings.musicOn)
            {
                PlayMusic("music_menu");
            }
            else
            {
                StopMusic();
            }
        }


        private AudioClip GetAudioClipFile(string _id)
        {
            var result = audioClipDatabase.Find(_x => _x.id == _id)?.audioFile;
            return result;
        }

        public static void PauseAll()
        {
            if (Instance != null)
            {
                Instance.DoPauseAll();
            }
        }

        internal static void UnpauseAll()
        {
            if (Instance != null)
            {
                Instance.DoUnPauseAll();
            }
        }
        public static void MuteAll()
        {
            if (Instance != null)
            {
                Instance.DoMuteAll();
            }
        }


        internal static void UnmuteAll()
        {
            if (Instance != null)
            {
                Instance.DoUnMuteAll();
            }
        }

        private List<AudioSource> pauseAudios = new List<AudioSource>();
        private void DoPauseAll()
        {
            foreach (var item in allAudios)
            {
                if (item.isPlaying)
                {
                    pauseAudios.Add(item);
                }
            }
        }

        private void DoUnPauseAll()
        {
            foreach (var item in pauseAudios)
            {
                item.UnPause();
            }
            pauseAudios.Clear();
        }

        private List<AudioSource> muteAudios = new List<AudioSource>();
        private void DoMuteAll()
        {
            foreach (var item in allAudios)
            {
                if (!item.mute)
                {
                    muteAudios.Add(item);
                }
            }
        }

        private void DoUnMuteAll()
        {
            foreach (var item in muteAudios)
            {
                item.mute = false;
            }
            muteAudios.Clear();
        }


#if UNITY_EDITOR
        public List<AudioClip> sourceClips;
        [Button]
        public void GenerateAudioClipDatabase()
        {
            var temp = sourceClips.Select(_clip => new AudioClipData
            {
                id = _clip.name,
                audioFile = _clip
            }).ToList();
            audioClipDatabase = temp;
        }


#endif

        #endregion
    }

    [Serializable]
    public class UserSettingsConfig
    {
        public bool musicOn;
        public bool sfxOn;
        public bool vibrationOn;
    }
}