using UnityEngine;
using M=UnityEngine.Mathf;
public partial class River{
 Texture2D[] icon=new Texture2D[15],portraits=new Texture2D[4];
 Texture2D star,shade,veilTex;
 Color cloud=Col(0x354f56,.84f),mint=Col(0x98e2cd);
 void LoadMeet(){
 for(int i=0;i<15;i++)icon[i]=Resources.Load<Texture2D>("Seal"+i);
 for(int i=0;i<4;i++)portraits[i]=Resources.Load<Texture2D>("Friend"+i);
 star=Resources.Load<Texture2D>("Petal");
 shade=new Texture2D(1,128,TextureFormat.RGBA32,false);
 veilTex=new Texture2D(128,1,TextureFormat.RGBA32,false);
 for(int i=0;i<128;i++){float a=M.Pow(1-i/127f,1.29f);Color c=new Color(1,1,1,a);shade.SetPixel(0,i,c);veilTex.SetPixel(i,0,c);}
 shade.wrapMode=veilTex.wrapMode=TextureWrapMode.Clamp;shade.Apply();veilTex.Apply();}
 void Art(Texture img,float x,float y,float r,Color c){Paint(new Rect(x-r,y-r,2*r,2*r),c,img);}
 void Badge(int j,float x,float y,float r,bool active){
 Disk(x+1,y+3,r+3,Col(0x543c3e,.21f));
 Disk(x,y,r+2,active?gold:paper);Disk(x,y,r+1,milk);
 Art(portraits[j],x,y,r,Color.white);
 if(active)Art(star,x+r*.79f,y-r*.68f,r*.38f,gold);}
 void ShadowText(float x,float y,float w,string t,int size,Color c,bool big=false){
 Mid(x+1,y+1.6f,w,t,size,Col(0x1f3941,.93f),big);Mid(x,y,w,t,size,c,big);}
 void Capsule(float x,float y,float w,float h,Color c){
 float r=h*.5f;
 Plate(x,y,w,h,c);}
 bool Hot(int j,float x,float y,string text){
 var b=new Rect(x-31,y-25,62,69);bool over=Over(b);
 Disk(x,y,22,over?gold:porcelain);
 Art(icon[j],x,y,19,over?navy:charcoal);
 ShadowText(x-34,y+17,68,text,14,paper);
 return Tap(b);}
 bool chatting;
 void ClearMeet(){chatting=false;System.Array.Clear(ends,0,4);System.Array.Clear(gap,0,4);}
 readonly string[] cheers={"缺货源","求船行","要开店","来接单","收到啦","多谢！"};
 int[] speech=new int[4];float[] ends=new float[4],gap=new float[4];
 void Say(int p,int j){
 if(!Playing||p<0||p>=state.count||j<0||j>=cheers.Length||Time.unscaledTime<gap[p])return;
 gap[p]=Time.unscaledTime+.82f;speech[p]=j;ends[p]=Time.unscaledTime+3.8f;
 if(link!=null&&link.host)link.SendAll("C"+p+j);
 if(testRole!="")Debug.Log("GREET "+p+" "+j);}
 void SendGreeting(int j){
 if(link!=null&&!link.host){if(seat>=0&&seat<4&&Time.unscaledTime>=gap[seat])link.SendAll("C"+j);}
 else Say(link!=null?seat:aiSeat>=0?aiSeat:state.Active,j);
 chatting=false;}
 void Buddies(float w,float h){
 var g=state;float y=h*.5f-125;
 for(int i=0;i<g.count;i++){
 bool now=i==g.Active;
 float b=y+66*i;
 Rect target=new Rect(12,b-29,151,58);bool over=Over(target);
 Plate(23,b-24,144,48,now?milk:Col(0xfffbf4,.93f));
 Badge(i,46,b,now?26:22,now||over);
 string tag="P"+(i+1)+"  "+g.Title(i);
 Label(81,b-27,tag,g.Title(i).Length>=4?13:15,now?tea:charcoal);
 Label(81,b-6,(i==(link!=null?seat:aiSeat)?"我 · ":"")+Guild.Zones[g.pos[i]],14,slate);
 if(ends[i]>Time.unscaledTime||over){
 string line=ends[i]>Time.unscaledTime?cheers[speech[i]]:"查看 "+district[g.pos[i]];
 Plate(166,b-18,130,36,milk);Mid(166,b-17,130,line,15,navy);}
 if(Tap(target))Zone(g.pos[i]);}
 if(Hot(12,46,y+66*g.count+2,"招呼"))chatting=!chatting;
 if(chatting){
 float b=y+66*g.count-29;
 Panel(84,b,266,137);
 for(int i=0;i<6;i++)if(Btn(96+i%2*123,b+9+i/2*41,117,36,cheers[i]))SendGreeting(i);}
 }
 bool InTeam(Vector2 m)=>m.x<165&&m.y>vh*.5f-158&&m.y<vh*.5f-75+66*state.count||chatting&&m.x<357&&m.y>vh*.5f-156+66*state.count&&m.y<vh*.5f-12+66*state.count;
 void Compass(float w,float h){
 var g=state;
 Paint(new Rect(0,h-239,w,240),Col(0x1c3a43,.85f),shade);
 
 Plate(28,25,211,64,porcelain);Disk(63,57,39,porcelain);Disk(63,57,33,g.Night?Col(0x707fa9):Col(0xebaa71));
 Art(icon[g.Night?11:10],63,57,25,paper);Art(star,63,18,8,gold);
 
 Label(115,26,"第 "+(g.Round/2+1)+" 日",22,charcoal);
 Label(115,54,g.Night?"夜市  ·  停工":"白昼  ·  开市",15,tea);
 float start=w*.5f-345;
 Plate(start,22,690,45,porcelain);
 for(int j=0;j<6;j++){
 float x=start+j*114+4;var r=new Rect(x,25,112,39);bool on=worldMap?j==0:j==zone+1;
 if(on||Over(r)){Plate(x,25,111,39,on?Col(0x4f9184):Col(0xd2ede5));if(on)Art(star,x+12,44,7,milk);}
 Mid(x,27,111,j==0?"全图":district[j-1],17,on?paper:charcoal);
 if(Tap(r)){if(j==0)Map();else Zone(j-1);}}
 Plate(w/2-213,76,426,35,cloud);
 Mid(w/2-210,76,420,"交货  "+g.trades+" / "+g.Goal+"     旺货  "+crops[g.demand[g.Round]]+" +2     兴市  "+Guild.Zones[g.festival[g.Round]]+" +1",15,paper);
 Fill(new Rect(w/2-181,110,362,2),Col(0xaabbd8,.5f));
 Fill(new Rect(w/2-181,110,362f*M.Clamp01((float)g.trades/g.Goal),2),mint);
 if(Hot(7,w-242,43,"账簿"))summary=true;
 if(Hot(8,w-179,43,"规则"))guide=true;
 if(Hot(13,w-116,43,"影音"))settings=true;
 if(Hot(9,w-53,43,"菜单"))confirm=true;}
 void Pilot(float w,float h){
 var g=state;int p=g.Active;int me=link!=null?seat:aiSeat;
 Plate(40,h-140,241,115,Col(0xfffbf4,.95f));
 Badge(p,68,h-84,39,true);
 Label(126,h-135,"P"+(p+1)+"   "+g.Title(p)+"   "+Stage(p),g.Title(p).Length>=4?16:19,tea);
 Label(126,h-102,g.money[p]+" 贯    "+g.merit[p]+" 望",18,charcoal);
 Label(126,h-66,Local?"轮到你了   "+(g.turn%g.count+1)+" / "+g.count:"观局中   你是 P"+(me+1),15,slate);
 for(int i=0;i<g.count;i++)Fill(new Rect(126+36*i,h-70,32,3),g.turn%g.count>=i?Col(0x63b498):Col(0xc8d2c6));
 float cx=w-93;
 if(Hot(14,cx-103,h-88,"复位 H"))Zone(zone);
 var r=new Rect(cx-63,h-143,126,135);bool hot=Over(r);
 Disk(cx,h-91,49,hot?paper:gold);Disk(cx,h-91,47,porcelain);Disk(cx,h-91,43,hot?gold:milk);
 Art(icon[6],cx,h-91,35,navy);Art(star,cx+39,h-125,10,gold);
 ShadowText(cx-67,h-41,134,worldMap?"选区放大":"全图  M",17,paper);
 if(Tap(r)){if(worldMap)Zone(zone);else Map();}}
}
