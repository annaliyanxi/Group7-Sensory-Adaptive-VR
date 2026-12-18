using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static partial class ReadingRoom
{
    const string Schools="Assets/Classrooms";

    [MenuItem("Group 7/View Classroom A")]
    static void ViewA() => ViewRoom(1);
    [MenuItem("Group 7/View Classroom B")]
    static void ViewB() => ViewRoom(-1);
    static void ViewRoom(int sign)
    {
        var v=SceneView.lastActiveSceneView;
        if(!v) return;
        v.orthographic=false;
        v.LookAtDirect(new Vector3(8,1.38f,sign*6.3f),Quaternion.Euler(7,sign==1?0:180,0),2.1f);
    }

    [MenuItem("Group 7/Furnish Classrooms")]
    static void FurnishSchools()
    {
        var scene=SceneManager.GetActiveScene();
        var chair=GameObject.Find("Library/Reading room/Moss side chair");
        var a=GameObject.Find("Classroom_A");
        var b=GameObject.Find("Classroom_B");
        if(scene.path!="Assets/Scenes/MainEnvironment.unity" || scene.isDirty ||
            EditorApplication.isPlayingOrWillChangePlaymode || AssetDatabase.IsValidFolder(Schools) ||
            !a || !b || !chair || a.transform.Find("Lecture hall") || b.transform.Find("Seminar room"))
        {
            Debug.LogWarning("Requires saved campus, library chairs and unused classroom output."); return;
        }
        Material M(string id)=>AssetDatabase.LoadAssetAtPath<Material>(Path+"/"+id+".mat");
        var ivory=AssetDatabase.LoadAssetAtPath<Material>("Assets/CampusFinishes/Limestone.mat");
        oak=M("Ash"); walnut=M("Walnut"); steel=M("Graphite"); sage=M("Moss"); rust=M("Sienna");
        var ink=M("Ink");
        AssetDatabase.CreateFolder("Assets","Classrooms");
        foreach(int s in new[]{1,-1})
        {
            bool lecture=s==1;
            root=new GameObject(lecture?"Lecture hall":"Seminar room").transform;
            root.SetParent((lecture?a:b).transform);
            string prefix=lecture?"Lecture ":"Seminar ";
            float yaw=lecture?0:180;
            var accent=lecture?ink:rust;
            void Seat(float x,float z,float turn)
            {
                var o=Object.Instantiate(chair,new Vector3(x,0,z*s),Quaternion.Euler(0,turn,0),root);
                o.name=prefix+"chair";
                var renderer=o.GetComponent<Renderer>();
                var mats=renderer.sharedMaterials;
                for(int i=0;i<mats.Length;i++) if(mats[i]==sage) mats[i]=accent;
                renderer.sharedMaterials=mats;
            }
            faces.Clear();
            float w=lecture?3.1f:2.12f, d=lecture?.67f:1.36f;
            Part(oak,0,.755f,0,w,.065f,d,.032f);
            Part(walnut,0,.71f,0,w-.08f,.035f,d-.07f,.01f);
            foreach(int end in new[]{-1,1})
            {
                float x=end*(w/2-.14f);
                Part(steel,x,.045f,0,.085f,.07f,d-.09f,.022f);
                Part(steel,x,.38f,0,.07f,.64f,.13f,.018f);
            }
            if(lecture) Part(accent,0,.55f,.24f,w-.38f,.26f,.05f,.02f);
            else Part(steel,0,.79f,0,.52f,.012f,.115f,.005f);
            var desk=Bake(prefix+"desk",Schools);
            foreach(int side in new[]{-1,1})
            {
                float x=8+side*2.98f;
                for(int row=0;row<(lecture?3:2);row++)
                {
                    float z=lecture?4.45f+row*1.8f:4.15f+row*3.38f;
                    Place(desk,x,z*s,yaw,new Vector3(w,.79f,d));
                    if(lecture)
                    {
                        for(int i=-1;i<=1;i++) Seat(x+i*.96f,z-.66f,yaw);
                    }
                    else
                    {
                        foreach(int j in new[]{-1,1})
                        foreach(int k in new[]{-1,1}) Seat(x+j*.49f,z+k*1.02f,k<0?yaw:yaw+180);
                    }
                }
            }
            faces.Clear();
            Part(steel,0,.93f,0,5.94f,1.84f,.085f,.035f);
            Part(ivory,0,.93f,-.052f,5.83f,1.73f,.035f,.015f);
            Part(steel,0,.05f,-.1f,5.9f,.04f,.16f,.017f);
            Part(steel,0,1.98f,-.13f,3.85f,.135f,.16f,.045f);
            Part(ink,-.64f,.096f,-.14f,.17f,.036f,.035f,.014f);
            Part(rust,-.43f,.096f,-.14f,.17f,.036f,.035f,.014f);
            Place(Bake(prefix+"whiteboard",Schools),8,s*11.73f,yaw,new Vector3(5.94f,2.05f,.23f));
            root.GetChild(root.childCount-1).position+=Vector3.up*.85f;
            faces.Clear();
            Part(walnut,0,.054f,0,1.12f,.105f,.64f,.034f);
            Part(accent,0,.535f,0,1,.87f,.54f,.028f);
            for(int i=-6;i<=6;i++) Part(oak,.069f*i,.54f,-.285f,.038f,.83f,.04f,.01f);
            Part(oak,0,1,0,1.25f,.087f,.79f,.04f);
            Part(steel,0,1.14f,0,.075f,.22f,.075f);
            Part(steel,0,1.29f,0,.51f,.31f,.04f,.018f,-12);
            Place(Bake(prefix+"lectern",Schools),8+s*3.72f,s*10.19f,yaw,new Vector3(1.25f,1.32f,.79f));
            faces.Clear();
            Part(steel,0,3.3f,0,.055f,.51f,.055f);
            Part(ivory,0,3.03f,0,.56f,.18f,.42f,.04f);
            Part(steel,.135f,3.025f,.213f,.16f,.127f,.04f,.019f);
            for(int i=0;i<7;i++) Part(steel,-.213f+i*.03f,3.03f,.212f,.014f,.083f,.007f);
            Place(Bake(prefix+"projector",Schools),8,s*8.12f,yaw,new Vector3(.56f,.2f,.45f));
            root.GetChild(root.childCount-1).GetComponent<BoxCollider>().center=Vector3.up*3.03f;
            Physics.SyncTransforms();
            bool Clear(float x)=>!Physics.CapsuleCast(new Vector3(x,.35f,0),new Vector3(x,1.65f,0),
                .3f,Vector3.forward*s,10.6f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            Debug.Log("[Classrooms] "+prefix+"objects="+root.childCount+" clear="+Clear(7.35f)+","+Clear(8)+","+Clear(8.65f));
        }
        faces.Clear();
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        ViewA();
    }
}
