namespace Group7.Environment
{
    // Member 1 sample only. Mapping to the shared navigation record belongs to the consumer.
    [System.Serializable]
    public struct CampusEnvironmentState
    {
        public int environmentComplexity;
        // Normalized target after mute, independent of zone crossfades and system gain.
        public float ambientSoundLevel;
        public float ambientVolumeTarget;
        public bool isMuted;
        public float lightingIntensity;
        public float lightingTarget;
        public bool lightingOverridden;
        public bool volumeOverridden;
    }
}
