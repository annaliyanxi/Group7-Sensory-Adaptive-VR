#if UNITY_EDITOR
using System.Collections;
using Group7.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class CampusStateCheck : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Run()
    {
        const string flag = "Temp/RunCampusStateCheck";
        if (!System.IO.File.Exists(flag) || SceneManager.GetActiveScene().name != "MainEnvironment") return;
        System.IO.File.Delete(flag);
        var c = FindObjectOfType<CampusConfiguration>();
        if (!c) { Debug.LogError("[StateTest] Missing configuration"); return; }
        c.gameObject.AddComponent<CampusStateCheck>();
    }

    IEnumerator Start()
    {
        yield return null;
        var c = GetComponent<CampusConfiguration>();
        bool ok = c.TryGetEnvironmentState(out var initial) && initial.environmentComplexity == 1;
        c.SetAmbientVolume(.15f);
        c.SetLightingIntensity(.3f);
        c.SetMuted(true);
        c.SetEnvironmentComplexity(2);
        ok &= c.TryGetEnvironmentState(out var muted);
        var json = JsonUtility.ToJson(muted);
        var copy = JsonUtility.FromJson<CampusEnvironmentState>(json);
        ok &= copy.environmentComplexity == 2 && copy.isMuted && copy.ambientSoundLevel == 0 &&
              copy.ambientVolumeTarget == .15f && copy.lightingTarget == .3f &&
              copy.lightingIntensity == c.GetLightingIntensity() && copy.lightingOverridden && copy.volumeOverridden;
        c.SetMuted(false);
        ok &= c.TryGetEnvironmentState(out var restored) && restored.ambientSoundLevel == .15f &&
              !restored.isMuted && muted.isMuted;
        c.ResetEnvironment();
        ok &= c.TryGetEnvironmentState(out var reset) && !reset.volumeOverridden && !reset.lightingOverridden &&
              reset.environmentComplexity == initial.environmentComplexity &&
              reset.ambientSoundLevel == initial.ambientSoundLevel && reset.lightingTarget == initial.lightingTarget;
        var empty = new GameObject("Missing references").AddComponent<CampusConfiguration>();
        ok &= !empty.TryGetEnvironmentState(out _);
        Destroy(empty.gameObject);
        Debug.Log($"[StateTest] pass={ok} sample={json}");
        Destroy(this);
    }
}
#endif
