#if MK_GLOW
using MK.Glow.LWRP;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace LoogLib.Utils
{

    public class BloomController : MonoBehaviour
    {
        public PostProcessLayer postProcessLayer;

        public IntVariable dirtyGlow;
        protected Bloom mk;
        protected Camera camera;
        public Bloom MK => mk ? mk : mk = GetComponent<PostProcessVolume>().profile.GetSetting<Bloom>();
        public Camera CameraMK => camera ? camera : camera = GetComponent<Camera>();
        private float originIntensity = -1;

        void Start()
        {
            if (postProcessLayer == null)
                postProcessLayer = GetComponent<PostProcessLayer>();
            UpdateGlow();
        }
        private void OnEnable()
        {
            dirtyGlow.AddListener(UpdateGlow);
            UpdateGlow();
        }

        private void OnDisable()
        {
            dirtyGlow.RemoveListener(UpdateGlow);
        }

        void UpdateGlow()
        {
            Debug.Log($"MK State {dirtyGlow.Value}");
            CameraMK.allowHDR = dirtyGlow.Value > 0;

            if (postProcessLayer != null)
            {
                postProcessLayer.enabled = dirtyGlow.Value > 0;
                Debug.Log("Post-processing turned off");
            }
            // MK.enabled.Override(dirtyGlow.Value > 0);
            // MK.active = dirtyGlow.Value > 0;
            // MK.enabled = new BoolParameter() { value = dirtyGlow.Value > 0 };
            // MK.bloomIntensity = new FloatParameter() { value = dirtyGlow.Value > 0 ? originIntensity : 0f };
        }

    }
}

#endif