using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

namespace Group7.Environment
{
    [DisallowMultipleComponent]
    public sealed class CampusAmbience : MonoBehaviour
    {
        [Tooltip("Cafeteria, Classroom A, Classroom B, Library")]
        [SerializeField] BoxCollider[] zones;
        [Tooltip("Corridor, Cafeteria, Classroom, Library")]
        [SerializeField] AudioClip[] tracks;
        [Min(.1f)] [SerializeField] float fadeSeconds = 1.5f;
        const float DefaultVolume = .5f;
        float volume = DefaultVolume;
        AudioListener listener;
        readonly AudioSource[] sources = new AudioSource[4];
        public bool IsMuted { get; private set; }
        public int ActiveTrack { get; private set; }

        public float GetAmbientVolume() => volume;
        public void SetAmbientVolume(float value)
        {
            if (!float.IsNaN(value) && !float.IsInfinity(value)) volume = Mathf.Clamp01(value);
        }
        public void SetMuted(bool muted) => IsMuted = muted;
        public void ResetAudio()
        {
            volume = DefaultVolume;
            IsMuted = false;
        }

        void Awake()
        {
            if (zones == null || tracks == null || zones.Length != 4 || tracks.Length != 4 ||
                System.Array.Exists(zones, z => !z) || System.Array.Exists(tracks, t => !t))
            {
                Debug.LogError("Campus Ambience requires four zones and four clips.", this);
                enabled = false;
                return;
            }
            for (int i = 0; i < sources.Length; i++)
            {
                var source = sources[i] = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.spatialBlend = 0;
                source.volume = 0;
                source.clip = tracks[i];
            }
        }

        void OnEnable()
        {
            foreach (var source in sources) if (source) source.Play();
        }

        void OnDisable()
        {
            foreach (var source in sources)
                if (source) { source.Stop(); source.volume = 0; }
        }

        public int TrackAt(Vector3 point)
        {
            for (int i = 0; i < zones.Length; i++)
                if (zones[i] && zones[i].bounds.Contains(point))
                    return i == 0 ? 1 : i == 3 ? 3 : 2;
            return 0;
        }

        void Update()
        {
#if UNITY_EDITOR
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.f9Key.wasPressedThisFrame) SetAmbientVolume(volume - .1f);
                if (k.f10Key.wasPressedThisFrame) SetAmbientVolume(volume + .1f);
                if (k.f11Key.wasPressedThisFrame) SetMuted(!IsMuted);
                if (k.f12Key.wasPressedThisFrame) ResetAudio();
            }
#endif
            if (!listener || !listener.isActiveAndEnabled) listener = FindObjectOfType<AudioListener>();
            if (listener) Mix(listener.transform.position, Time.unscaledDeltaTime);
        }

        internal void Mix(Vector3 position, float delta)
        {
            ActiveTrack = TrackAt(position);
            float step = Mathf.Clamp01(delta / Mathf.Max(.1f, fadeSeconds));
            for (int i = 0; i < sources.Length; i++)
            {
                float target = !IsMuted && i == ActiveTrack ? volume : 0;
                sources[i].volume = Mathf.MoveTowards(sources[i].volume, target, step);
            }
        }
    }
}
