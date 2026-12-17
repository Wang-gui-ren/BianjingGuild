using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class Showcase{
 [MenuItem("营造/生成街区模型副本")]
 public static void Bake(){
 if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 var dest=AssetDatabase.GenerateUniqueAssetPath("Assets/Market");
 AssetDatabase.CreateFolder("Assets",System.IO.Path.GetFileName(dest));
 var city=new Town();city.World();
 var rules=new Guild(4,241);
 for(int i=0;i<24;i++){rules.height[i]=1+i%3;rules.owner[i]=0;rules.kind[i]=i%2;city.BuildLot(i,rules);}
 int id=0;long triangles=0;
 foreach(var mf in Object.FindObjectsOfType<MeshFilter>()){
 var mesh=mf.sharedMesh;triangles+=mesh.triangles.Length/3;
 AssetDatabase.CreateAsset(mesh,dest+"/Piece"+(++id)+".asset");}
 AssetDatabase.CreateAsset(city.wood,dest+"/Timber.mat");
 city.water.SetTexture("_Mirror",Texture2D.grayTexture);
 AssetDatabase.CreateAsset(city.water,dest+"/Water.mat");
 var sky=new Material(Resources.Load<Shader>("Sky"));
 AssetDatabase.CreateAsset(sky,dest+"/Clouds.mat");
 RenderSettings.skybox=sky;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
 RenderSettings.ambientSkyColor=new Color(.7f,.78f,.86f);RenderSettings.ambientEquatorColor=new Color(.56f,.61f,.61f);RenderSettings.ambientGroundColor=new Color(.38f,.35f,.34f);
 RenderSettings.fog=true;RenderSettings.fogDensity=.015f;RenderSettings.fogColor=new Color(.7f,.78f,.81f);
 var cam=new GameObject("展示机位").AddComponent<Camera>();cam.transform.position=new Vector3(-15,12,-26);cam.fieldOfView=46;cam.transform.LookAt(new Vector3(0,2,0));
 var l=new GameObject("雨后斜阳").AddComponent<Light>();l.type=LightType.Directional;l.transform.rotation=Quaternion.Euler(44,-35,0);l.shadows=LightShadows.Soft;
 l.intensity=.93f;l.color=new Color(1,.88f,.72f);
 AssetDatabase.SaveAssets();string path=dest+"/Market.unity";EditorSceneManager.SaveScene(scene,path);
 EditorSceneManager.OpenScene(path);int count=Object.FindObjectsOfType<MeshFilter>().Length;
 Debug.Log("MESH-CHECK "+path+" "+count+" "+triangles);
 if(count!=id||triangles<100000)throw new System.Exception("Incomplete geometry");
 }
}
