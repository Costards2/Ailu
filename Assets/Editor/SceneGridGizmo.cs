using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public static class SceneGridGizmo
{
    const string PREF_KEY = "SceneGrid_Enabled";

    static bool showGrid;
    static Texture2D gridTex;
    static Mesh quad;
    static Material mat;

    static SceneGridGizmo()
    {
        // Carrega estado salvo
        showGrid = EditorPrefs.GetBool(PREF_KEY, true);

        SceneView.duringSceneGui += OnSceneGUI;

        gridTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Editor/Grid.jpeg");

        quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx");

        mat = new Material(Shader.Find("Unlit/Transparent"));
        mat.mainTexture = gridTex;
        mat.color = new Color(1, 1, 1, 0.9f);
    }

    [MenuItem("Gizmos/Scene Grid")]
    static void Toggle()
    {
        showGrid = !showGrid;

        // Salva preferências
        EditorPrefs.SetBool(PREF_KEY, showGrid);

        // Atualiza checkbox visual no menu
        Menu.SetChecked("Gizmos/Scene Grid", showGrid);

        SceneView.RepaintAll();
    }

    [MenuItem("Gizmos/Scene Grid", true)]
    static bool Validate()
    {
        Menu.SetChecked("Gizmos/Scene Grid", showGrid);
        return true;
    }

    static void OnSceneGUI(SceneView view)
    {
        if (!showGrid) return;
        if (gridTex == null || quad == null || mat == null) return;

        float size = 17f;
        Vector3 pos = new Vector3(0, 0.01f, 0);

        Matrix4x4 matrix = Matrix4x4.TRS(
            pos,
            Quaternion.Euler(90, 0, 0),
            new Vector3(size, size, 1)
        );

        Graphics.DrawMesh(
            quad,
            matrix,
            mat,
            0,
            view.camera
        );
    }
}
