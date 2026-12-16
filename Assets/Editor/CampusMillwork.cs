using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static partial class ReadingRoom
{
    const string Millwork = "Assets/CampusMillwork";

    [MenuItem("Group 7/Build fixed wall finishes")]
    public static void BuildWallFinishes()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/MainEnvironment.unity" || scene.isDirty ||
            EditorApplication.isPlayingOrWillChangePlaymode || AssetDatabase.IsValidFolder(Millwork))
        {
            Debug.LogWarning("Requires a saved MainEnvironment and unused CampusMillwork folder.");
            return;
        }
        Material Load(string path) => AssetDatabase.LoadAssetAtPath<Material>("Assets/" + path + ".mat");
        oak = Load("ReadingRoom/Ash");
        walnut = Load("ReadingRoom/Walnut");
        bulb = Load("CampusFinishes/Warm white");
        if (!oak || !walnut || !bulb) throw new System.InvalidOperationException("Missing millwork finishes");
        AssetDatabase.CreateFolder("Assets","CampusMillwork");
        vertices.Clear();
        normals.Clear();
        faces.Clear();

        // One mesh per wall. Room-local +Z faces the back wall.
        void Install(string id, float x, int side)
        {
            var mesh = Bake(id, Millwork);
            CampusSurfaces.Map(mesh);
            var wall = new GameObject(id,typeof(MeshFilter),typeof(MeshRenderer));
            wall.transform.position = new Vector3(x,0,side*11.83f);
            wall.transform.rotation = Quaternion.Euler(0,side > 0 ? 0 : 180,0);
            wall.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = wall.GetComponent<MeshRenderer>();
            renderer.sharedMaterials = new List<Material>(faces.Keys).ToArray();
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            faces.Clear();
        }

        // Shared paired acoustic panels outside the six-metre teaching surface.
        foreach (int s in new[]{-1,1})
        {
            Part(walnut,4.23f*s,1.65f,.012f,1.98f,3.3f,.06f);
            for (int i=0;i<12;i++)
                Part(oak,s*(3.33f+i*.163f),1.65f,-.043f,.117f,3.28f,.07f,.009f);
            Part(bulb,3.21f*s,1.67f,-.03f,.028f,3.16f,.035f);
        }
        Part(walnut,0,.09f,-.023f,6.46f,.18f,.046f);
        Part(oak,0,3.285f,-.042f,10.48f,.094f,.12f,.012f);
        Install("Lecture wall finish",8,1);
        var seminar = Object.Instantiate(GameObject.Find("Lecture wall finish"));
        seminar.name = "Seminar wall finish";
        seminar.transform.SetPositionAndRotation(new Vector3(8,0,-11.83f),Quaternion.Euler(0,180,0));

        // Recessed reading light and a continuous header above the five bookcases.
        Part(walnut,0,2.65f,-.39f,11.8f,.17f,.59f,.014f);
        Part(oak,0,2.735f,-.38f,11.82f,.065f,.66f,.012f);
        for (int i=-2;i<=2;i++)
            Part(bulb,i*2.36f,2.609f,-.687f,2.15f,.035f,.016f);
        for (int i=-1;i<=1;i++)
        {
            Part(oak,0,2.99f+i*.119f,-.028f,7.97f,.06f,.062f,.009f);
        }
        Install("Library wall finish",-8,1);

        // Three rounded timber profiles behind the counter, clear of the pendant row.
        for (int bay=-1;bay<=1;bay++)
        {
            for (int i=-7;i<=7;i++)
            {
                float u = i/7.45f;
                float h = .97f + .97f*Mathf.Sqrt(1-u*u);
                Part(oak,bay*2.18f+i*.13f,1.06f+h*.5f,-.041f,.109f,h,.082f,.012f);
            }
        }
        Part(walnut,0,1.035f,-.105f,6.64f,.09f,.24f,.015f);
        Part(bulb,0,1.087f,-.139f,6.48f,.018f,.043f);
        Install("Cafe wall finish",-8,-1);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
    }
}
