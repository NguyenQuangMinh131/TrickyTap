using System;
//using AudioManager;
using EazyEngine.Tween;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
//using SpaceShip.Audio;
using UnityEngine;
using UnityEngine.Events;
using UnityExtensions.Tween;
using AnimationInfo = EazyEngine.Tween.AnimationInfo;

namespace EazyEngine.UI
{
    public interface IBackBehaviour
    {
        void OnBack();
        int GetIndex();
        bool BlockHere();
    }

    public class UIElement : MonoBehaviour, ISerializationCallbackReceiver, IBackBehaviour
    {
        public TweenAsset tweenShow;
        public TweenAsset tweenClose;
        public TweenAsset tweenActive;
        public UnityEvent onStartCloseEvent, onStartShow, onCompleteShow;
        [NonSerialized] public AnimationInfo cacheShowAnim, cacheShowClose;

        public TweenPlayer localTweenShow;
        public TweenPlayer localTweenHide;

        [SerializeField] protected bool isSoundPopupFx;


        protected bool isActive;
        public bool IsActive
        {
            get => isActive;
            set => isActive = value;
        }
        public void showRelative()
        {
            show(false);
        }

        public void hideRelative()
        {
            close(false);
        }

        public void ShowBool(bool active)
        {
            if (active)
            {
                show();
            }
            else
            {
                close();
            }
        }

        [Button]
        public void show()
        {
            show(false);
        }

        public void show(bool imediately)
        {
            onStartShow?.Invoke();
            IsActive = true;
            if (!imediately)
            {
                var o = gameObject;
                if (!o.activeSelf)
                    o.SetActive(true);
                if (tweenShow && cacheShowAnim.normalizedTime < 1)
                {
                    TweenBehavior.Instance.pushAnimation(
                        cacheShowAnim ?? (cacheShowAnim =
                            (AnimationInfo)SerializationUtility.CreateCopy(tweenShow._animation)), o);
                }
                else if (localTweenShow)
                {
                    localTweenShow.ForcePlayRuntime();
                }
            }
            else
            {
                var o = gameObject;
                if (!o.activeSelf)
                    o.SetActive(true);
                if (tweenShow && cacheShowAnim.normalizedTime < 1)
                {
                    TweenBehavior.Instance.pushAnimation(
                        cacheShowAnim ?? (cacheShowAnim =
                            (AnimationInfo)SerializationUtility.CreateCopy(tweenShow._animation)), o);
                }
                else if (localTweenShow)
                {
                    localTweenShow.ForcePlayRuntime();
                    localTweenShow.Sample(1);
                }
            }
        }

        public void closeIfOpen()
        {   
            if (gameObject.activeSelf)
            {
                close();
            }
        }

        public void close()
        {
            onStartCloseEvent.Invoke();
            IsActive = false;
            if (tweenClose)
            {
                TweenBehavior.Instance.pushAnimation(
                    cacheShowClose ?? (cacheShowClose =
                        (AnimationInfo)SerializationUtility.CreateCopy(tweenClose._animation)), gameObject);
            }
            else if (tweenShow)
            {
                TweenBehavior.Instance.pushAnimation(
                    cacheShowAnim ?? (cacheShowAnim =
                        (AnimationInfo)SerializationUtility.CreateCopy(tweenShow._animation)), gameObject,
                    PlayDirection.Back);
            }
            else if (localTweenHide)
            {
                localTweenHide.Play();
            }
            else if (localTweenShow)
            {
                localTweenShow.ForcePlayBackRuntime();
            }
            else
            {
                gameObject.SetActive(false);
            }
        }


        [Button]
        private void ResetTween()
        {
            localTweenShow.normalizedTime = 0f;
        }

        public void close(bool imediately)
        {
            if (imediately)
            {
                if (tweenShow)
                {
                    cacheShowAnim.normalizedTime = 0;
                    cacheShowAnim._onBackArrived?.Invoke();
                }
                else if (localTweenShow)
                {
                    localTweenShow.normalizedTime = 0;
                    localTweenShow._onBackArrived.Invoke();
                }
                else
                {
                    if (gameObject.activeSelf)
                        gameObject.SetActive(false);
                }
            }
        }

        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
            if (tweenShow)
            {
                cacheShowAnim = (AnimationInfo)SerializationUtility.CreateCopy(tweenShow._animation);
                if (!tweenClose && cacheShowAnim != null)
                {
                    if (cacheShowAnim._onBackArrived == null)
                    {
                        cacheShowAnim._onBackArrived = new UnityEvent();
                    }

                    cacheShowAnim._onBackArrived.AddListener(() => { gameObject.SetActive(false); });
                }
            }
            else if (localTweenShow)
            {
                localTweenShow.onBackArrived += () => { gameObject.SetActive(false); };
            }
        }

        public bool RegisterOnBack;
        [ShowIf("RegisterOnBack")] public int indexLayer;

        public void OnBack()
        {
            if (RegisterOnBack)
            {
                close();
            }
        }

        public int GetIndex()
        {
            return indexLayer;
        }

        public bool BlockHere()
        {
            return RegisterOnBack;
        }

        void OnCompleteShow()
        {
            onCompleteShow.Invoke();
        }

        private void OnEnable()
        {
            if (localTweenShow)
            {
                localTweenShow.onForwardArrived += OnCompleteShow;
            }

            if (isSoundPopupFx)
            {
                //SoundManager.FastPlaySound(AudioConstant.POPUP_SFX);
            }
        }

        private void OnDisable()
        {
            if (localTweenShow)
            {
                localTweenShow.onForwardArrived -= OnCompleteShow;
            }
        }
    }
}