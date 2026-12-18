#if UNITY_EDITOR
using System.Collections;
using UnityEngine;
using Group7.Environment;

public sealed class CampusAudioCheck : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Run()
    {
        const string flag = "Temp/RunCampusAudioCheck";
        if (!System.IO.File.Exists(flag) ||
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "MainEnvironment") return;
        System.IO.File.Delete(flag);
        var c = FindObjectOfType<CampusAmbience>();
        if (!c || !c.enabled) { Debug.LogError("[AudioTest] Missing controller"); return; }
        c.gameObject.AddComponent<CampusAudioCheck>();
    }

    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(2);
        var c = GetComponent<CampusAmbience>();
        var sources = GetComponents<AudioSource>();
        bool ok = sources.Length == 4 && FindObjectOfType<AudioListener>() != null;
        int playing = 0;
        foreach (var s in sources)
        {
            ok &= s.loop && s.clip && s.clip.length > 19;
            if (s.isPlaying) playing++;
        }
        var names = new[] { "Cafeteria", "Classroom_A", "Classroom_B", "Library" };
        int[] expected = {1,2,2,3};
        var hall = Vector3.zero;
        c.Mix(hall, 2);
        ok &= sources[0].volume == .5f;
        for (int i = 0; i < names.Length; i++)
        {
            var p = GameObject.Find("Destination_" + names[i]).GetComponent<BoxCollider>().bounds.center;
            var active = sources[expected[i]];
            c.Mix(p, .1f);
            ok &= active.volume > 0 && active.volume < .5f && sources[0].volume > 0;
            c.Mix(p, 2);
            ok &= active.volume == .5f && sources[0].volume == 0;
            c.Mix(hall, 2);
        }
        c.SetAmbientVolume(2);
        c.SetAmbientVolume(float.NaN);
        ok &= c.GetAmbientVolume() == 1;
        c.SetMuted(true);
        c.Mix(hall, 2);
        ok &= sources[0].volume == 0;
        c.SetMuted(false);
        c.Mix(hall, 2);
        ok &= sources[0].volume == 1;
        c.ResetAudio();
        c.Mix(hall, 2);
        ok &= sources[0].volume == .5f && !c.IsMuted;
        Debug.Log($"[AudioTest] pass={ok} playing={playing}/4");
        Destroy(this);
    }
}
#endif
