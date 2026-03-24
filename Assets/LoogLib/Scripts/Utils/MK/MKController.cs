#if MK_GLOW
using MK.Glow.LWRP;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using UnityEngin
using UnityEngine.Rendering.PostProcessing;

namespace LoogLib.Utils
{
    public class MKController : MonoBehaviour
    , MMEventListener<FirstRenderMKEvent>
    {
        public IntVariable dirtyGlow;
        protected Bloom mk;
        protected Camera camera;
        public Bloom MK => mk ? mk : mk = GetComponent<PostProcessVolume>().profile.GetSetting<Bloom>();
        public Camera CameraMK => camera ? camera : camera = GetComponent<Camera>();
        private float originIntensity = -1;
        private void OnEnable()
        {
            MMEventManager.AddListener(this);
        }

        private void OnDisable()
        {
            MMEventManager.RemoveListener(this);
            dirtyGlow.RemoveListener(UpdateGlow);
        }

        void UpdateGlow()
        {
            Debug.Log($"MK State {dirtyGlow.Value}");
            CameraMK.allowHDR = dirtyGlow.Value > 0;
            MK.enabled.Override(dirtyGlow.Value > 0);
            // MK.enabled = new BoolParameter() { value = dirtyGlow.Value > 0 };
            // MK.bloomIntensity = new FloatParameter() { value = dirtyGlow.Value > 0 ? originIntensity : 0f };
        }

        public void OnMMEvent(FirstRenderMKEvent eventType)
        {
            if (eventType.target == gameObject)
            {
                UpdateGlow();
                dirtyGlow.AddListener(UpdateGlow);
            }
        }

    }
}

#endif
