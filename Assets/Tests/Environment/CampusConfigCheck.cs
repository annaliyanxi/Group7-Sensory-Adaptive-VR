#if UNITY_EDITOR
using System.Collections;
using Group7.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class CampusConfigCheck : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Run()
    {
        const string flag = "Temp/RunCampusConfigCheck";
        if (!System.IO.File.Exists(flag) || SceneManager.GetActiveScene().name != "MainEnvironment") return;
        System.IO.File.Delete(flag);
        var c = FindObjectOfType<CampusConfiguration>();
        if (!c) { Debug.LogError("[ConfigTest] Missing controller"); return; }
        c.gameObject.AddComponent<CampusConfigCheck>();
    }

    IEnumerator Start()
    {
        yield return null;
        var c = GetComponent<CampusConfiguration>();
        var lightControl = FindObjectOfType<CampusLighting>();
        bool ok = c.IsReady && c.GetEnvironmentComplexity() == 1 && c.GetAmbientVolume() == .5f;
        c.SetEnvironmentComplexity(0);
        ok &= lightControl.TargetIntensity == .2f && c.GetAmbientVolume() == .2f;
        c.SetAmbientVolume(float.NaN);
        c.SetLightingIntensity(float.PositiveInfinity);
        ok &= !c.VolumeOverridden && !c.LightingOverridden;
        c.SetAmbientVolume(.1f);
        c.SetMuted(true);
        c.SetEnvironmentComplexity(2);
        ok &= c.IsMuted && c.GetAmbientVolume() == .1f && lightControl.TargetIntensity == 1;
        c.SetLightingIntensity(-1);
        c.SetEnvironmentComplexity(1);
        ok &= lightControl.TargetIntensity == 0 && c.GetAmbientVolume() == .1f;
        c.SetEnvironmentComplexity(2);
        c.SetEnvironmentComplexity(3);
        c.SetEnvironmentComplexity(-1);
        c.ClearOverrides();
        ok &= c.GetEnvironmentComplexity() == 2 && c.GetAmbientVolume() == .75f && c.IsMuted;
        c.SetAmbientVolume(5);
        ok &= c.GetAmbientVolume() == 1;
        c.ResetEnvironment();
        ok &= !c.IsMuted && !c.VolumeOverridden && !c.LightingOverridden &&
              c.GetEnvironmentComplexity() == 1 && c.GetAmbientVolume() == .5f && lightControl.TargetIntensity == 1;
        var empty = new GameObject("Unwired test").AddComponent<CampusConfiguration>();
        empty.SetEnvironmentComplexity(2);
        empty.ResetEnvironment();
        ok &= !empty.IsReady && empty.GetEnvironmentComplexity() == 1;
        Destroy(empty.gameObject);
        Debug.Log($"[ConfigTest] pass={ok}");
        Destroy(this);
    }
}
#endif
