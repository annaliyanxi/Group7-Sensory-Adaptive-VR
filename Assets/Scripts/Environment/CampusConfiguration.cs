using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

namespace Group7.Environment
{
    public enum EnvironmentComplexity { Low = 0, Medium = 1, High = 2 }

    [DisallowMultipleComponent]
    public sealed class CampusConfiguration : MonoBehaviour
    {
        [System.Serializable]
        struct Preset
        {
            [Range(0, 1)] public float lighting;
            [Range(0, 1)] public float volume;
        }

        [SerializeField] CampusLighting lighting;
        [SerializeField] CampusAmbience ambience;
        [SerializeField] Preset low = new Preset { lighting = .2f, volume = .2f };
        [SerializeField] Preset medium = new Preset { lighting = 1f, volume = .5f };
        [SerializeField] Preset high = new Preset { lighting = 1f, volume = .75f };
        public EnvironmentComplexity Complexity { get; private set; } = EnvironmentComplexity.Medium;
        public bool LightingOverridden { get; private set; }
        public bool VolumeOverridden { get; private set; }
        public bool IsReady => lighting && ambience && lighting.isActiveAndEnabled && ambience.isActiveAndEnabled;
        public float LightingTarget => lighting ? lighting.TargetIntensity : 0;
        public bool IsMuted => ambience && ambience.IsMuted;

        void Start()
        {
            if (!IsReady) Debug.LogWarning("CampusConfiguration needs active lighting and ambience.", this);
            else ApplyPreset();
        }

        public int GetEnvironmentComplexity() => (int)Complexity;
        public float GetLightingIntensity() => lighting ? lighting.GetLightingIntensity() : 0;
        public float GetAmbientVolume() => ambience ? ambience.GetAmbientVolume() : 0;

        // Sample on the Unity main thread after Start. Missing data is not a Low preset.
        public bool TryGetEnvironmentState(out CampusEnvironmentState state)
        {
            state = default;
            if (!isActiveAndEnabled || !IsReady) return false;
            state = new CampusEnvironmentState
            {
                environmentComplexity = GetEnvironmentComplexity(),
                ambientSoundLevel = IsMuted ? 0f : GetAmbientVolume(),
                ambientVolumeTarget = GetAmbientVolume(),
                isMuted = IsMuted,
                lightingIntensity = GetLightingIntensity(),
                lightingTarget = LightingTarget,
                lightingOverridden = LightingOverridden,
                volumeOverridden = VolumeOverridden
            };
            return true;
        }

        public void SetEnvironmentComplexity(int level)
        {
            if (!IsReady || level < 0 || level > 2) return;
            Complexity = (EnvironmentComplexity)level;
            ApplyPreset();
        }

        void ApplyPreset()
        {
            var preset = Complexity == EnvironmentComplexity.Low ? low :
                Complexity == EnvironmentComplexity.High ? high : medium;
            if (!LightingOverridden) lighting.SetLightingIntensity(preset.lighting);
            if (!VolumeOverridden) ambience.SetAmbientVolume(preset.volume);
        }

        public void SetLightingIntensity(float value)
        {
            if (!IsReady || float.IsNaN(value) || float.IsInfinity(value)) return;
            LightingOverridden = true;
            lighting.SetLightingIntensity(value);
        }

        public void SetAmbientVolume(float value)
        {
            if (!IsReady || float.IsNaN(value) || float.IsInfinity(value)) return;
            VolumeOverridden = true;
            ambience.SetAmbientVolume(value);
        }

        public void SetMuted(bool muted)
        {
            if (ambience) ambience.SetMuted(muted);
        }

        public void ClearOverrides()
        {
            LightingOverridden = VolumeOverridden = false;
            if (IsReady) ApplyPreset();
        }

        public void ResetEnvironment()
        {
            Complexity = EnvironmentComplexity.Medium;
            SetMuted(false);
            ClearOverrides();
        }

#if UNITY_EDITOR
        void Update()
        {
            var k = Keyboard.current;
            if (k == null) return;
            if (k.f1Key.wasPressedThisFrame) SetEnvironmentComplexity(0);
            if (k.f2Key.wasPressedThisFrame) SetEnvironmentComplexity(1);
            if (k.f3Key.wasPressedThisFrame) SetEnvironmentComplexity(2);
            if (k.f4Key.wasPressedThisFrame) ClearOverrides();
            if (k.f5Key.wasPressedThisFrame) ResetEnvironment();
        }
#endif
    }
}
