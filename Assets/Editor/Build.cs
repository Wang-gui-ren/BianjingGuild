using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Build {
 public static void Make(){
 for(int i=0;i<6;i++){var ti=AssetImporter.GetAtPath("Assets/Resources/Hand"+i+".png") as TextureImporter;
 if(ti&&ti.maxTextureSize!=256){ti.maxTextureSize=256;ti.mipmapEnabled=false;ti.SaveAndReimport();}}
 var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 new GameObject("汴京行会 · 开局").AddComponent<River>();
 EditorSceneManager.SaveScene(s,"Assets/Street.unity");
 EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Street.unity",true)};
 PlayerSettings.companyName="河图记";PlayerSettings.productName=System.IO.File.Exists("../lite")?"汴京行会初稿":"汴京行会";
 PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1440;PlayerSettings.defaultScreenHeight=900;PlayerSettings.resizableWindow=true;PlayerSettings.runInBackground=true;PlayerSettings.allowFullscreenSwitch=true;
 PlayerSettings.colorSpace=ColorSpace.Gamma;
 bool proto=System.IO.File.Exists("../lite");
 var output=proto?"Prototype":"Play";
 var rp=BuildPipeline.BuildPlayer(new[]{"Assets/Street.unity"},System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("BIAN_BUILD")??System.IO.Path.GetFullPath("../Build"),output,"Guild.exe"),BuildTarget.StandaloneWindows64,BuildOptions.None);
 if(rp.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception(rp.summary.result.ToString());
 }
}
