using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

namespace Group7.Environment
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Light))]
    public sealed class CampusLighting : MonoBehaviour
    {
        [SerializeField] Light keyLight;
        [SerializeField, Range(.4f, .95f)] float softDirectScale = .55f;
        [SerializeField, Range(.65f, 1f)] float softAmbientScale = .82f;
        [SerializeField, Min(.25f)] float transitionSeconds = 1.5f;
        [SerializeField] bool editorShortcuts = true;

        float baseline;
        Color sky, horizon, ground;
        float level = 1f;
        float target = 1f;
        bool ready;

        void Reset() => keyLight = GetComponent<Light>();

        void OnEnable()
        {
            if (!keyLight) keyLight = GetComponent<Light>();
            if (!keyLight) { Debug.LogError("CampusLighting requires a Light.", this); return; }
            baseline = keyLight.intensity;
            sky = RenderSettings.ambientSkyColor;
            horizon = RenderSettings.ambientEquatorColor;
            ground = RenderSettings.ambientGroundColor;
            ready = true;
            level = target = 1f;
        }

        // Normalized comfort range. Zero is Soft and never switches the light off.
        public void SetLightingIntensity(float value)
        {
            if (!float.IsNaN(value) && !float.IsInfinity(value)) target = Mathf.Clamp01(value);
        }

        public float GetLightingIntensity() => level;
        public float TargetIntensity => target;
        public void SetSoft() => SetLightingIntensity(0f);
        public void SetNormal() => SetLightingIntensity(1f);
        public void ResetLighting() => SetNormal();

        void Update()
        {
            if (!ready || !keyLight) return;
#if UNITY_EDITOR
            var kb = Keyboard.current;
            if (editorShortcuts && kb != null)
            {
                if (kb.f6Key.wasPressedThisFrame) SetSoft();
                if (kb.f7Key.wasPressedThisFrame) SetNormal();
                if (kb.f8Key.wasPressedThisFrame) ResetLighting();
            }
#endif
            if (level == target) return;
            Apply(Mathf.MoveTowards(level, target, Mathf.Min(.04f, Time.unscaledDeltaTime /
                Mathf.Max(.25f, transitionSeconds))));
        }

        void Apply(float value)
        {
            level = value;
            if (keyLight) keyLight.intensity = baseline * Mathf.Lerp(softDirectScale, 1f, level);
            float scale = Mathf.Lerp(softAmbientScale, 1f, level);
            RenderSettings.ambientSkyColor = sky * scale;
            RenderSettings.ambientEquatorColor = horizon * scale;
            RenderSettings.ambientGroundColor = ground * scale;
        }

        void OnDisable()
        {
            if (ready && level != 1f) Apply(1f);
            ready = false;
        }
    }
}
