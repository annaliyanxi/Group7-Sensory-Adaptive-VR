using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public static partial class ReadingRoom
{
    const string Cafe = "Assets/Cafeteria";
    // Lathe a horizontal disc or tapered shade. Use separate cap normals.
    static void Round(Material m,float x,float y,float z,float low,float high,float height)
    {
        if(!faces.TryGetValue(m,out var tri)) faces[m]=tri=new List<int>();
        var center=new Vector3(x,y,z);
        var up=Vector3.up*height*.5f;
        int start=vertices.Count;
        vertices.Add(center-up); normals.Add(Vector3.down);
        vertices.Add(center+up); normals.Add(Vector3.up);
        for(int i=0;i<=40;i++)
        {
            float a=i*Mathf.PI/20;
            var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
            var n=(radial*height+Vector3.up*(low-high)).normalized;
            var bottom=center-up+low*radial;
            var top=center+up+high*radial;
            int k=vertices.Count;
            vertices.Add(bottom); normals.Add(n);
            vertices.Add(top); normals.Add(n);
            vertices.Add(bottom); normals.Add(Vector3.down);
            vertices.Add(top); normals.Add(Vector3.up);
            if(i>0) tri.AddRange(new[]{k-4,k-3,k,k,k-3,k+1,start,k-2,k+2,start+1,k+3,k-1});
        }
    }

    [MenuItem("Group 7/Furnish Cafeteria")]
    static void FurnishCafe()
    {
        var scene=SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/MainEnvironment.unity" || scene.isDirty ||
           EditorApplication.isPlayingOrWillChangePlaymode || AssetDatabase.IsValidFolder(Cafe))
        {
            Debug.LogWarning("Open a clean MainEnvironment with no previous cafe output.");
            return;
        }
        var room=GameObject.Find("Cafeteria");
        var source=GameObject.Find("Library/Reading room/Moss side chair");
        if(!room || !source || room.transform.Find("Dining hall")) return;
        Material Load(string id) => AssetDatabase.LoadAssetAtPath<Material>(Path+"/"+id+".mat");
        oak=Load("Ash"); walnut=Load("Walnut"); steel=Load("Graphite");
        sage=Load("Moss"); rust=Load("Sienna");
        bulb=AssetDatabase.LoadAssetAtPath<Material>("Assets/CampusFinishes/Warm white.mat");
        var cream=AssetDatabase.LoadAssetAtPath<Material>("Assets/CampusFinishes/Limestone.mat");
        AssetDatabase.CreateFolder("Assets","Cafeteria");
        root=new GameObject("Dining hall").transform;
        root.SetParent(room.transform);
        faces.Clear();
        Round(steel,0,.025f,0,.38f,.34f,.05f);
        Round(steel,0,.37f,0,.086f,.058f,.65f);
        Round(walnut,0,.695f,0,.52f,.62f,.055f);
        Round(oak,0,.742f,0,.63f,.625f,.054f);
        var table=Bake("Bistro table",Cafe);
        foreach(int side in new[]{-1,1})
        foreach(float z in new[]{-4.25f,-7.55f})
        {
            float x=-8+3.4f*side;
            Place(table,x,z,0,new Vector3(1.24f,.77f,1.24f));
            for(int i=0;i<4;i++)
            {
                var dir=Quaternion.Euler(0,90*i,0)*Vector3.forward;
                var chair=Object.Instantiate(source,new Vector3(x,0,z)+dir*.99f,
                    Quaternion.LookRotation(-dir),root);
                chair.name="Dining chair";
                var renderer=chair.GetComponent<Renderer>();
                var mats=renderer.sharedMaterials;
                if(i%2==0) for(int j=0;j<mats.Length;j++) if(mats[j]==sage) mats[j]=rust;
                renderer.sharedMaterials=mats;
            }
        }
        faces.Clear();
        Part(steel,0,.09f,0,5.85f,.18f,.79f);
        Part(walnut,0,.54f,0,6,.89f,.86f,.022f);
        for(int i=-32;i<=32;i++)
            Part(oak,i*.09f,.54f,.452f,.058f,.83f,.062f,.009f);
        Part(cream,0,1.01f,0,6.18f,.11f,1.06f,.045f);
        Part(bulb,0,.946f,.49f,5.94f,.016f,.02f);
        // Espresso machine and drip tray
        Part(steel,-1.65f,1.11f,0,1.12f,.09f,.6f,.025f);
        Part(sage,-1.65f,1.35f,-.16f,1.1f,.51f,.29f,.04f);
        Part(sage,-1.65f,1.59f,0,1.16f,.22f,.62f,.055f);
        for(int i=-1;i<=1;i++)
        {
            float x=-1.65f+i*.32f;
            Round(steel,x,1.44f,.14f,.062f,.09f,.09f);
            Round(cream,x,1.218f,.14f,.055f,.073f,.125f);
            Round(walnut,x,1.282f,.14f,.06f,.06f,.005f);
            Part(bulb,x,1.6f,.312f,.082f,.023f,.008f);
        }
        for(int i=0;i<3;i++)
        for(int j=0;j<5-i;j++)
            Round(cream,.82f+i*.45f,1.086f+j*.025f,.05f,.12f,.154f,.032f);
        Part(steel,2.4f,1.18f,0,.1f,.23f,.09f);
        Part(steel,2.4f,1.36f,0,.44f,.29f,.05f,.018f,14);
        var counter=Bake("Coffee counter",Cafe);
        Place(counter,-8,-9.62f,0,new Vector3(6.18f,1.07f,1.06f));
        faces.Clear();
        foreach(int i in new[]{-2,-1,0,1,2})
        {
            float x=i*1.23f;
            Round(steel,x,2.98f,0,.012f,.012f,1.2f);
            Round(i%2==0?sage:rust,x,2.35f,0,.32f,.105f,.25f);
            Round(bulb,x,2.222f,0,.303f,.303f,.014f);
            Round(steel,x,2.52f,0,.055f,.055f,.11f);
        }
        var lamps=Bake("Pendant row",Cafe);
        var lights=new GameObject(lamps.name);
        lights.transform.SetParent(root);
        lights.transform.position=new Vector3(-8,0,-9.62f);
        lights.AddComponent<MeshFilter>().sharedMesh=lamps;
        lights.AddComponent<MeshRenderer>().sharedMaterials=new List<Material>(faces.Keys).ToArray();
        faces.Clear();
        Physics.SyncTransforms();
        bool Clear(float x) => !Physics.CapsuleCast(new Vector3(x,.35f,0),new Vector3(x,1.65f,0),
            .3f,Vector3.back,8.65f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        Debug.Log("[Cafe] objects="+root.childCount+" lanes="+Clear(-8.65f)+","+Clear(-8)+","+Clear(-7.35f));
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        var v=SceneView.lastActiveSceneView;
        if(v) {v.orthographic=false; v.LookAtDirect(new Vector3(-8,1.22f,-6.4f),Quaternion.Euler(6,180,0),2.15f);}
    }
}
