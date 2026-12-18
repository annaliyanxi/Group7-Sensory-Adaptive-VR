#if UNITY_EDITOR
using System.Collections;
using Group7.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class CampusLightCheck : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void StartCheck()
    {
        const string flag = "Temp/RunCampusLightCheck";
        if (SceneManager.GetActiveScene().path != "Assets/Scenes/MainEnvironment.unity" ||
            !System.IO.File.Exists(flag)) return;
        System.IO.File.Delete(flag);
        var control = FindObjectOfType<CampusLighting>();
        if (!control) { Debug.LogError("[Lighting] Missing controller"); return; }
        control.gameObject.AddComponent<CampusLightCheck>();
    }

    IEnumerator Start()
    {
        var c = GetComponent<CampusLighting>();
        var lightSource = GetComponent<Light>();
        float normal = lightSource.intensity;
        Color sky = RenderSettings.ambientSkyColor;
        float maxStep = 0f;
        c.SetLightingIntensity(-1);
        c.SetLightingIntensity(float.NaN);
        bool ok = c.TargetIntensity == 0;
        bool clamped = ok;
        float previous = 1;
        float end = Time.realtimeSinceStartup + 12;
        int frames = 0;
        while (c.GetLightingIntensity()>0 && Time.realtimeSinceStartup<end)
        {
            yield return null;
            float current = c.GetLightingIntensity();
            maxStep = Mathf.Max(maxStep, Mathf.Abs(current-previous));
            ok &= current<=previous && previous-current<.1f;
            previous=current;
            frames++;
        }
        bool smooth = ok;
        float soft = lightSource.intensity;
        var softSky = RenderSettings.ambientSkyColor;
        bool dimmed = softSky.r < sky.r;
        ok &= frames>1 && previous==0 && soft>0 && soft<normal && RenderSettings.ambientSkyColor.r<sky.r;
        bool softOK = ok;
        c.SetLightingIntensity(2);
        ok &= c.TargetIntensity==1;
        c.SetLightingIntensity(.5f);
        yield return new WaitForSecondsRealtime(.35f);
        ok &= c.GetLightingIntensity()>0 && c.GetLightingIntensity()<=.5f;
        float mid = c.GetLightingIntensity();
        c.ResetLighting();
        while (c.GetLightingIntensity()<1 && Time.realtimeSinceStartup<end) yield return null;
        ok &= c.GetLightingIntensity()==1 && Mathf.Approximately(lightSource.intensity,normal)
            && RenderSettings.ambientSkyColor==sky;
        Debug.Log($"[LightDetails] clamped={clamped} smooth={smooth} maxStep={maxStep:F5} dimmed={dimmed} softOK={softOK} mid={mid:F3} levels={previous}/{c.GetLightingIntensity()} sky={sky:F5} softSky={softSky:F5} resetSky={RenderSettings.ambientSkyColor:F5}");
        Debug.Log($"[Lighting] pass={ok} normal={normal:F3} soft={soft:F3} reset={lightSource.intensity:F3} frames={frames}");
    }
}
#endif
