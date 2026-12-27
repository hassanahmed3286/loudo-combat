using System;
using System.IO;
using LudoCombat;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ProjectBuilder
{
    [MenuItem("Ludo Combat/Set up project")]
    public static void Setup()
    {
        PlayerSettings.companyName="Ludo Combat";
        PlayerSettings.productName="Ludo Combat";
        PlayerSettings.bundleVersion="0.1.0";
        PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=1000;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
        PlayerSettings.runInBackground=true;
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        // Legacy input keeps this small offline prototype free of extra dependencies.
        var settings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var input=settings.FindProperty("activeInputHandler");if(input!=null){input.intValue=0;settings.ApplyModifiedPropertiesWithoutUndo();}
        EditorSettings.serializationMode=SerializationMode.ForceText;
        if(!File.Exists("Assets/Scenes/Arena.unity"))
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            new GameObject("Ludo Combat",typeof(GameController));
            EditorSceneManager.SaveScene(scene,"Assets/Scenes/Arena.unity");
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Arena.unity",true)};
        InspectModels();
        AssetDatabase.SaveAssets();
        Debug.Log("LUDO PROJECT SETUP COMPLETE");
    }

    [MenuItem("Ludo Combat/Inspect model imports")]
    public static void InspectModels()
    {
        foreach(string name in new[]{"Knight","Sword","Dagger","Blaster","Hammer","Tile"})
        {
            var asset=Resources.Load<GameObject>("Models/"+name);
            if(!asset)throw new Exception("Missing model: "+name);
            var model=UnityEngine.Object.Instantiate(asset);
            var renderers=model.GetComponentsInChildren<Renderer>();
            if(renderers.Length==0)throw new Exception("Model has no geometry: "+name);
            var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            Debug.Log("MODEL AUDIT "+name+" size="+bounds.size+" rootRotation="+model.transform.eulerAngles+" rootScale="+model.transform.localScale);
            if(name=="Knight")
            {
                foreach(var bone in model.GetComponentsInChildren<Transform>())
                    if(bone.name=="ArmR"||bone.name=="Head")Debug.Log("BONE AUDIT "+bone.name+" localPosition="+bone.localPosition+" localRotation="+bone.localEulerAngles+" worldPosition="+bone.position);
                if(bounds.size.y<1.4f||bounds.size.y>2.4f)throw new Exception("Knight import scale/orientation is incorrect: "+bounds.size);
            }
            UnityEngine.Object.DestroyImmediate(model);
        }
    }

    [MenuItem("Ludo Combat/Build Windows game")]
    public static void BuildWindows()
    {
        Setup();
        Directory.CreateDirectory("Builds/Windows");
        var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{"Assets/Scenes/Arena.unity"},locationPathName="Builds/Windows/Ludo Combat.exe",
            target=BuildTarget.StandaloneWindows64,options=BuildOptions.None
        });
        if(result.summary.result!=BuildResult.Succeeded)throw new Exception("Windows build failed: "+result.summary.result);
        Debug.Log("LUDO WINDOWS BUILD COMPLETE: "+result.summary.totalSize+" bytes");
    }
}

public sealed class LudoModelImporter : AssetPostprocessor
{
    private void OnPreprocessModel()
    {
        if(!assetPath.StartsWith("Assets/Resources/Models/"))return;
        var importer=(ModelImporter)assetImporter;
        importer.importCameras=false;importer.importLights=false;importer.importAnimation=false;
        importer.bakeAxisConversion=true;
        importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
        importer.materialLocation=ModelImporterMaterialLocation.InPrefab;
        importer.isReadable=false;
    }
}
