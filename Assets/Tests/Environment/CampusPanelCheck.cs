#if UNITY_EDITOR
using System.Collections;
using Group7.Environment;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

public sealed class CampusPanelCheck : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Run()
    {
        const string flag = "Temp/RunCampusPanelCheck";
        if (!System.IO.File.Exists(flag) ||
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "MainEnvironment") return;
        System.IO.File.Delete(flag);
        var c = FindObjectOfType<CampusConfiguration>();
        if (!c) { Debug.LogError("[PanelTest] Missing configuration"); return; }
        c.gameObject.AddComponent<CampusPanelCheck>();
    }

    IEnumerator Start()
    {
        yield return null;
        var c = GetComponent<CampusConfiguration>();
        var panel = transform.Find("Campus Controls");
        if (!panel || !EventSystem.current) { Debug.LogError("[PanelTest] Missing panel or EventSystem"); yield break; }
        bool ok = panel.GetComponent<Canvas>().renderMode == RenderMode.WorldSpace &&
            panel.GetComponent<TrackedDeviceGraphicRaycaster>() && panel.GetComponent<GraphicRaycaster>() &&
            EventSystem.current.GetComponent<XRUIInputModule>() && panel.GetComponentsInChildren<Button>().Length == 10 &&
            Vector3.Dot(panel.forward, panel.position - Camera.main.transform.position) > 0;
        void Click(string name)
        {
            var target = panel.Find(name);
            ok &= target && ExecuteEvents.Execute(target.gameObject,
                new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
        }
        Click("Low");
        ok &= c.LightingTarget == .2f && c.GetAmbientVolume() == .2f;
        Click("Lighting up");
        Click("Lighting up");
        Click("Ambience down");
        ok &= Mathf.Approximately(c.LightingTarget, .4f) && Mathf.Approximately(c.GetAmbientVolume(), .1f);
        Click("Lighting down");
        Click("Ambience up");
        Click("Mute");
        Click("High");
        ok &= c.IsMuted && Mathf.Approximately(c.LightingTarget,.3f) && Mathf.Approximately(c.GetAmbientVolume(),.2f);
        Click("Use preset");
        ok &= c.IsMuted && c.LightingTarget == 1 && c.GetAmbientVolume() == .75f;
        Click("Medium");
        ok &= c.IsMuted && c.GetAmbientVolume() == .5f;
        Click("Low");
        Click("Reset");
        ok &= !c.IsMuted && c.GetEnvironmentComplexity() == 1 && c.GetAmbientVolume() == .5f;
        Debug.Log($"[PanelTest] pass={ok}");
        // Leave the Editor ready for a manual click after the automated demo.
        GetComponent<CampusControlPanel>().SetPointerMode(true);
        Destroy(this);
    }
}
#endif
