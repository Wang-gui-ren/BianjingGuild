using UnityEngine;
using System.Linq;
using M=UnityEngine.Mathf;
public partial class River{
 bool worldMap;int hand;Texture2D[] faces=new Texture2D[6];Texture2D corner,coin;
 readonly int[] verbs={1,2,4,3,7,5};
 readonly string[] titles={"营 造","签 契","接 单","加 层","升 本","歇 脚"};
 Color navy=Col(0x31575b),milk=Col(0xfff4d8),mutedGold=Col(0xb18c4e),edge=Col(0xe3bb77);
 string Stage(int p)=>state.rank[p]==0?"一本":state.rank[p]==1?"二本":"三本";
 Texture2D SoftShape(bool circle){
 int w=96;var texture=new Texture2D(w,w,TextureFormat.RGBA32,false);texture.wrapMode=TextureWrapMode.Clamp;
 for(int y=0;y<w;y++)for(int x=0;x<w;x++){
 float a=M.Abs(x-47.5f),b=M.Abs(y-47.5f);float d=circle?M.Sqrt(a*a+b*b)-46.6f:M.Sqrt(M.Pow(M.Max(a-28,0),2)+M.Pow(M.Max(b-28,0),2))-19f;
 texture.SetPixel(x,y,new Color(1,1,1,M.Clamp01(.5f-d)));}
 texture.Apply(false,true);return texture;}
 void SetTable(){
 LoadMeet();corner=SoftShape(false);coin=SoftShape(true);
 for(int i=0;i<6;i++)faces[i]=icon[i];}
 void Paint(Rect r,Color c,Texture map){
 if(!capturing){GUI.color=c;GUI.DrawTexture(r,map);GUI.color=Color.white;return;}
 Begin(map,c,true);Pt(r.x,r.y,Vector2.up);Pt(r.xMax,r.y,Vector2.one);Pt(r.xMax,r.yMax,Vector2.right);Pt(r.x,r.yMax,Vector2.zero);GL.End();}
 readonly System.Collections.Generic.Dictionary<long,Texture2D> pills=new System.Collections.Generic.Dictionary<long,Texture2D>();
 void Plate(float x,float y,float w,float h,Color c){
 int W=M.RoundToInt(w),H=M.RoundToInt(h);if(W<1||H<1)return;
 long key=((long)W<<16)+H;
 if(!pills.TryGetValue(key,out var mask)){
 float scale=M.Min(1,430f/M.Max(1,W));int a=M.Max(4,M.RoundToInt(W*scale)),b=M.Max(4,M.RoundToInt(H*scale));float r=M.Min(M.Min(a,b)*.5f,(H>115?24:22)*scale);
 var pixels=new Color32[a*b];
 for(int j=0;j<b;j++)for(int i=0;i<a;i++){
 float u=M.Max(0,r-M.Min(i+.5f,a-i-.5f)),v=M.Max(0,r-M.Min(j+.5f,b-j-.5f));
 pixels[j*a+i]=new Color32(255,255,255,(byte)(255*M.Clamp01(r+.5f-M.Sqrt(u*u+v*v))));}
 mask=new Texture2D(a,b,TextureFormat.RGBA32,false);mask.wrapMode=TextureWrapMode.Clamp;mask.SetPixels32(pixels);mask.Apply(false,true);pills[key]=mask;}
 Paint(new Rect(x,y,w,h),c,mask);}
 void Disk(float x,float y,float r,Color c){Paint(new Rect(x-r,y-r,r*2,r*2),c,coin);}
 bool Tap(Rect r)=>!capturing&&GUI.Button(r,"",GUIStyle.none);
 bool Over(Rect r)=>!capturing&&r.Contains(Event.current.mousePosition)&&GUI.enabled;
 void Map(){
 chatting=false;worldMap=true;walk=false;hand=0;hover=-1;FreeCursor();dirty=true;selected=-1;}
 int Area(float x){
 int n=0;float best=10000;for(int j=0;j<5;j++){float d=M.Abs(x-Town.Mid(j));if(d<best){best=d;n=j;}}return n;}
 void OpenCard(int op){
 if(!Local)return;
 chatting=false;if(hand==op){hand=0;return;}
 if(op==7||op==5){hand=op;return;}
 bool Match(int i)=>i>=0&&i<24&&(op==1?state.height[i]==0:op==2?i>=12&&state.height[i]>0&&state.owner[i]==-1:op==3?state.owner[i]==state.Active&&state.height[i]<3:i>=12&&state.InUse(i));
 if(!Match(selected)){
 int n=Enumerable.Range(0,24).Where(Match).OrderByDescending(q=>(q/6==zone?4:0)+(state.owner[q]==state.Active?2:0)+(state.kind[q]==state.demand[state.Round]?1:0)).DefaultIfEmpty(-1).First();
 if(n<0){Notify(op==1?"暂时没有空地":op==2?"暂无挂牌店铺，先打出营造牌":op==3?"暂无能加层的自家产业":"门店余量已用完，下一时段再来");return;}
 Zone(n/6);Select(n);}
 job=op;hand=op;Supply();}
 readonly float[] rise=new float[6];readonly int[] sealDye={0x489e91,0xd78b74,0x729db5,0x9c92bf,0xd29866,0xc5879a};
 void PaintHand(float w,float h){
 var g=state;int p=g.Active;
 for(int j=0;j<6;j++){
 int op=verbs[j];float x=w*.5f-315+126*j;bool picked=hand==op;
 bool blocked=(op==7&&g.rank[p]>=2)||g.Night&&(op==7||op==1||op==3);
 bool recommended=hand==0&&selected>=0&&job==op&&!blocked&&Local;
 Rect hit=new Rect(x-57,h-160,114,152);bool high=Over(hit);
 float lift=picked?17:high?12:recommended?5:0;
 if(!capturing&&Event.current.type==EventType.Repaint)rise[j]=M.Lerp(rise[j],lift,1-M.Exp(-Time.unscaledDeltaTime*19));
 float y=h-96-(capturing?lift:rise[j]);
 bool lit=picked||high||recommended;Color c=Col(sealDye[j]);
 Disk(x,y+3,47,Col(0x644c4e,.26f));Disk(x,y,45,lit?gold:Col(0xfff9e9,.88f));
 Disk(x,y,42,lit?milk:Col(0xfff7ea));Disk(x,y,38,blocked||!Local?Col(0x98a4a6):lit?c:Color.Lerp(c,navy,.14f));
 Art(icon[j],x,y,32,blocked?hint:paper);
 Disk(x-34,y-29,13,lit?gold:milk);
 Mid(x-48,y-46,28,(j+1).ToString(),15,navy);
 if(lit){Art(star,x+33,y-31,13,gold);Art(star,x+41,y-15,5,paper);}
 ShadowText(x-58,y+42,116,titles[j].Replace(" ",""),19,lit?gold:paper);
 if(high){
 string label=blocked?(op==7&&g.rank[p]==2?"已满级":"夜间停工"):op==1?"建田 · 造铺":op==2?"买铺开业":op==4?"送货分账":op==3?"余量 +1":op==7?g.Cost(7,0)+" 贯":"补给 +3 贯";
 Plate(x-54,y-82,108,31,ink);Mid(x-54,y-84,108,label,14,blocked?hint:gold);}
 if(Tap(hit))OpenCard(op);
 }}
 void Market(float w,float h){
 var g=state;int p=g.Active;Compass(w,h);
 if(worldMap)Atlas(w,h);
 else if(zone!=4){
 for(int i=zone*6;i<zone*6+6;i++){
 Vector2 s=LabelPoint(i);if(s.y<148||s.x>w-64||s.x<64||s.y>h-198)continue;
 bool active=i==selected||i==hover;float a=s.x-62,b=s.y-19;
 bool vacant=g.height[i]==0;
 Color bg=active?milk:Col(0x365558,.85f);
 float width=vacant?96:124;
 a=s.x-width/2;b=s.y-17;
 Plate(a,b,width,34,bg);
 Disk(a+16,b+17,14,active?navy:g.owner[i]>=0?palette[g.owner[i]]:Col(0x527674));
 Mid(a+1,b,30,(i%6+1).ToString(),15,active?gold:paper);
 Mid(a+31,b,width-36,g.Label(i)+(vacant?" ＋":g.owner[i]==-1?" 挂牌":" "+(g.height[i]-g.used[i])+"/"+g.height[i]),15,active?navy:paper);
 if(active)Art(star,s.x,b+38,8,gold);}
 for(int j=0;j<g.count;j++)if(g.pos[j]==zone){
 var s=cam.WorldToScreenPoint(pawn[j].transform.position+Vector3.up*2.61f);
 float a=s.x/scale,b=(Screen.height-s.y)/scale;
 if(a<32||a>w-32||b<138||b>h-214||s.z<=0)continue;
 Disk(a,b,18,j==p?gold:milk);Disk(a,b,15,palette[j]);Mid(a-18,b-18,36,"P"+(j+1),13,paper);}}
 else{Plate(w*.5f-231,h-268,462,48,ink);Mid(w*.5f-231,h-262,462,"最后一夜全城达标后，在宣德楼前竞标。",17,paper);}
 Pilot(w,h);
 PaintHand(w,h);
 Buddies(w,h);
 if(hand!=0&&Local)CardInfo(w,h);
 else if(!worldMap&&Local){
 string msg=lesson&&g.turn==1?"点「签契」买下虹桥 3 号食店":lesson&&g.turn==4?"点「接单」选择郊野 3、河埠 2":g.turn==0?"点选地块，再选下方行动。确认后结束本手。":g.news;
 Plate(w*.5f-214,h-253,428,42,cloud);Mid(w*.5f-214,h-250,428,msg,16,milk);}
 }
 void Atlas(float w,float h){
 for(int j=0;j<5;j++){
 var s=cam.WorldToScreenPoint(P(Town.Mid(j),.3f,Town.Road(Town.Mid(j))));
 float a=s.x/scale,b=(Screen.height-s.y)/scale;
 float y=b-149;Fill(new Rect(a-1,y+41,2,82),gold);Disk(a,y+126,5,gold);
 if(Btn(a-74,y,148,43,district[j],zone==j)){Zone(j);return;}
 if(j==4)continue;
 string names=string.Join(" ",Enumerable.Range(0,state.count).Where(q=>state.pos[q]==j).Select(q=>"P"+(q+1)));
 if(names!=""&&b+126<h-183){Plate(a-66,b+82,132,40,ink);Mid(a-66,b+85,132,names,16,gold);}}
 Plate(w*.5f-213,h-253,426,46,ink);Mid(w/2-213,h-248,426,"点街区或滚轮拉近   ·   每区六格，宫前竞标",16,paper);}
 void CardInfo(float w,float h){
 float x=w-357;int p=state.Active;
 Panel(x,145,336,529);
 int k=System.Array.IndexOf(verbs,hand);
 Art(icon[k],x+39,174,21,tea);Label(x+69,158,titles[k],23,tea);
 if(Btn(x+251,153,69,37,"收起")){hand=0;return;}
 if(hand!=5&&hand!=7){Details(x+17,h);return;}
 bool rest=hand==5;
 Disk(x+168,305,82,gold);Disk(x+168,305,80,milk);Disk(x+168,305,72,Col(sealDye[k]));Art(faces[k],x+168,305,61,paper);Art(star,x+229,248,17,gold);
 Label(x+21,414,rest?"留在原地，歇脚一手":Stage(p)+(state.rank[p]==0?"  →  二本":state.rank[p]==1?"  →  三本":"  ·  已满级"),24,charcoal,true);
 Label(x+21,465,rest?"现钱 +3 贯，车票和路引各 +1":state.rank[p]==0?"解锁产业三阶，亲自跑单多得 1 贯":"亲自跑单的额外收入提升至 2 贯",16,slate);
 Label(x+21,504,rest?"车票 "+state.coach[p]+"     路引 "+state.pass[p]:"日间行动    消耗 "+state.Cost(7,0)+" 贯",16,slate);
 string err=state.Error(hand,0);
 if(err==""){
 Label(x+21,549,rest?"补给后轮到下一位玩家":"立即得 "+(state.rank[p]+1)+" 望，本手结束",16,tea);
 if(Btn(x+17,612,302,48,rest?"确认  ·  歇脚":"确认  ·  升本",true))Act(hand);}
 else Label(x+21,598,err,17,tea);}
}
