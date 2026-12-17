using UnityEngine;
using System;
using V=UnityEngine.Vector3;
public partial class River{
 int luminance=1;int quality=1,fps=60,flow=1;bool settings,glints=true,lit=true,dirty=true,nightMode;
 float nextReflection,waterT,pulseAt=-10;int pulseIndex=-1;
 V reflectedAt;Quaternion reflectedRot;float reflectedFov;float aspect;
 int calls;bool bench;int level;int focusIndex=-1;float avg;double sampleTime;int samples;
 GameObject rim;Material rimMat;Light spot;
 void SetupFX(){
 bench=Arg("-bench")!="";
 var ripple=RippleTile();town.water.SetTexture("_Ripples",ripple);Shader.SetGlobalTexture("_PondWaves",ripple);
 GameObject light=new GameObject("铺面 · 落成暖光");spot=light.AddComponent<Light>();spot.type=LightType.Point;spot.range=6.2f;spot.shadows=LightShadows.None;spot.color=Col(0xffba6e);spot.enabled=false;
 rimMat=new Material(Shader.Find("Unlit/Color")??Resources.Load<Shader>("Lamp"));rimMat.color=gold;
 rim=new GameObject("悬停 · 金线勾边");
 for(int i=0;i<4;i++){
 var bar=GameObject.CreatePrimitive(PrimitiveType.Cube);bar.name="描金";Destroy(bar.GetComponent<Collider>());bar.transform.SetParent(rim.transform);
 int s=i%2==0?1:-1;bar.transform.localPosition=i<2?new V(0,0,s*2.38f):new V(s*2.49f,0,0);
 bar.transform.localScale=i<2?new V(5.04f,.07f,.095f):new V(.095f,.07f,4.88f);
 var mr=bar.GetComponent<MeshRenderer>();mr.sharedMaterial=rimMat;mr.receiveShadows=false;mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
 rim.SetActive(false);
 if(!bench&&output==""&&String.IsNullOrEmpty(testRole)){
 luminance=Mathf.Clamp(PlayerPrefs.GetInt("light",1),0,2);quality=Mathf.Clamp(PlayerPrefs.GetInt("detail",1),0,2);fps=PlayerPrefs.GetInt("fps",60);
 flow=Mathf.Clamp(PlayerPrefs.GetInt("flow",1),0,2);lit=PlayerPrefs.GetInt("lit",1)>0;glints=PlayerPrefs.GetInt("glints",1)>0;nightMode=false;
 }
 ApplyQuality();
 if(bench)StartCoroutine(Benchmark());
 }
 void ApplyQuality(){
 QualitySettings.antiAliasing=quality==0?0:quality==2?4:2;
 QualitySettings.shadowCascades=quality==2?2:0;
 QualitySettings.shadowDistance=quality==2?75:quality==1?54:41;
 QualitySettings.shadowResolution=quality==2?ShadowResolution.High:quality==1?ShadowResolution.Medium:ShadowResolution.Low;
 QualitySettings.shadows=quality==0?ShadowQuality.HardOnly:ShadowQuality.All;
 foreach(var crown in town.crowns)crown.shadowCastingMode=quality==0?UnityEngine.Rendering.ShadowCastingMode.Off:UnityEngine.Rendering.ShadowCastingMode.On;cam.GetComponent<RainLight>().enabled=quality>0;cam.depthTextureMode=quality>0?DepthTextureMode.Depth:DepthTextureMode.None;
 Application.targetFrameRate=bench?-1:fps;
 if(reflection){reflection.Release();Destroy(reflection);}
 int dim=quality==2?1024:quality==1?704:384;
 reflection=new RenderTexture(dim,dim*9/16,16){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};reflection.Create();town.water.SetTexture("_Mirror",reflection);
 dirty=true;
 Shader.SetGlobalFloat("_Quick",quality==0?1:0);
 }
 void SaveOptions(){
 PlayerPrefs.SetInt("light",luminance);PlayerPrefs.SetInt("song",songOn?1:0);PlayerPrefs.SetInt("cues",cuesOn?1:0);PlayerPrefs.SetInt("detail",quality);PlayerPrefs.SetInt("fps",fps);PlayerPrefs.SetInt("flow",flow);PlayerPrefs.SetInt("lit",lit?1:0);
 PlayerPrefs.SetInt("glints",glints?1:0);PlayerPrefs.Save();}
 float dusk;
 void Effects(){
 Shader.SetGlobalFloat("_Fine",quality==2?1:0);float prev=dusk;dusk=Mathf.MoveTowards(dusk,tour?dayTarget:nightMode?1:0,Time.deltaTime*.88f);
 float u=Mathf.SmoothStep(0,1,dusk),warm=4*u*(1-u);
 if(prev!=dusk)dirty=true;
 sun.color=Color.Lerp(Color.Lerp(Col(0xffedcd),Col(0xa6c4ff),u),Col(0xff9958),warm);
 Shader.SetGlobalFloat("_Lift",luminance==0?0:luminance==1?.67f:1.16f);
 sun.intensity=Mathf.Lerp(.86f,.46f,u)*(.89f+luminance*.11f);
 RenderSettings.ambientGroundColor=Color.Lerp(Col(0x9d8d7f),Col(0x777787),u);
 sun.transform.rotation=Quaternion.Euler(44-21*warm,-35+41*u,0);
 RenderSettings.ambientSkyColor=Color.Lerp(Col(0xd1dedf),Col(0x899bc2),u);
 RenderSettings.ambientEquatorColor=Color.Lerp(Col(0xc5c5b8),Col(0x8695aa),u);
 RenderSettings.fogColor=Color.Lerp(Color.Lerp(cam.backgroundColor,Col(0x58659c),u),Col(0xffae75),.57f*warm);
 Shader.SetGlobalFloat("_Dusk",u);Shader.SetGlobalFloat("_Amber",warm);
 waterT+=Time.deltaTime*(flow==0?0:flow==1?.79f:1.67f);
 Shader.SetGlobalFloat("_FlowTime",waterT);Shader.SetGlobalFloat("_Glints",glints?1:0);
 float time=Time.time-pulseAt;
 int focus=showUI&&mode==1&&!guide&&!confirm&&!settings&&!walk&&state.phase==1&&hover>=0?hover:-1;
 float flash=Mathf.Clamp01(1-time/1.02f);
 int i=Playing&&flash>0&&pulseIndex>=0?pulseIndex:focus;
 rim.SetActive(focus>=0);if(focus>=0){
 int n=state.height[focus];rim.transform.position=Town.Lot(focus)+V.up*(n==0?.15f:Top(focus)*.74f);
 rimMat.color=Color.Lerp(gold,Color.white,.37f+.29f*Mathf.Sin(Time.time*4));}
 if(i>=0){
 V c=Town.Lot(i)+V.up*(.36f+Top(i)*.85f);
 Shader.SetGlobalVector("_Picked",new Vector4(c.x,c.y,c.z,lit?.46f+flash*.5f:0));
 bool on=lit&&quality>0&&flash>0;
 spot.enabled=on;
 if(on){spot.transform.position=c+V.up*1.37f+V.forward*(c.z<0?1.64f:-1.64f);spot.intensity=flash*2.25f;}}
 else{Shader.SetGlobalVector("_Picked",Vector4.zero);spot.enabled=false;}
 if(focusIndex!=focus){focusIndex=focus;dirty=true;}
 if(flash>0&&quality==2)dirty=true;
 if(Time.realtimeSinceStartup-sampleTime>=.67){avg=(float)(samples/(Time.realtimeSinceStartup-sampleTime));samples=0;sampleTime=Time.realtimeSinceStartup;}samples++;
 }
 bool NeedMirror(){
 bool shift=(cam.transform.position-reflectedAt).sqrMagnitude>.0004f||Quaternion.Angle(cam.transform.rotation,reflectedRot)>.04f||Math.Abs(cam.fieldOfView-reflectedFov)>.05f||Math.Abs(cam.aspect-aspect)>.01f;
 if(quality!=2&&!dirty&&!shift&&Time.unscaledTime<nextReflection)return false;
 if(!dirty&&quality==0&&Time.unscaledTime<nextReflection)return false;
 if(!dirty&&quality==1&&shift&&Time.unscaledTime<nextReflection-.151f&&(cam.transform.position-reflectedAt).sqrMagnitude<.029f&&Quaternion.Angle(cam.transform.rotation,reflectedRot)<.32f)return false;
 reflectedAt=cam.transform.position;reflectedRot=cam.transform.rotation;reflectedFov=cam.fieldOfView;aspect=cam.aspect;
 nextReflection=Time.unscaledTime+(quality==1?.18f:.24f);calls++;dirty=false;return true;
 }
 void Options(float w,float h){
 float x=w/2-288,y=h/2-275;
 Fill(new Rect(0,0,w,h),Col(0x061213,.29f));Panel(x,y,576,550);
 Txt(new Rect(x+30,y+17,415,52),"光影、水流与声音",30,tea,false,true);
 Txt(new Rect(x+427,y+24,143,42),Mathf.RoundToInt(avg)+" FPS",16,slate,true);
 for(int j=0;j<6;j++)Txt(new Rect(x+33,y+86+j*61,115,42),new[]{"画质","帧率上限","水流","水面","声音","亮度"}[j],17,charcoal);
 for(int j=0;j<3;j++){
 float a=x+151+j*130;
 if(Btn(a,y+390,122,42,new[]{"柔和","明亮","高亮"}[j],luminance==j))luminance=j;
 if(Btn(a,y+86,122,42,new[]{"省电","均衡","精细"}[j],quality==j)){quality=j;ApplyQuality();}
 if(Btn(a,y+147,122,42,new[]{"30","45","60"}[j],fps==30+j*15)){fps=30+j*15;Application.targetFrameRate=fps;}
 if(Btn(a,y+208,122,42,new[]{"静水","缓流","急流"}[j],flow==j))flow=j;}
 if(Btn(x+151,y+269,188,42,"碎光与浮沫",glints))glints=!glints;
 if(Btn(x+346,y+269,188,42,"交互补光",lit))lit=!lit;
 if(Btn(x+151,y+330,188,42,songOn?"配乐开":"配乐关",songOn))songOn=!songOn;
 if(Btn(x+346,y+330,188,42,cuesOn?"提示音开":"提示音关",cuesOn))cuesOn=!cuesOn;
 Txt(new Rect(x+32,y+442,528,35),new[]{"小尺寸倒影与硬阴影，降低移动时的刷新频率","静止时降低倒影刷新频率，水流持续更新","逐帧更新高分辨率倒影，启用双级联阴影"}[quality],15,slate);
 if(Btn(x+32,y+485,512,44,"保存并返回    F2",true)){settings=false;SaveOptions();}}
 System.Collections.IEnumerator Benchmark(){
 cam.enabled=false;var rt=new RenderTexture(1440,900,24);rt.Create();cam.targetTexture=rt;
 var px=new Texture2D(1,1);var old=RenderTexture.active;
 for(int section=0;section<3;section++)foreach(int q in new int[]{2,1,0}){
 if(section==2){walk=true;ax=90;ay=4;eye=P(34,1.82f,5);} quality=q;ApplyQuality();int n=120;double t0=0;int calls0=0;
 for(int i=-32;i<n;i++){
 if(walk)eye.x=34+(i+32)*.111f;if(i==0){t0=Time.realtimeSinceStartupAsDouble;calls0=calls;}
 yield return new WaitForEndOfFrame();
 cam.Render();if(i==n-1||i==-1){RenderTexture.active=rt;px.ReadPixels(new Rect(0,0,1,1),0,0);px.Apply();RenderTexture.active=old;}
 }
 Debug.Log("BENCH "+section+" "+q+" "+(calls-calls0)+" "+((Time.realtimeSinceStartupAsDouble-t0)*1000/n).ToString("F3"));
 if(q==0){mode=1;free=true;}
 }
 Application.Quit();}
}
