using UnityEngine;
public class RainLight:MonoBehaviour{
 Material fx;
 void OnRenderImage(RenderTexture source, RenderTexture dst){
 if(fx==null)fx=new Material(Resources.Load<Shader>("Finish"));
 Graphics.Blit(source,dst,fx);
 }
}
