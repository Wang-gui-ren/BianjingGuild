using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using V=UnityEngine.Vector3;
using M=UnityEngine.Mathf;
public partial class River:MonoBehaviour {
 GameObject lanterns;Town town;Guild state;Camera cam,mirror;Light sun;RenderTexture reflection;
 GameObject[] shop=new GameObject[24],pawn=new GameObject[4];
 string[] names={"茶肆","酒楼","绸庄"},people={"青禾","朱砂","靛青","琥珀"};
 Color[] palette={Col(0x198a7d),Col(0xcc5360),Col(0x526acc),Col(0xaf642e)};
 static Color Col(int v,float a=1){return new Color(((v>>16)&255)/255f,((v>>8)&255)/255f,(v&255)/255f,a);}
 Color ink=Col(0x385258,.91f),gold=Col(0xffda93),paper=Col(0xfffafa),hint=Col(0xbecfea);
 int num=4,mode;
 bool walk,guide,ready,lockMouse,free,confirm,showUI=true;
 float yaw,pitch=52,range=47,ax=90,ay=0;V focus=P(0,1,0),eye=P(-32,2,0);
 string notice="";float until;
 static V P(float x,float y,float z){return new V(x,y,z);}
 Font font,brush;GUIStyle style;
 static string[] args=Environment.GetCommandLineArgs();
 string Arg(string k){int i=Array.IndexOf(args,k);return i<0||i+1>=args.Length?"":args[i+1];}
 bool prototype;
 void OnApplicationFocus(bool focused){
 if(!ready||bench||movie||output!=""||Arg("-liveproof")!=""||!string.IsNullOrEmpty(testRole))return;
 Application.targetFrameRate=focused?fps:15;
 if(!focused)FreeCursor();}
 void Start(){
 prototype=Application.productName.EndsWith("初稿");
 Application.targetFrameRate=60;QualitySettings.vSyncCount=0;QualitySettings.antiAliasing=2;QualitySettings.shadows=ShadowQuality.All;
 QualitySettings.shadowResolution=ShadowResolution.High;QualitySettings.shadowDistance=82;QualitySettings.shadowCascades=2;
 cam=new GameObject("镜头").AddComponent<Camera>();cam.tag="MainCamera";cam.nearClipPlane=.11f;cam.farClipPlane=240;
 cam.gameObject.AddComponent<RainLight>();RenderSettings.skybox=new Material(Resources.Load<Shader>("Sky"));
 cam.clearFlags=CameraClearFlags.Skybox;cam.backgroundColor=Col(0xfce7d1);
 mirror=new GameObject("水镜").AddComponent<Camera>();mirror.enabled=false;
 reflection=null;
 sun=new GameObject("云隙光").AddComponent<Light>();sun.type=LightType.Directional;sun.color=Col(0xffe8cc);sun.intensity= .93f;sun.transform.rotation=Quaternion.Euler(44,-35,0);
 sun.shadows=LightShadows.Soft;sun.shadowStrength=.85f;sun.shadowBias=.043f;sun.shadowNormalBias=.33f;
 RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
 RenderSettings.ambientSkyColor=Col(0xb4cbda);RenderSettings.ambientEquatorColor=Col(0x8c9d9d);RenderSettings.ambientGroundColor=Col(0x695a54);
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.013f;RenderSettings.fogColor=cam.backgroundColor;
 font=Resources.Load<Font>("Breeze");
 brush=Resources.Load<Font>("InkBloom");
 town=new Town();town.World();
 for(int i=0;i<4;i++)pawn[i]=town.Pawn(i,new[]{0x247965,0xbb3722,0x324e89,0xc48b36}[i]);
 boat=town.Ferry();cart=town.Car();Preview();ready=true;TestStart();SetupFX();SoundStart();SetTable();}
 public static string[] district={"柳陌田庄","汴河津埠","虹桥市集","城中百肆","宣德楼前"};
 int zone=2,selected=12,good,price=6,road,field=-1,port=-1,job=4,quota=4,bid,aiSeat=-1,hover=-1;
 bool veil,summary,gateScreen;int[] secret={-1,-1,-1,-1};float autoAt;
 int[] memo=Enumerable.Repeat(-1,24).ToArray();
 GameObject boat,cart;
 string[] crops={"稻米","生绢"};
 bool Playing=>mode==1&&state.phase==1;
 bool Local=>link==null?aiSeat<0||state.Active==aiSeat:state.Active==seat;
 void Preview(){worldMap=false;hand=0;walk=false;
 state=new Guild(4,241);
 for(int i=0;i<24;i++){state.height[i]=(i*7+1)%3+1;state.owner[i]=i%4;state.kind[i]=i%2;}
 state.role=new[]{0,1,2,3};state.phase=1;Sync();mode=0;SetNight(false);}
 bool lesson;
 void Lesson(){
 int saved=num;num=4;aiSeat=1;NewGame(241);num=saved;lesson=true;
 state.rounds=4;state.quota=1;state.pool=new[]{0,1,2,3,4,5};
 for(int k=0;k<4;k++)Run(new[]{0,k,0,0,0});
 Zone(2);Select(14);Run(new[]{1,14,0,6,0});}
 void NewGame(int seed=0){ClearMeet();lesson=false;
 state=new Guild(num,seed==0?UnityEngine.Random.Range(1,9999999):seed);state.quota=quota;
 for(int i=0;i<4;i++)secret[i]=-1;
 mode=1;worldMap=false;hand=0;veil=guide=confirm=summary=walk=false;bid=0;autoAt=Time.unscaledTime+.75f;SetNight(false);Sync();Broadcast();}
 void SetNight(bool value){if(nightMode!=value){nightMode=value;dirty=true;}}
 void Zone(int z){
 chatting=false;zone=z;worldMap=false;hand=0;walk=false;FreeCursor();yaw=29;range=39;pitch=36;focus=P(Town.Mid(z),1,Town.Road(Town.Mid(z))-1.54f);
 if(z<4){Select(z*6);for(int i=z*6;i<6*z+6;i++)if(state.height[i]==0){Select(i);break;}}
 else selected=-1;dirty=true;}
 void Select(int i){
 hand=0;selected=i;good=0;road=0;price=6;field=port=-1;job=state.height[i]==0?1:state.owner[i]==-1?2:i>=12?4:3;Supply();}
 void Supply(){
 if(selected<12)return;
 Func<int,bool> match=i=>state.InUse(i)&&state.kind[i]==state.kind[selected];
 if(field<0||!match(field))field=PickPlace(0,match);
 if(port<6||!state.InUse(port))port=PickPlace(6,state.InUse);}
 int PickPlace(int first,Func<int,bool> ok){
 int i=Enumerable.Range(first,6).Where(ok).OrderByDescending(x=>state.owner[x]==state.Active?2:state.owner[x]>=0?1:0).DefaultIfEmpty(-1).First();return i;}
 int NextPlace(int orig,int start){
 for(int k=1;k<=6;k++){int i=start+((orig-start+12+k)%6);if(state.InUse(i)&&(start==6||state.kind[i]==state.kind[selected]))return i;}return -1;}
 void Sync(){
 dirty=true;for(int i=0;i<24;i++){
 int key=state.height[i]*100+state.kind[i]*10+state.owner[i]+3;
 if(memo[i]==key)continue;memo[i]=key;
 if(shop[i]){Destroy(shop[i].GetComponent<MeshFilter>().sharedMesh);Destroy(shop[i]);}
 shop[i]=town.BuildLot(i,state);}
 for(int i=0;i<4;i++){pawn[i].SetActive(i<state.count&&state.phase==1);
 float x=Town.Mid(state.pos[i])+i*1.46f-2;
 pawn[i].transform.position=P(x,.14f,Town.Road(x)-1.01f);}}
 void Updated(int prevPhase,int oldRound){
 hand=0;mode=1;Sync();Chime(prevPhase,oldRound);autoAt=Time.unscaledTime+(testRole!=""?.011f:1.09f);
 if(state.phase==1){
 if(prevPhase!=1){Zone(0);Select(2);Map();}
 else if(!worldMap&&zone<4){Select(selected<0?zone*6:selected);}
 SetNight(state.Night);pulseAt=Time.time;pulseIndex=state.moveTo;
 if(lesson&&state.turn==4&&state.owner[14]==1){Zone(2);Select(14);}if(oldRound!=state.Round)Notify(state.Night?"入夜  ·  停工开市，跨城门需要路引":"天明  ·  工地重开，货源运力恢复");}
 if(state.phase>=2){
 chatting=false;if(prevPhase==1){Zone(4);walk=guide=summary=settings=false;showUI=true;FreeCursor();}
 bid=0;veil=link==null&&aiSeat<0&&state.phase==2;SetNight(true);}
 }
 bool Run(int[] v){
 if(v==null||v.Length!=5)return false;
 int prev=state.phase,r=state.Round;
 bool ok=v[0]==6?state.Offer(v[1],secret):state.Do(v[0],v[1],v[2],v[3],v[4]);
 if(ok){Updated(prev,r);Broadcast();}return ok;}
 void Act(int op,int i=0,int a=0,int b=0,int transport=0){
 if(!Local)return;
 int[] v={op,i,a,b,transport};
 if(link!=null&&!link.host)link.SendAll("M"+state.seq+","+string.Join(",",v));else Run(v);}
 void Auto(){
 if(mode!=1||Time.unscaledTime<autoAt||state.phase==3||confirm||guide||settings||summary)return;
 if(testRole!=""&&Local){int[] m=state.Bot();Act(m[0],m[1],m[2],m[3],m[4]);autoAt=Time.unscaledTime+.12f;return;}
 if(aiSeat>=0&&!Local){
 if(lesson&&state.phase==1&&state.turn==2){if(!Run(new[]{1,2,0,0,0}))Run(state.Bot());}
 else if(lesson&&state.phase==1&&state.turn==3){if(!Run(new[]{1,7,0,0,0}))Run(state.Bot());}
 else Run(state.Bot());}}
 void Notify(string m){notice=m;until=Time.unscaledTime+2.25f;}
 void FreeCursor(){lockMouse=false;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 void Street(){walk=true;ax=90;ay=2;float x=Town.Mid(zone)-6;eye=P(x,1.91f,Town.Road(x));}
 float Top(int i)=>state.height[i]<=0?.1f:i<6?1.52f:i<12?3.7f:state.owner[i]<0?2.69f:state.height[i]*2.62f+1.34f;
 Vector2 LabelPoint(int i){
 var p=cam.WorldToScreenPoint(Town.Lot(i)+V.up*M.Min(Top(i),i%6>2?2.7f:6.5f));
 return new Vector2(p.x/scale,(Screen.height-p.y)/scale);}
 void Update(){
 if(!ready)return;
 NetworkTick();TestTick();Auto();if(movie||bench||output!="")return;
 if(Input.GetKeyDown(KeyCode.F2)){chatting=false;if(settings)SaveOptions();settings=!settings;showUI=true;FreeCursor();}
 if(Input.GetKeyDown(KeyCode.Escape)){
 showUI=true;
 if(chatting)chatting=false;else if(settings){settings=false;SaveOptions();}else if(guide||summary||confirm)guide=summary=confirm=false;
 else if(hand!=0)hand=0;else if(tour)Back();else if(walk)Zone(zone);else if(mode==1)confirm=true;else if(mode==2)Leave();else Application.Quit();return;}
 hover=-1;
 if(tour&&!settings&&Input.GetKeyDown(KeyCode.F1))showUI=!showUI;
 if(!Playing||settings||guide||summary||confirm)return;
 if(Input.GetKeyDown(KeyCode.F1))showUI=!showUI;
 if(Input.GetKeyDown(KeyCode.M)){if(worldMap)Zone(zone);else Map();return;}
 if(Input.GetKeyDown(KeyCode.Tab)){chatting=false;hand=0;worldMap=false;if(walk)Zone(zone);else Street();return;}
 if(!walk&&showUI)for(int k=0;k<6;k++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+k))){OpenCard(verbs[k]);return;}
 if(Input.GetKeyDown(KeyCode.H))Zone(zone);
 if(walk){
 if(Input.GetMouseButtonDown(1)){lockMouse=true;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 if(Input.GetMouseButtonUp(1))FreeCursor();
 if(lockMouse){ax+=Input.GetAxis("Mouse X")*2.42f;ay=M.Clamp(ay-Input.GetAxis("Mouse Y")*2,-75,76);}
 ax+=(Input.GetKey(KeyCode.E)?1:Input.GetKey(KeyCode.Q)?-1:0)*75*Time.deltaTime;
 V move=Quaternion.Euler(0,ax,0)*P(Input.GetAxis("Horizontal"),0,Input.GetAxis("Vertical"));
 float prev=Town.Road(eye.x);eye+=move*Time.deltaTime*(Input.GetKey(KeyCode.LeftShift)?9:4.41f);eye.x=M.Clamp(eye.x,-63,75);
 float mid=Town.Road(eye.x),lim=M.Abs(eye.x)<7.3f?.65f:M.Abs(eye.x-30)<5?.97f:1.65f;
 eye.z=M.Clamp(eye.z+mid-prev,mid-lim,mid+lim);eye.y=1.905f+Town.Height(eye.x);return;}
 Vector2 mouse=EventMouse();
 bool blocked=showUI&&(InTeam(mouse)||mouse.y<124||mouse.y>vh-171||hand!=0&&mouse.x>vw-364&&mouse.y>139&&mouse.y<685);
 if(chatting&&showUI&&!InTeam(mouse)&&Input.GetMouseButtonDown(0)){chatting=false;return;}
 if(worldMap){
 if(showUI)for(int j=0;j<5;j++){
 var pos=cam.WorldToScreenPoint(P(Town.Mid(j),.3f,Town.Road(Town.Mid(j))));
 if(new Rect(pos.x/scale-75,(Screen.height-pos.y)/scale-149,150,44).Contains(mouse))return;}
 if(!blocked&&(Input.mouseScrollDelta.y>0||Input.GetMouseButtonDown(0)&&M.Abs(mouse.y-vh*.5f)<105)){
 var rayMap=cam.ScreenPointToRay(Input.mousePosition);
 Zone(Area(rayMap.GetPoint(-rayMap.origin.y/rayMap.direction.y).x));}return;}
 if(Input.GetMouseButton(1)){yaw+=Input.GetAxis("Mouse X")*3;pitch=M.Clamp(pitch-Input.GetAxis("Mouse Y")*2,19,59);}
 if(Input.GetKeyDown(KeyCode.Space)){Zone(zone);yaw=-29;pitch=36;}
 if(!blocked)range=M.Clamp(range-Input.mouseScrollDelta.y*3,13,52);if(range>=51){Map();return;}
 focus+=Quaternion.Euler(0,yaw,0)*P(Input.GetAxis("Horizontal"),0,Input.GetAxis("Vertical"))*Time.deltaTime*12;
 focus.x=M.Clamp(focus.x,-55,72);focus.z=M.Clamp(focus.z,-18,22);
 if(zone==4||blocked||!showUI)return;
 Ray ray=cam.ScreenPointToRay(Input.mousePosition);float best=999;
 for(int i=zone*6;i<zone*6+6;i++){
 float ht=Top(i);Vector2 q=LabelPoint(i);
 if(q.y>=148&&q.y<=vh-198&&q.x>=64&&q.x<=vw-64&&M.Abs(mouse.x-q.x)<(state.height[i]==0?48:62)&&M.Abs(mouse.y-q.y)<18){hover=i;break;}
 if(new Bounds(Town.Lot(i)+V.up*ht*.5f,P(5.27f,ht,4.93f)).IntersectRay(ray,out float d)&&d<best){best=d;hover=i;}}
 if(Input.GetMouseButtonDown(0)&&hover>=0)Select(hover);}
 RenderTexture streetRef;float nextWet;Vector3 wetPos;Quaternion wetRot;
 void WetStone(){
 if(worldMap||quality==0||!(walk||tour&&look>=3||Playing&&pitch<32&&Mathf.Abs(focus.x)>21))return;
 if(!streetRef){streetRef=new RenderTexture(608,342,16);streetRef.Create();}
 if(quality==2||Time.unscaledTime>=nextWet||(cam.transform.position-wetPos).sqrMagnitude>.028f||Quaternion.Angle(cam.transform.rotation,wetRot)>.9f){
 nextWet=Time.unscaledTime+.153f;wetPos=cam.transform.position;wetRot=cam.transform.rotation;
 mirror.CopyFrom(cam);mirror.enabled=false;mirror.targetTexture=streetRef;mirror.cullingMask=~(1<<4);
 mirror.aspect=cam.aspect;mirror.allowMSAA=false;mirror.depthTextureMode=DepthTextureMode.None;
 float plane=wetPos.x>50?.232f:.11f;
 Matrix4x4 flip=Matrix4x4.TRS(P(0,plane*2,0),Quaternion.identity,P(1,-1,1));
 mirror.worldToCameraMatrix=cam.worldToCameraMatrix*flip;
 var normal=mirror.worldToCameraMatrix.MultiplyVector(V.up);V on=mirror.worldToCameraMatrix.MultiplyPoint(P(0,plane+.043f,0));
 mirror.projectionMatrix=cam.CalculateObliqueMatrix(new Vector4(normal.x,normal.y,normal.z,-V.Dot(on,normal)));
 GL.invertCulling=true;try{mirror.Render();}finally{GL.invertCulling=false;}}
 Shader.SetGlobalTexture("_StreetMirror",streetRef);Shader.SetGlobalFloat("_HasStreet",1);}
 void LateUpdate(){
 if(!ready)return;
 float t=Time.time;
 if(music){music.volume=songOn?(Application.isFocused?.29f:.05f):0;music.pitch=1-.06f*dusk;}
 if(cart){float cx=-51+Mathf.Repeat(t*1.3f,22);cart.transform.position=P(cx,.12f,Town.Road(cx)+.43f);}
 cam.fieldOfView=walk?66:36;
 cam.orthographic=worldMap&&Playing&&!walk;
 if(cam.orthographic){
 cam.orthographicSize=M.Max(37,78f/cam.aspect);var rot=Quaternion.Euler(39,12,0);
 cam.transform.SetPositionAndRotation(P(11,0,-2)-rot*V.forward*115,rot);}
 else if(mode!=1||state.phase==0){cam.transform.position=P(-5.21f,9.8f,-23.2f);cam.transform.LookAt(P(-1.34f,2.53f,1));}
 else if(state.phase>=2){cam.transform.position=P(51,6.1f,5);cam.transform.LookAt(P(79,5.27f,5));cam.fieldOfView=52;}
 else if(walk)cam.transform.SetPositionAndRotation(eye,Quaternion.Euler(ay,ax,0));
 else{Quaternion q=Quaternion.Euler(pitch,yaw,0);cam.transform.SetPositionAndRotation(focus-q*V.forward*(range*M.Max(1,1.65f/cam.aspect)),q);}
 if(tour)TourCam();TestCamera();
 if(bench&&mode==1&&!walk){cam.transform.position=P(-18+M.Sin(Time.frameCount*.017f)*3,14,-24);cam.transform.LookAt(P(1,2,1));}
 Effects();FerryMotion();
 RenderSettings.fogDensity=cam.orthographic?.0015f:walk?.018f:mode==1?.0082f:.011f;Shader.SetGlobalFloat("_HasStreet",0);

 if((cam.orthographic|| (tour?look==1||look==2:mode==1&&state.phase>=2?false:!Playing||walk&&M.Abs(eye.x)<24||!walk&&(M.Abs(focus.x)<31||range>42)))&&NeedMirror()){mirror.CopyFrom(cam);mirror.enabled=false;mirror.targetTexture=reflection;mirror.cullingMask=~(1<<4);
 mirror.aspect=cam.aspect;mirror.allowMSAA=false;mirror.depthTextureMode=DepthTextureMode.None;
 Matrix4x4 flip=Matrix4x4.TRS(P(0,-1.026f,0),Quaternion.identity,P(1,-1,1));
 mirror.worldToCameraMatrix=cam.worldToCameraMatrix*flip;
 var normal=mirror.worldToCameraMatrix.MultiplyVector(V.up);V on=mirror.worldToCameraMatrix.MultiplyPoint(P(0,-.515f,0));
 mirror.projectionMatrix=cam.CalculateObliqueMatrix(new Vector4(normal.x,normal.y,normal.z,-V.Dot(on,normal)));
 GL.invertCulling=true;try{mirror.Render();}finally{GL.invertCulling=false;}}
 WetStone();if(recordTarget!=null){cam.enabled=false;cam.Render();}
 }
 float scale=>M.Min(Screen.width/1440f,Screen.height/868f);
 float vw=>Screen.width/scale;float vh=>Screen.height/scale;
 Vector2 EventMouse(){return new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y)/scale;}
 void Fill(Rect r,Color cl){if(capturing){InkRect(r,cl);return;}GUI.color=cl;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
 void Txt(Rect r,string t,int size,Color col,bool center=false,bool big=false){
 if(capturing){InkText(r,t,size,col,center,big);return;}if(style==null)style=new GUIStyle();
 var before=GUI.matrix;
 float u=scale;GUI.matrix=Matrix4x4.identity;
 style.font=big&&size>=22?brush:font;style.fontSize=M.Max(10,M.RoundToInt(u*size));
 style.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;style.normal.textColor=col;style.wordWrap=false;
 GUI.Label(new Rect(M.Round(r.x*u),M.Round(r.y*u),M.Round(r.width*u),M.Round(r.height*u)),t,style);
 GUI.matrix=before;}
 bool Btn(float x,float y,float w,float h,string t,bool primary=false){
 Rect r=new Rect(x,y,w,h);bool over=!capturing&&r.Contains(Event.current.mousePosition);
 Color bg=primary?(over?Col(0xffe4bd):apricot):(over?Col(0xc4e5dc):Col(0xdfeee9));
 Plate(x,y+2,w,h,Col(0x947866,.14f));Plate(x,y,w,h,bg);
 Txt(r,t,17,primary?Col(0x61402e):charcoal,true);return !capturing&&GUI.Button(r,"",GUIStyle.none);}
 Color porcelain=Col(0xfffbf3,.961f),charcoal=Col(0x314e52),tea=Col(0x2b7069),slate=Col(0x50676b),apricot=Col(0xffd5a8);
 void Panel(float x,float y,float w,float h){
 Plate(x-6,y+6,w+12,h+6,Col(0x415463,.057f));Plate(x-3,y+4,w+6,h+4,Col(0x344452,.135f));Plate(x,y,w,h,porcelain);
 if(h>200){
 float m=M.Min(92,w*.18f);
 Art(star,x+w-m-3,y+h-m-3,m,Col(0xc6924a,.065f));
 Art(star,x+w-2*m,y+h-.54f*m,m*.35f,Col(0xc6924a,.08f));
 Fill(new Rect(x+w*.5f-51,y+10,102,2),Col(0xdbb977,.46f));Art(star,x+w*.5f,y+11,8,Col(0xe5b06b));}}
 void OnGUI(){if(recordTarget==null)DrawUI();}
}
