using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace LoogLib.Utils
{

    public class AudioAgent : MonoBehaviour
    {
        public GameEvent[] triggerEvents;
        public SoundPlayConfig[] soundPlayConfigs;

        public float cooldown = 0f;

        private float _lastTimeActive = -1;

        public void Play()
        {
            if (cooldown > 0 && (Time.time - _lastTimeActive) < cooldown)
            {
                return;
            }
            _lastTimeActive = Time.time;
            float totalProbability = 0f;
            foreach (SoundPlayConfig config in soundPlayConfigs)
            {
                totalProbability += config.probability;
            }

            float randomValue = Random.Range(0f, totalProbability);

            foreach (SoundPlayConfig config in soundPlayConfigs)
            {
                if (randomValue < config.probability)
                {
                    if (config.soundType == SoundPlayConfig.SoundType.Music)
                    {
                        PlayMusic(config.soundName);
                    }
                    else if (config.soundType == SoundPlayConfig.SoundType.Sfx)
                    {
                        PlaySfx(config.soundName);
                    }
                    return;
                }
                else
                {
                    randomValue -= config.probability;
                }
            }
        }

        void OnEnable()
        {
            foreach (var e in triggerEvents)
            {
                e?.AddListener(OnEventTrigger);
            }
        }

        void OnDisable()
        {
            foreach (var e in triggerEvents)
            {
                e?.RemoveListener(OnEventTrigger);
            }
        }

        private void OnEventTrigger()
        {
            Play();
        }

        public void PlaySfx(string sfx)
        {
            AudioController.PlaySfxProxy(sfx);
        }

        public void PlayMusic(string music)
        {
            AudioController.PlayMusicProxy(music);
        }
    }

    [System.Serializable]
    public class SoundPlayConfig
    {
        public enum SoundType
        {
            Music,
            Sfx
        }
        public string soundName;
        public SoundType soundType;

        public float probability;
    }
}