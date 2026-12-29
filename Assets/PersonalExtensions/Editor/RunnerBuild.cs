using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using RedRunner.Characters;
public static class RunnerBuild {
    const string scene = "Assets/Scenes/Play.unity";
    [MenuItem("Tools/RedRunner/Setup Enhancements")]
    public static void Setup(){
        const string file="Assets/PersonalExtensions/Resources/RunnerTuning.asset";
        if(!AssetDatabase.LoadAssetAtPath<RunnerConfig>(file))
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<RunnerConfig>(),file);
        AssetDatabase.SaveAssets();
        Check();
    }
    [MenuItem("Tools/RedRunner/Validate Enhancements")]
    public static void Check(){
        if(Application.isBatchMode) EditorSceneManager.OpenScene(scene);
        var p = Object.FindFirstObjectByType<RedCharacter>();
        if (!p) throw new System.Exception("Open Assets/Scenes/Play.unity first");
        Debug.Log($"RUNNER {p.name} body={p.Rigidbody2D} ground={p.GroundCheck} animator={p.Animator} sprites={p.GetComponentsInChildren<SpriteRenderer>(true).Length} jump={p.JumpStrength} pipeline={UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline}");
        foreach(var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include)) Debug.Log("Canvas="+c.name);
        if(!p.Rigidbody2D || !p.Animator || !p.GroundCheck) throw new System.Exception("Missing player references");
    }
    [MenuItem("Tools/RedRunner/Build Windows")]
    public static void Windows()=>Build(BuildTarget.StandaloneWindows64,"Builds/Windows/RedRunnerEnhanced/RedRunnerEnhanced.exe");
    public static void Web()=>Build(BuildTarget.WebGL,"Builds/WebGL");
    static void Build(BuildTarget target,string path){
        Check();
        var report=BuildPipeline.BuildPlayer(new[]{scene},path,target,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("Build failed");
    }
}


