using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class CampusLayout
{
    const string ScenePath = "Assets/Scenes/MainEnvironment.unity";
    const string Folder = "Assets/CampusFinishes";
    static Transform group;

    static Material Finish(string name, string hex, bool glow = false)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        ColorUtility.TryParseHtmlString("#" + hex, out var color);
        m.color = color;
        m.SetFloat("_Smoothness", .23f);
        if (glow)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * 1.25f);
        }
        AssetDatabase.CreateAsset(m, Folder + "/" + name + ".mat");
        return m;
    }

    static void Group(string name) => group = new GameObject(name).transform;

    static GameObject Box(string name, Material mat, float x,float y,float z,
        float w,float h,float d,bool solid = true)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name = name;
        o.transform.SetParent(group);
        o.transform.position = new Vector3(x,y,z);
        o.transform.localScale = new Vector3(w,h,d);
        o.GetComponent<Renderer>().sharedMaterial = mat;
        if (!solid) Object.DestroyImmediate(o.GetComponent<Collider>());
        return o;
    }

    [MenuItem("Group 7/Create Campus")]
    public static void Create()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || File.Exists(ScenePath)
            || Directory.Exists(Folder) || SceneManager.sceneCount != 1
            || SceneManager.GetActiveScene().isDirty)
        {
            Debug.LogWarning("Campus creation requires a clean scene and unused output paths.");
            return;
        }
        if (!AssetDatabase.CopyAsset("Assets/Scenes/EnvironmentTest.unity", ScenePath)) return;
        var scene = EditorSceneManager.OpenScene(ScenePath);
        AssetDatabase.CreateFolder("Assets","CampusFinishes");
        var plaster = Finish("Limestone","F2E9D8");
        var floor = Finish("Terrazzo","D4D0C6");
        var oak = Finish("Honey oak","C08957");
        var caramel = Finish("Chestnut","865336");
        var metal = Finish("Bronze","35454A");
        var teal = Finish("Juniper","34726D");
        var clay = Finish("Clay","B86042");
        var sky = Finish("Frosted daylight","A4CFDE",true);
        var led = Finish("Warm white","FFF0C8",true);
        var plane = GameObject.Find("Plane");
        plane.name = "Campus floor - Teleport";
        plane.transform.localScale = new Vector3(2.8f,1,2.4f);
        plane.GetComponent<Renderer>().sharedMaterial = floor;
        var spawn = new GameObject("Entrance - Spawn").transform;
        spawn.position = new Vector3(0,0,-10);
        GameObject.Find("XR Origin (XR Rig)").transform.position = spawn.position;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.87f,.88f,.9f);
        var sun = GameObject.Find("Directional Light").GetComponent<Light>();
        sun.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(48,-35,0);
        Group("Envelope");
        foreach(int side in new[]{-1,1})
        {
            Box("End wall",plaster,0,1.8f,side*12,28,3.6f,.18f);
            Box("Window",sky,0,1.95f,side*11.89f,4,2.8f,.04f,false);
            for(int i=-2;i<=2;i++)
                Box("Mullion",metal,i,1.95f,side*11.85f,.055f,2.84f,.07f,false);
            Box("Facade",plaster,14*side,1.8f,0,.18f,3.6f,24);
            for(int i=-5;i<=5;i++)
            {
                Box("Window",sky,13.89f*side,1.95f,2*i,.035f,2.6f,1.94f,false);
                Box("Mullion",metal,13.84f*side,1.95f,2*i+1,.09f,2.66f,.06f,false);
            }
            Box("Oak ceiling",oak,side*8,3.66f,0,12,.12f,24);
            Box("Light track",led,side*1.8f,3.52f,0,.07f,.05f,24,false);
            Box("Floor inlay",metal,side*1.73f,.002f,0,.025f,.003f,23.8f,false);
        }
        Box("Skylight",sky,0,3.7f,0,4,.07f,24,false).GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        for(int z=-12;z<=12;z+=2)
            Box("Skylight beam",oak,0,3.52f,z,4.2f,.16f,.13f);
        foreach(int x in new[]{-1,1})
        foreach(int z in new[]{-1,1})
        {
            string id = z>0 ? (x<0?"Library":"Classroom_A") : (x<0?"Cafeteria":"Classroom_B");
            Group(id);
            var accent = x*z>0 ? clay : teal;
            Box("Partition",plaster,2*x,1.8f,7*z,.18f,3.6f,10);
            Box("Dado",accent,1.89f*x,.49f,7*z,.06f,.98f,10,false);
            Box("Oak cap",oak,1.84f*x,1,7*z,.14f,.055f,10,false);
            for(int i=0;i<9;i++)
                Box("Oak screen",i%3==0?caramel:oak,1.85f*x,2.27f,z*(2.14f+i*.16f),.14f,2.48f,.085f,false);
            Box("Return",plaster,x*4.4f,1.8f,z*2,4.8f,3.6f,.18f);
            Box("Return",plaster,x*11.6f,1.8f,z*2,4.8f,3.6f,.18f);
            Box("Lintel",accent,x*8,3.12f,z*2,2.4f,.96f,.18f);
            foreach(int j in new[]{-1,1})
                Box("Oak jamb",oak,x*8+j*1.2f,1.32f,z*2,.14f,2.64f,.4f);
            Box("Oak header",oak,x*8,2.65f,z*2,2.54f,.14f,.4f);
            Box("Feature wall",accent,x*8,1.65f,z*11.87f,8,3.3f,.08f);
            Box("Pendant",led,x*8,3.31f,z*7,5,.055f,.16f,false);
            var zone = new GameObject("Destination_" + id).AddComponent<BoxCollider>();
            zone.transform.SetParent(group);
            zone.transform.position = new Vector3(x*8,1,z*6);
            zone.size = new Vector3(8,2,7);
            zone.isTrigger = true;
            var anchor = new GameObject("SignAnchor").transform;
            anchor.SetParent(group);
            anchor.position = new Vector3(8*x,3.1f,1.88f*z);
            anchor.forward = Vector3.back*z;
        }
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Physics.SyncTransforms();
        int routes = 0;
        foreach (int x in new[]{-8,8})
        foreach (int z in new[]{-6,6})
        {
            var a = Vector3.up;
            var b = a + Vector3.right*x;
            if (Clear(a+spawn.position,a) && Clear(a,b) && Clear(b,b+Vector3.forward*z)) routes++;
        }
        Debug.Log("[Campus] Clear routes " + routes + "/4");
        var view = SceneView.lastActiveSceneView;
        if(view) { view.orthographic = false; view.LookAtDirect(new Vector3(0,1.55f,-4),Quaternion.identity,2.5f); }
    }

    static bool Clear(Vector3 a, Vector3 b) =>
        !Physics.CapsuleCast(a-Vector3.up*.65f,a+Vector3.up*.65f,.25f,(b-a).normalized,
            (b-a).magnitude,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
}
