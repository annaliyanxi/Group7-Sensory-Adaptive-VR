using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

// All dimensions in metres. Author the furniture once, then share meshes between instances.
public static partial class ReadingRoom
{
    const string Path = "Assets/ReadingRoom";
    static Material oak, walnut, steel, sage, linen, bulb, rust;
    static readonly List<Vector3> vertices = new List<Vector3>();
    static readonly List<Vector3> normals = new List<Vector3>();
    static readonly Dictionary<Material,List<int>> faces = new Dictionary<Material,List<int>>();
    static Transform root;

    static Material Finish(string name, string hex)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        ColorUtility.TryParseHtmlString("#"+hex,out var c);
        m.color=c;
        m.SetFloat("_Smoothness",.19f);
        AssetDatabase.CreateAsset(m,Path+"/"+name+".mat");
        return m;
    }

    // Sample the rounded edges of a box, retaining broad planar panels.
    static void Part(Material m,float x,float y,float z,float w,float h,float d,float r=0,float tilt=0)
    {
        if(!faces.TryGetValue(m,out var tri)) faces[m]=tri=new List<int>();
        var half=new Vector3(w,h,d)*.5f;
        var center=new Vector3(x,y,z);
        var rot=Quaternion.Euler(tilt,0,0);
        r=Mathf.Min(r,Mathf.Min(half.x,Mathf.Min(half.y,half.z))*.99f);
        var core=half-Vector3.one*r;
        int n=r>0?4:2;
        for(int a=0;a<3;a++)
        foreach(int sign in new[]{-1,1})
        {
            int b=(a+1)%3,c=(a+2)%3;
            for(int j=0;j<n;j++)
            for(int i=0;i<n;i++)
            {
                float At(int k,int axis) => k==0?-half[axis]:k==n-1?half[axis]:k==1?-core[axis]:core[axis];
                var p=Vector3.zero;
                p[a]=half[a]*sign; p[b]=At(i,b)*sign; p[c]=At(j,c);
                var q=Vector3.Max(-core,Vector3.Min(core,p));
                var normal=(p-q).normalized;
                if(r==0) normal[a]=sign;
                int t=vertices.Count;
                vertices.Add(center+rot*(q+normal*r));
                normals.Add(rot*normal);
                if(i>0 && j>0) tri.AddRange(new[]{t-n-1,t-n,t,t-n-1,t,t-1});
            }
        }
    }

    static Mesh Bake(string id, string output = Path)
    {
        var mesh=new Mesh{name=id, indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.subMeshCount=faces.Count;
        int i=0;
        foreach(var f in faces.Values) mesh.SetTriangles(f,i++);
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh,output+"/"+id+".asset");
        vertices.Clear(); normals.Clear();
        return mesh;
    }

    static void Place(Mesh mesh,float x,float z,float yaw,Vector3 size)
    {
        var obj=new GameObject(mesh.name);
        obj.transform.SetParent(root);
        obj.transform.position=new Vector3(x,0,z);
        obj.transform.rotation=Quaternion.Euler(0,yaw,0);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        obj.AddComponent<MeshRenderer>().sharedMaterials=new List<Material>(faces.Keys).ToArray();
        var box=obj.AddComponent<BoxCollider>();
        box.size=size; box.center=Vector3.up*size.y*.5f;
    }

    [MenuItem("Group 7/Furnish Library")]
    static void Furnish()
    {
        var scene=SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/MainEnvironment.unity" || scene.isDirty ||
           EditorApplication.isPlayingOrWillChangePlaymode || AssetDatabase.IsValidFolder(Path)) {
            Debug.LogWarning("Open the saved MainEnvironment scene. Furniture output must be unused."); return;
        }
        var library=GameObject.Find("Library");
        if(!library || library.transform.Find("Reading room")) return;
        AssetDatabase.CreateFolder("Assets","ReadingRoom");
        root=new GameObject("Reading room").transform;
        root.SetParent(library.transform);
        faces.Clear();
        oak=Finish("Ash","B98250"); walnut=Finish("Walnut","70452C");
        steel=Finish("Graphite","27393C"); sage=Finish("Moss","32716A");
        linen=Finish("Parchment","D5BE91"); rust=Finish("Sienna","AC5942");
        bulb=AssetDatabase.LoadAssetAtPath<Material>("Assets/CampusFinishes/Warm white.mat");
        var blue=Finish("Ink","34536C");
        var bookColors=new[]{sage,walnut,linen,blue,rust,steel};
        var random=new System.Random(71);
        Part(walnut,0,1.27f,.17f,2.34f,2.5f,.045f);
        foreach(int side in new[]{-1,1})
            Part(oak,side*1.15f,1.27f,0,.055f,2.52f,.41f,.009f);
        Part(walnut,0,.08f,0,2.26f,.16f,.35f);
        for(int row=0;row<=6;row++)
        {
            float y=.17f+row*.39f;
            Part(oak,0,y,0,2.28f,.048f,.43f,.008f);
            if(row==6) break;
            for(float x=-1.09f;x<1.01f;)
            {
                float width=random.Next(38,79)*.001f;
                float height=random.Next(21,33)*.01f;
                var color=bookColors[random.Next(bookColors.Length)];
                Part(color,x+width/2,y+.025f+height/2,-.015f,width,height,.256f);
                if(random.Next(3)==0) Part(linen,x+width/2,y+.087f,-.145f,width*.83f,.012f,.006f);
                x+=width+.004f;
            }
        }
        var shelf=Bake("Recessed bookcase");
        for(int i=-2;i<=2;i++) Place(shelf,-8+2.36f*i,11.45f,0,new Vector3(2.36f,2.56f,.46f));
        faces.Clear();
        Part(oak,0,.75f,0,1.3f,.075f,4.1f,.035f);
        Part(walnut,0,.696f,0,1.21f,.055f,4,.02f);
        foreach(int end in new[]{-1,1})
        {
            Part(steel,0,.05f,end*1.68f,1.13f,.08f,.105f,.025f);
            foreach(int side in new[]{-1,1})
                Part(steel,side*.46f,.37f,end*1.68f,.058f,.68f,.065f,.014f);
        }
        Part(walnut,0,.793f,0,.15f,.015f,3.85f);
        for(int i=-1;i<=1;i++)
        {
            float z=i*1.27f;
            Part(steel,0,.815f,z,.15f,.04f,.22f,.016f);
            Part(steel,0,1.02f,z,.028f,.43f,.028f,.012f);
            Part(sage,0,1.25f,z,.24f,.095f,.75f,.04f);
            Part(bulb,0,1.2f,z,.19f,.016f,.68f,.006f);
        }
        var desk=Bake("Ash reading table");
        foreach(int s in new[]{-1,1}) Place(desk,-8+s*2.65f,6.65f,0,new Vector3(1.3f,.8f,4.1f));
        faces.Clear();
        foreach(int side in new[]{-1,1})
        {
            foreach(int end in new[]{-1,1})
                Part(walnut,side*.205f,.21f,end*.19f,.044f,.425f,.045f,.011f,end*7);
            Part(oak,side*.21f,.605f,-.217f,.039f,.4f,.045f,.012f,-9);
        }
        Part(oak,0,.419f,0,.52f,.058f,.5f,.026f);
        Part(sage,0,.471f,.012f,.498f,.083f,.466f,.04f);
        Part(oak,0,.775f,-.249f,.553f,.26f,.063f,.03f,-9);
        Part(sage,0,.779f,-.209f,.494f,.222f,.051f,.024f,-9);
        var chair=Bake("Moss side chair");
        foreach(int s in new[]{-1,1})
        foreach(int side in new[]{-1,1})
        for(int i=-1;i<=1;i++) Place(chair,-8+s*2.65f+side*.97f,6.65f+i*1.27f,-90*side,new Vector3(.56f,.9f,.59f));
        faces.Clear();
        Physics.SyncTransforms();
        var blocked=Physics.CapsuleCast(new Vector3(-8,.35f,0),new Vector3(-8,1.65f,0),.3f,
            Vector3.forward,10.5f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[Library] furniture="+root.childCount+" centre aisle clear="+!blocked);
        var v=SceneView.lastActiveSceneView;
        if(v) { v.orthographic=false; v.LookAtDirect(new Vector3(-8,1.28f,6.5f),Quaternion.Euler(5,0,0),2.15f); }
    }
}
