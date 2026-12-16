using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.IO;
using System.Collections.Generic;

public static class CampusSurfaces
{
    const string Dir="Assets/SurfaceStudy";
    const int N=2048;
    static Texture2D Write(string name, int size, Color32[] pixels)
    {
        var t=new Texture2D(size,size,TextureFormat.RGBA32,false);
        t.SetPixels32(pixels);
        t.Apply();
        string path=Dir+"/"+name+".png";
        File.WriteAllBytes(path,t.EncodeToPNG());
        Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.anisoLevel=4;
        importer.mipmapEnabled=true;
        importer.textureCompression=TextureImporterCompression.CompressedHQ;
        importer.wrapMode=TextureWrapMode.Repeat;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Texture2D Grain()
    {
        const int n=512;
        var pixels=new Color32[n*n];
        for(int j=0;j<n;j++)
        for(int i=0;i<n;i++)
        {
            float u=i/(float)n,v=j/(float)n;
            float k=Mathf.Sin(u*6.283185f);
            float w=v+.008f*k*Mathf.Sin(v*18.84956f)+.004f*Mathf.Sin(12.56637f*u+v*25.13274f);
            float ring=Mathf.Sin(6.283185f*(w*58+.22f*Mathf.Sin(w*106.81415f)+k*.24f));
            float grain=Mathf.PerlinNoise(2.1f*u+3,76*w+10);
            float fade=Mathf.Sin(u*Mathf.PI)*Mathf.Sin(v*Mathf.PI);
            float bright=.88f+.033f*ring+.017f*Mathf.Sin(6.283185f*w*9)+.015f*Mathf.Sin(w*1357.168f+2*k)
                +fade*.21f*(grain-.5f);
            pixels[j*n+i]=new Color(bright*1.04f,bright,bright*.94f);
        }
        return Write("Ash grain",n,pixels);
    }

    static Texture2D Frost()
    {
        const int n=256;
        var pixels=new Color32[n*n];
        for(int j=0;j<n;j++)
        for(int i=0;i<n;i++)
        {
            float v=j/(float)n,u=i/(float)n;
            float border=Mathf.Min(Mathf.Min(u,1-u),Mathf.Min(v,1-v));
            var c=Color.Lerp(new Color(.50f,.66f,.64f),new Color(.93f,.95f,.92f),Mathf.SmoothStep(0,1,v*2));
            c=Color.Lerp(c,new Color(.55f,.76f,.92f),Mathf.SmoothStep(0,1,(v-.46f)*2));
            c*=.84f+.16f*Mathf.Clamp01(border*12);
            pixels[j*n+i]=c;
        }
        return Write("Diffuse glazing",n,pixels);
    }

    // Project each connected surface as one piece to keep bevel UVs continuous.
    internal static void Map(Mesh m)
    {
        var points=m.vertices;
        var index=m.triangles;
        int[] parent=new int[points.Length];
        for(int i=0;i<parent.Length;i++) parent[i]=i;
        int Root(int id)
        {
            while(parent[id]!=id) { parent[id]=parent[parent[id]]; id=parent[id]; }
            return id;
        }
        for(int i=0;i<index.Length;i+=3)
        {
            int head=Root(index[i]);
            parent[Root(index[i+1])]=head;
            parent[Root(index[i+2])]=head;
        }
        var bounds=new Dictionary<int,Bounds>();
        for(int i=0;i<points.Length;i++)
        {
            int id=Root(i);
            if(!bounds.TryGetValue(id,out var box)) box=new Bounds(points[i],Vector3.zero);
            box.Encapsulate(points[i]); bounds[id]=box;
        }
        var uv=new Vector2[points.Length];
        for(int i=0;i<uv.Length;i++)
        {
            var size=bounds[Root(i)].size;
            int small=size.x<=size.y && size.x<=size.z?0:size.y<=size.z?1:2;
            int a=(small+1)%3,b=(small+2)%3;
            if(size[a]<size[b]) (a,b)=(b,a);
            uv[i]=new Vector2(points[i][a]*.64f,points[i][b]*1.45f);
        }
        m.uv=uv;
        EditorUtility.SetDirty(m);
    }

    static Texture2D Floor(GameObject plane)
    {
        var mesh=plane.GetComponent<MeshFilter>().sharedMesh;
        var pos=mesh.vertices; var uv=mesh.uv;
        Vector2 Project(Vector3 point)
        {
            var p=plane.transform.InverseTransformPoint(point);
            var origin=pos[0]; var result=uv[0];
            for(int i=1;i<pos.Length;i++)
            {
                var diff=pos[i]-origin;
                if(Mathf.Abs(diff.x)>.1f && Mathf.Abs(diff.z)<.001f) {
                    result+=(uv[i]-uv[0])*((p.x-origin.x)/diff.x); break;
                }
            }
            for(int i=1;i<pos.Length;i++)
            {
                var diff=pos[i]-origin;
                if(Mathf.Abs(diff.z)>.1f && Mathf.Abs(diff.x)<.001f) {
                    result+=(uv[i]-uv[0])*((p.z-origin.z)/diff.z); break;
                }
            }
            return result*N;
        }
        var dimensions=plane.GetComponent<Renderer>().bounds.size;
        float[] shade=new float[N*N];
        foreach(var col in Object.FindObjectsOfType<BoxCollider>())
        {
            if(col.isTrigger || col.bounds.min.y>.12f || col.bounds.size.y<.15f ||
               col.transform.root.name=="XR Origin (XR Rig)" || col.gameObject.scene!=plane.scene) continue;
            var lo=Project(col.bounds.min); var hi=Project(col.bounds.max);
            var min=Vector2.Min(lo,hi); var max=Vector2.Max(lo,hi);
            float radius=col.bounds.size.y>2?34:19;
            for(int j=Mathf.Max(0,(int)(min.y-radius));j<Mathf.Min(N,max.y+radius);j++)
            for(int i=Mathf.Max(0,(int)(min.x-radius));i<Mathf.Min(N,max.x+radius);i++)
            {
                float dx=i-Mathf.Clamp(i,min.x,max.x),dz=j-Mathf.Clamp(j,min.y,max.y);
                float f=Mathf.Clamp01(1-Mathf.Sqrt(dx*dx+dz*dz)/radius);
                shade[j*N+i]=Mathf.Max(shade[j*N+i],f*f*.22f);
            }
        }
        var pixels=new Color32[N*N];
        var rng=new System.Random(7);
        for(int j=0;j<N;j++)
        for(int i=0;i<N;i++)
        {
            float x=(i+.5f)*dimensions.x/N,z=(j+.5f)*dimensions.z/N;
            float edge=Mathf.Min(Mathf.Abs(x-Mathf.Round(x)),Mathf.Abs(z-Mathf.Round(z)));
            float grain=(float)rng.NextDouble();
            float v=.75f+.043f*grain+.04f*Mathf.PerlinNoise(x*2,z*2)
                +.012f*Mathf.Sin(Mathf.Floor(x)*53+Mathf.Floor(z)*7);
            if(grain<.04f) v-=.12f;
            if(grain>.966f) v+=.105f;
            v*=(1-shade[j*N+i])*(1-.17f*Mathf.Clamp01(1-edge/.012f));
            pixels[j*N+i]=new Color(v,v*.976f,v*.934f);
        }
        return Write("Limestone tile",N,pixels);
    }

    [MenuItem("Group 7/Apply Campus Surfaces")]
    static void Apply()
    {
        var scene=SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/MainEnvironment.unity" ||
           EditorApplication.isPlayingOrWillChangePlaymode) {Debug.LogWarning("Open the saved campus first.");return;}
        var plane=GameObject.Find("Campus floor - Teleport");
        if(!plane) return;
        if(scene.isDirty)
        {
            string backup="Library/BeforeSurfaces-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss")+".unity";
            if(!EditorSceneManager.SaveScene(scene,backup,true)) return;
            Debug.Log("[Surfaces] Backup "+backup);
        }
        if(!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets","SurfaceStudy");
        Physics.SyncTransforms();
        var wood=Grain();
        var tiles=Floor(plane);
        var glass=AssetDatabase.LoadAssetAtPath<Material>("Assets/CampusFinishes/Frosted daylight.mat");
        var glazing = Frost();
        glass.SetTexture("_BaseMap",glazing);
        glass.SetTexture("_EmissionMap",glazing);
        glass.SetColor("_BaseColor",new Color(.85f,.91f,.98f));
        glass.SetColor("_EmissionColor",new Color(.46f,.56f,.64f));
        glass.EnableKeyword("_EMISSION");
        EditorUtility.SetDirty(glass);
        var diffuser = AssetDatabase.LoadAssetAtPath<Material>("Assets/CampusFinishes/Warm white.mat");
        diffuser.SetColor("_EmissionColor",new Color(.65f,.56f,.41f));
        diffuser.EnableKeyword("_EMISSION");
        EditorUtility.SetDirty(diffuser);
        void Surface(string path,Texture2D map,float scale,float smooth,Color tint)
        {
            var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/"+path+".mat");
            mat.SetTexture("_BaseMap",map);
            mat.SetTextureScale("_BaseMap",Vector2.one*scale);
            mat.SetColor("_BaseColor",tint);
            mat.SetFloat("_Smoothness",smooth);
            EditorUtility.SetDirty(mat);
        }
        Surface("CampusFinishes/Terrazzo",tiles,1,.13f,Color.white);
        Surface("CampusFinishes/Honey oak",wood,1,.18f,new Color(.82f,.617f,.425f));
        Surface("CampusFinishes/Chestnut",wood,1,.17f,new Color(.61f,.4f,.27f));
        Surface("ReadingRoom/Ash",wood,1,.25f,new Color(.84f,.65f,.455f));
        Surface("ReadingRoom/Walnut",wood,1,.18f,new Color(.56f,.364f,.237f));
        int mapped=0;
        foreach(var id in AssetDatabase.FindAssets("t:Mesh",new[]{"Assets/ReadingRoom","Assets/Cafeteria","Assets/Classrooms"}))
        {
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(AssetDatabase.GUIDToAssetPath(id));
            if(mesh && mesh.isReadable){ Map(mesh); mapped++; }
        }
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.81f,.84f,.88f);
        RenderSettings.ambientEquatorColor=new Color(.67f,.66f,.64f);
        RenderSettings.ambientGroundColor=new Color(.51f,.448f,.392f);
        var light=GameObject.Find("Directional Light").GetComponent<Light>();
        light.intensity=.68f;
        light.color=new Color(1,.952f,.872f);
        light.shadows=LightShadows.Soft;
        light.shadowStrength=.62f;
        light.transform.rotation=Quaternion.Euler(59,-32,0);
        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[Surfaces] mapped="+mapped+" floor="+tiles.width+" wood="+wood.width);
        SceneView.RepaintAll();
    }
}
