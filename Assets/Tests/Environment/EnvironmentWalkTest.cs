#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;

// Editor-only fixture. A one-shot flag in ignored Temp opts in to synthetic input.
public sealed class EnvironmentWalkTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Setup()
    {
        if (SceneManager.GetActiveScene().path != "Assets/Scenes/EnvironmentTest.unity") return;
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Collision test wall";
        wall.transform.position = new Vector3(0, 1.2f, 2.1f);
        wall.transform.localScale = new Vector3(3, 2.4f, 0.2f);
        var material = wall.GetComponent<Renderer>().material;
        material.color = new Color(.18f, .48f, .47f);
        wall.AddComponent<EnvironmentWalkTest>();
    }

    Keyboard input;
    IEnumerator Start()
    {
        const string flag = "Temp/RunEnvironmentWalkTest";
        if (!System.IO.File.Exists(flag)) yield break;
        System.IO.File.Delete(flag);
        yield return new WaitForSecondsRealtime(1.5f);
        var rig = GameObject.Find("XR Origin (XR Rig)");
        if (!rig || !rig.TryGetComponent<CharacterController>(out var cc) || !cc.enabled)
        {
            Debug.LogError("[WalkTest] Active CharacterController required.");
            yield break;
        }
        input = InputSystem.AddDevice<Keyboard>();
        var start = rig.transform.position;
        yield return Hold(0.25f, Key.LeftShift);
        yield return Hold(1.8f, Key.LeftShift, Key.W);
        float first = cc.bounds.max.z;
        yield return Hold(.6f, Key.LeftShift, Key.W);
        float last = cc.bounds.max.z;
        var end = rig.transform.position;
        yield return Hold(.45f, Key.LeftShift, Key.S);
        yield return Hold(.2f, Key.LeftShift);
        yield return Hold(.15f);
        float retreat = end.z - rig.transform.position.z;
        Release();
        float stopped = rig.transform.position.z;
        yield return new WaitForSecondsRealtime(1);
        float drift = Vector3.Distance(rig.transform.position, new Vector3(start.x, start.y, stopped));
        bool pass = drift < .05f && retreat < 1.8f && end.z-start.z > 1 && Mathf.Abs(first-2)<.12f &&
            Mathf.Abs(last-first)<.03f && last<2.06f && retreat>.3f && Mathf.Abs(end.y-start.y)<.15f;
        Debug.Log($"[WalkTest] pass={pass} start={start:F3} end={end:F3} wall=2 first={first:F3} last={last:F3} retreat={retreat:F3} drift={drift:F3}");
    }

    IEnumerator Hold(float seconds, params Key[] keys)
    {
        float until = Time.realtimeSinceStartup + seconds;
        do {
            InputSystem.QueueStateEvent(input, new KeyboardState(keys));
            yield return null;
        } while (Time.realtimeSinceStartup < until);
    }

    void OnDisable() => Release();
    void Release()
    {
        if (input != null && input.added) InputSystem.RemoveDevice(input);
        input = null;
    }
}
#endif
