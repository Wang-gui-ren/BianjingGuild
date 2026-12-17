using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
using M=UnityEngine.Mathf;
public partial class Town{
 public Material wood,water; System.Random rng=new System.Random(241);
 List<V> verts=new List<V>();List<Color32> colors=new List<Color32>();List<int> ids=new List<int>();
 Matrix4x4 T=Matrix4x4.identity;
 static V P(float x,float y,float z){return new V(x,y,z);}
 const int red=0xbb412a,beam=0x61354a,oak=0xb95836,stone=0xbcb4af,wall=0xffedc9,dark=0x223762,tile=0x1b5363,gold=0xf8b856,glow=0xffa02c;
 public static int[] tones={0x25b39e,0xef5540,0x6566ce};
 float U(float a,float b){return a+(b-a)*(float)rng.NextDouble();}
 int I(int n){return rng.Next(n);}
 int Pick(params int[] a){return a[I(a.Length)];}
 static Color32 C(int col,float light,int a){return new Color32((byte)M.Min(255,((col>>16)&255)*light),(byte)M.Min(255,((col>>8)&255)*light),(byte)M.Min(255,(col&255)*light),(byte)a);}
 void Q(V a,V b,V c,V d,Color32 tint){
 int n=verts.Count;verts.Add(a);verts.Add(b);verts.Add(c);verts.Add(d);for(int j=0;j<4;j++)colors.Add(tint);
 ids.Add(n);ids.Add(n+1);ids.Add(n+2);ids.Add(n);ids.Add(n+2);ids.Add(n+3);}
 void B(float x,float y,float z,float w,float h,float l,int m,int mode=68){Box(P(x,y,z),P(w*.5f,0,0),P(0,h*.5f,0),P(0,0,l*.5f),m,mode);}
 void Box(V o,V x,V y,V z,int m,int mode){
 o=T.MultiplyPoint3x4(o);x=T.MultiplyVector(x);y=T.MultiplyVector(y);z=T.MultiplyVector(z);
 float l=U(.978f,1.02f);Color32 a=C(m,l,mode),b=C(m,l*.958f,mode),c=C(m,l*.69f,mode);
 V A=o-x-y-z,B=o+x-y-z,D=o-x+y-z,E=o+x+y-z,F=o-x-y+z,G=o+x-y+z,H=o+x+y+z,J=o-x+y+z;
 Q(A,D,E,B,a);Q(F,G,H,J,a);Q(B,E,H,G,b);Q(F,J,D,A,b);Q(D,J,H,E,a);Q(A,B,G,F,c);}
 void L(V a,V b,float w,int m,float h=0,int mode=68){
 V d=b-a;V u=V.Cross(V.up,d).normalized;if(u.sqrMagnitude<.1f)u=V.right;V v=V.Cross(d,u).normalized;
 Box((a+b)*.5f,u*w*.5f,v*(h==0?w:h)*.5f,d*.501f,m,mode);}
 GameObject Bake(string name,Material mat=null){
 var go=new GameObject(name);var mesh=new Mesh();mesh.name=name;mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
 mesh.SetVertices(verts);mesh.SetColors(colors);mesh.SetTriangles(ids,0);mesh.RecalculateNormals();mesh.RecalculateBounds();if(Application.isPlaying)mesh.UploadMeshData(true);
 go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=mat??wood;
 verts.Clear();colors.Clear();ids.Clear();T=Matrix4x4.identity;return go;}
 void At(float x,float y,float z,float yaw=0,float scale=1){T=Matrix4x4.TRS(P(x,y,z),Quaternion.Euler(0,yaw,0),V.one*scale);}
 public Town(){wood=new Material(Resources.Load<Shader>("Timber"));
 water=new Material(Resources.Load<Shader>("River"));}
 public static float Bend(float z){return z>11?M.Min(13,(z-11)*.49f):z< -14?M.Max(-14,(z+14)*.48f):0;}
 public static float Height(float x){return M.Abs(x)<7.25f?.13f+2.05f*(1-x*x/52.57f):.13f;}
 public static float Mid(int zone){return new float[]{-40,-15,15,43,70}[zone];}
 public static float Road(float x){return x>22?M.Min(5,(x-22)*.665f):x< -49?M.Sin((x+49)*.16f)*3.3f:0;}
 public static V Lot(int i){float x=Mid(i/6)+(i%3-1)*5.45f;return P(x,.16f,Road(x)+(i%6<3?-1:1)*5.6f);}
 void Quad(V a,V b,V c,V d,int m,int alpha=68,bool flip=false){
 V A=T.MultiplyPoint3x4(a),B=T.MultiplyPoint3x4(b),C1=T.MultiplyPoint3x4(c),D=T.MultiplyPoint3x4(d);
 Q(A,B,C1,D,C(m,U(.973f,1.02f),alpha));if(flip)Q(A,D,C1,B,C(m,.72f,alpha));}
 void Rod(V p,V q,float r,int m,int sides=8,float tip=-1,int alpha=65){
 V dir=(q-p).normalized,u=V.Cross(dir,M.Abs(dir.y)<.96?V.up:V.right).normalized,v=V.Cross(dir,u);
 if(tip<0)tip=r;
 for(int j=0;j<sides;j++){float a=j*6.283185f/sides,b=(j+1)*6.283185f/sides;
 V A=M.Cos(a)*u+M.Sin(a)*v,B=M.Cos(b)*u+M.Sin(b)*v;
 Quad(p+r*A,p+r*B,q+tip*B,q+tip*A,m,alpha);
 if(tip>0)Quad(q,q+tip*A,q+tip*B,q,m,alpha);}
 }
 void Orb(V p,V r,int m,int N=8,int alpha=63,bool leaves=false){
 V[] last=new V[N];int rows=N/2;
 for(int j=0;j<=rows;j++){float f=j*M.PI/rows;var line=new V[N];
 for(int k=0;k<N;k++){float a=k*2*M.PI/N;line[k]=p+V.Scale(r,P(M.Cos(a)*M.Sin(f),M.Cos(f),M.Sin(a)*M.Sin(f)))*(leaves?U(.78f,1.22f):1);}
 if(j>0)for(int k=0;k<N;k++){int l=(k+1)%N;Quad(last[k],last[l],line[l],line[k],m,alpha);}
 last=line;}}
 void Light(float x,float y,float z,float s=1){
 Orb(P(x,y,z),P(.201f,.276f,.201f)*s,0xf88127,10,255);
 for(int j=-1;j<2;j+=2)Rod(P(x,y+.222f*j*s,z),P(x,y+.285f*j*s,z),.119f*s,red,8);
 L(P(x,y-.22f*s,z),P(x,y-.47f*s,z),.042f*s,red);}
 void Roof(float y,float w,float d,float height,int col,int detail){
 float r=w-d;
 for(int face=0;face<4;face++){
 int j=face%2==0?-1:1;float k=face<2?r:0,radius=k+d;
 V Pt(float t,float u,float dy=0){
 float f=M.Clamp01((M.Abs(u)-k)/d);
 float h=y+height*(.324f*f*f*f+.66f*(1-t)*(1-t)+.34f*(1-t))+dy;
 return face<2?P(u,h,j*t*d):P(j*(t*d+r),h,u);}
 int num=M.Max(4,M.RoundToInt(radius/(detail==0?.48f:.316f)));
 float step=radius/num;int parts=detail==0?3:6;
 for(int a=-num;a<num;a++){
 float u=step*(a+.5f);
 for(int m=0;m<parts;m++){float x=m/(float)parts,x1=(m+1f)/parts;
 float lo=M.Clamp(u-step*.5f,-k-d*x,k+d*x),hi=M.Clamp(u+step*.5f,-k-d*x,k+d*x);
 float l=M.Clamp(u-step*.5f,-k-d*x1,k+d*x1),h=M.Clamp(u+step*.5f,-k-d*x1,k+d*x1);
 if(h-l<=0)continue;
 Quad(Pt(x,lo),Pt(x,hi),Pt(x1,h),Pt(x1,l),col,163,true);
 if(detail>0&&x1>=(M.Abs(u)-k)/d)L(Pt(M.Max(x,(M.Abs(u)-k)/d),u,.028f),Pt(x1,u,.028f),.058f,0x367679,.052f,158);}
 V p=Pt(1,u,-.09f);B(p.x,p.y,p.z,step*1.08f,.16f,step*1.08f,beam);
 L(Pt(1,u-step*.5f,-.17f),Pt(1,u+step*.5f,-.17f),.079f,0xbf7e35);
 if(detail>1&&face<2)Rod(P(p.x,p.y+.075f,p.z),P(p.x,p.y+.075f,p.z+.149f*j),.053f,gold,6,.057f,163);}
 if(face<2)for(int i=-1;i<2;i+=2){
 for(int m=0;m<9;m++){float a=m/9f,b=(m+1)/9f;L(Pt(a,i*(k+d*a),.09f),Pt(b,i*(k+d*b),.09f),.142f,detail>0?0xc98943:0x394865);}
 V pt=Pt(1,i*w,.11f);
 if(detail>0){V end=pt+P(.31f*i,.43f,.27f*j);
 Rod(pt,end,.132f,gold,8,.029f);
 L(pt,pt-V.up*.47f,.033f,gold);Rod(pt-V.up*.62f,pt-V.up*.46f,.132f,gold,8,.055f);
 L(pt-V.up*.62f,pt-V.up*.88f,.046f,red);}
 Rod(pt,pt+P(.14f*i,.189f,.12f*j),.116f,detail==2?gold:dark,7,.024f);}
 }
 B(0,y+height+.094f,0,2*r+.2f,.201f,.18f,dark);Rod(P(-r-.23f,y+height+.218f,0),P(r+.23f,y+height+.218f,0),.108f,gold);
 for(int s=-1;s<=1;s+=2)Rod(P(r*s,y+height+.1f,0),P((r+.3f)*s,y+height+.57f,0),.17f,gold,8,.038f);
 }
 void Person(float x,float y,float z,float a,int col){
 At(x,y,z,a,U(.925f,1.063f));int type=I(5),skin=Pick(0xb18465,0xbc9475,0xb78762,0xc09876);int shade=0x28221e;
 int hem=Pick(0x4e4232,0x352e29,0x3e4541);
 float lean=U(-.066f,.066f);
 V[] last=null;
 void Ring(float y1,float w,float d1,float offset,int color,int folds=0,float bow=0){
 const int S=24;
 V[] row=new V[S];
 for(int j=0;j<S;j++){
 float f=j*M.PI/12;float r=1+folds*.015f*(M.Sin(f*8)+.63f*M.Sin(f*11));
 row[j]=P(w*M.Sin(f)*r,y1,offset-d1*M.Cos(f)*r-bow*M.Pow(M.Max(0,M.Cos(f)),6));}
 if(last!=null)for(int j=0;j<S;j++){int k=(j+1)%S;Quad(last[j],row[j],row[k],last[k],color,108);}
 last=row;}
 for(int j=-1;j<2;j+=2){
 float shift=j*lean;
 Orb(P(.087f*j,.05f,shift-.044f),P(.067f,.044f,.131f),shade,10,107);
 Rod(P(.087f*j,.062f,shift),P(.08f*j,.408f,shift),.054f,hem,9,.081f,108);}
 Ring(.132f,.197f,.182f,0,hem,4);Ring(.164f,.198f,.18f,0,hem,4);Ring(.37f,.18f,.165f,.007f,col,4);Ring(.664f,.163f,.149f,0,col,3);
 Ring(.839f,.148f,.127f,0,col,1);Ring(.866f,.15f,.13f,0,hem);Ring(.904f,.146f,.121f,0,hem);
 Ring(.986f,.155f,.13f,-.006f,col,2);Ring(1.127f,.171f,.125f,-.005f,col,1);Ring(1.237f,.18f,.11f,0,col);
 Ring(1.284f,.149f,.092f,-.008f,col);Ring(1.309f,.075f,.073f,-.011f,col);
 Ring(1.386f,.06f,.064f,-.014f,skin);
 L(P(-.073f,1.305f,-.048f),P(.008f,1.166f,-.156f),.03f,0xb9aa89,.016f,108);
 L(P(.081f,1.297f,-.06f),P(.004f,1.159f,-.155f),.031f,0x8a785c,.014f,108);
 L(P(.008f,1.164f,-.154f),P(.149f,.931f,-.068f),.021f,hem,.017f,108);
 for(int j=-1;j<=1;j+=2){
 V shoulder=P(.156f*j,1.218f,0),elbow=P(.218f*j,1.002f,.022f+j*lean);
 bool folded=type%2==0;
 V wrist=folded?P(.085f*j,.931f,-.197f):P(.22f*j,.797f,-.091f+j*lean*.8f);
 Orb(shoulder,P(.082f,.077f,.087f),col,10,108);
 Rod(shoulder,elbow,.083f,col,12,.091f,108);
 Orb(elbow,P(.097f,.104f,.092f),col,10,108);
 Rod(elbow,wrist,.098f,col,12,.112f,108);
 V dir=(wrist-elbow).normalized;
 Rod(wrist,wrist+dir*.021f,.113f,hem,12,.111f,108);
 Orb(wrist+dir*.038f,P(.036f,.067f,.047f),skin,8,107);}
 last=null;
 Ring(1.341f,.036f,.04f,-.074f,skin);Ring(1.366f,.064f,.077f,-.045f,skin);
 Ring(1.422f,.085f,.099f,-.028f,skin,0,.009f);
 Ring(1.468f,.091f,.107f,-.023f,skin);Ring(1.523f,.092f,.103f,-.023f,skin);
 Ring(1.566f,.091f,.103f,-.019f,skin);Ring(1.621f,.065f,.078f,-.01f,shade);Ring(1.637f,.001f,.001f,0,shade);
 Orb(P(0,1.548f,.015f),P(.103f,.105f,.11f),shade,14,108);
 for(int j=-1;j<=1;j+=2){
 Orb(P(.091f*j,1.444f,-.006f),P(.013f,.026f,.014f),skin,8,108);
 L(P(.019f*j,1.468f,-.13f),P(.053f*j,1.472f,-.112f),.006f,shade,.005f,108);
 L(P(.014f*j,1.487f,-.131f),P(.059f*j,1.495f,-.11f),.009f,shade,.005f,108);
 L(P(.086f*j,1.561f,-.06f),P(.092f*j,1.457f,-.04f),.019f,shade,.013f,108);}
 Rod(P(0,1.421f,-.143f),P(0,1.481f,-.123f),.013f,skin,9,.007f,108);
 L(P(-.021f,1.397f,-.132f),P(.021f,1.397f,-.132f),.005f,0x693f32,.006f,108);
 if(type==0||type==3){Rod(P(0,1.355f,-.093f),P(0,1.39f,-.083f),.044f,shade,12,.055f,108);}
 if(type<2){Rod(P(0,1.55f,-.014f),P(0,1.681f,.025f),.123f,shade,16,.089f,108);L(P(0,1.588f,.119f),P(.052f,1.322f,.174f),.074f,shade,.023f,108);}
 else if(type==2){Rod(P(0,1.546f,-.02f),P(0,1.743f,.03f),.323f,0x927451,24,.044f,107);}
 else Orb(P(0,1.658f,.049f),P(.047f,.067f,.051f),shade,10,108);}

 public GameObject Pawn(int i,int tone){Person(0,0,0,0,tone);At(0,0,0);Rod(P(0,0,0),P(0,.18f,0),.646f,tone,24,.61f,108);Rod(P(0,.18f,0),P(0,.226f,0),.624f,gold,24,.628f,108);Rod(P(0,.226f,0),P(0,.247f,0),.556f,tone,24,.546f,108);return Bake("行会代表 "+i);}
 public GameObject BuildLot(int i,Guild g){
 At(0,0,0);int n=g.height[i];int kind=g.kind[i];var prev=rng;rng=new System.Random(i*181+kind*42+1);
 if(n==0){
 B(0,.052f,0,5.22f,.088f,4.98f,i<6?0x867745:0x9f9380,87);
 for(int u=-1;u<=1;u+=2)for(int v=-1;v<=1;v+=2){B(u*2.13f,.117f,v*2.32f,.67f,.059f,.065f,gold);B(u*2.42f,.119f,v*2,.067f,.057f,.72f,gold);}}
 else if(i<6){
 B(0,.113f,0,5.21f,.212f,5.04f,0x6e5334);
 for(int k=0;k<14;k++)for(int a=0;a<7;a++){float x=(k-6.5f)*.34f,z=(a-3)*.656f;
 Rod(P(x,.16f,z),P(x+U(-.115f,.11f),.43f+.149f*n,z),.19f,kind==0?Pick(0xc49e42,0xe5be58,0xaa8634):0x639049,4,.061f);}
 if(kind==1)for(int j=-1;j<2;j++)for(int k=-1;k<2;k++) {Rod(P(j*1.49f,0,k*1.54f),P(j*1.49f,1.48f,k*1.54f),.08f,oak);Orb(P(j*1.49f,1.42f,k*1.54f),P(.86f,.73f,.745f),0x6bb744,8,93,false);}
 for(int s=-1;s<=1;s+=2){
 B(0,.51f,2.34f*s,5,.077f,.079f,oak);for(int j=-4;j<=4;j++)B(j*.611f,.39f,2.34f*s,.078f,.81f,.081f,beam);}
 }else if(i<12){
 for(int k=0;k<19;k++)B((k-9)*.267f,.074f,0,.257f,.15f,5,oak,169);
 for(int s=-1;s<=1;s+=2)for(int l=-1;l<=1;l+=2)Rod(P(s*2,.04f,l*1.65f),P(s*2,2.57f,l*1.65f),.137f,beam);
 Roof(2.66f,2.57f,2.04f,1.06f,tile,1);
 for(int k=0;k<4*n;k++)Rod(P(k%4-1.5f,.225f,k/4-1),P(k%4-1.5f,1.036f,k/4-1),.425f,Pick(0xad7740,0xcf8b45,0x925832),12);
 Light(-1.5f,1.83f,-1.84f);}
 else if(g.owner[i]==-1){
 for(int a=-1;a<2;a+=2)for(int j=-1;j<2;j+=2){Rod(P(a*2,0,j*1.91f),P(a*2,2.5f,j*1.91f),.116f,oak);L(P(a*2,2.32f,j*1.91f),P(-a*2,2.32f,j*1.91f),.141f,beam);L(P(a*2,2.33f,j*1.91f),P(a*2,2.33f,-j*1.91f),.151f,beam);}
 L(P(-2,.13f,1.9f),P(2,2.31f,1.9f),.11f,oak);
 for(int q=-3;q<=3;q++)L(P(q*.602f,2.41f,-2.17f),P(q*.602f,2.75f,.24f),.62f,kind==0?0x9d4e39:0x416578,.057f);}
 else House(kind==0?1:2,n,2);
 rng=prev;for(int k=-1;k<=1;k+=2){
 B(k*2.627f,.128f,0,.092f,.133f,5.15f,0x674629);
 B(k*2.61f,.205f,0,.038f,.018f,5.15f,0xc8974b,108);
 B(0,.128f,k*2.54f,5.31f,.133f,.089f,0x674629);
 B(0,.202f,k*2.53f,5.31f,.022f,.031f,0xc8974b,108);}
 var o=Bake("产业 · "+Guild.Zones[i/6]+i);o.transform.position=Lot(i);if(i%6<3)o.transform.rotation=Quaternion.Euler(0,180,0);return o;}

 static int[][] signs={new int[]{0,0,114912,2097148,2097148,131040,57024,16128,65408,127968,1040888,2071806,990268,1048572,262128,106016,236656,498808,991166,921548,3968,0},new int[]{0,8,2097116,2097144,121912,55344,1048448,1048460,1040286,974780,1040272,1036160,1019832,920504,1048504,1048504,918460,918428,1048476,1048476,918428,0},new int[]{0,0,48,1048376,1048376,948060,1048556,1048574,943998,1048380,1048376,919324,1047548,1047548,1022860,1047520,1047550,1022974,1016256,491904,0,0},new int[]{0,224,1047776,1048032,1048028,917980,917532,917532,917532,917532,917532,917532,917532,917532,917532,917532,917532,917532,983068,1044508,520220,258076},new int[]{0,0,12288,30744,28796,2097144,2097024,2096908,30748,30844,260152,1046528,1013776,948280,30776,30776,30748,30748,30750,30732,0,0},new int[]{0,7680,7680,2097150,2097150,1048572,524280,524280,524280,458808,458808,524280,524280,262128,105568,253168,498808,990268,925214,270284,3968,1920}};
 void Mark(int id,float x,float y,float z,float size,int facing){
 float k=size/22;
 for(int a=0;a<22;a++)for(int b=0;b<22;b++){
 int start=b;while(b<22&&(signs[id][a]&(1<<b))!=0)b++;
 if(b>start)B(x-facing*((b+start)*.5f-11)*k,y+(10.5f-a)*k,z,(b-start)*k,k+.0009f,.018f,wall,255);
 }}
 void Floor(float y,int type,int detail,bool upper=false){
 int accent=tones[type];
 B(0,y+.12f,0,4.64f,.22f,4.23f,stone,142);
 B(0,y+1.29f,.08f,4.05f,2.36f,3.63f,type==1?0xbca17b:wall,119);
 for(int s=-1;s<=1;s+=2){
 B(0,y+.43f,1.9f*s,4.22f,.5f,.15f,oak);
 for(int u=-5;u<=5;u++)B(u*.36f,y+.429f,2.001f*s,.348f,.503f,.067f,u==type?0x85745a:beam,u==type?217:68);
 if(!upper){
 for(int j=-2;j<=2;j++){
 B(2.068f*s,y+.32f,j*.76f,.16f,.347f,.749f,stone,171);
 B(2.056f*s,y+1.41f,j*.766f,.075f,1.87f,.761f,wall,119);}
 B(2.109f*s,y+2.234f,0,.147f,.154f,3.986f,beam);
 B(2.156f*s,y+.58f,1.286f,.081f,.427f,.638f,stone,124);}
 
 B(2.02f*s,y+.35f,0,.17f,.4f,3.98f,0x6a6252);
 B(2.046f*s,y+1.51f,0,.12f,.9f,2.5f,beam);
 for(int k=-3;k<=3;k++){B(2.115f*s,y+1.5f,k*.33f,.085f,.66f,.245f,0xcd995f,k%3==0?255:64);}
 for(int a=-1;a<=1;a++){
 float x=a*1.32f;
 B(x,y+1.29f,s*1.94f,1.17f,1.88f,.13f,beam);
 if(a!=0||s>0||upper){
 B(x,y+1.44f,s*2.008f,1.04f,1.1f,.05f,0xc9955b,(a==1||upper)&&U(0,1)>.29f?255:64);
 for(int i=-2;i<=2;i++)B(x+i*.205f,y+1.46f,s*2.056f,.048f,1.16f,.056f,beam);
 B(x,y+1.67f,s*2.061f,1.05f,.05f,.053f,oak);
 }else{B(x,y+1.21f,-2.03f,.95f,1.85f,.105f,dark);B(.31f,y+1.14f,-2.12f,.39f,1.81f,.086f,oak);
 for(int l=-1;l<=1;l++){
 B(.313f,y+1.151f+l*.68f,-2.179f,.411f,.081f,.029f,beam,207);
 for(int k=0;k<3;k++)B(.179f+k*.116f,y+1.15f+l*.68f,-2.197f,.027f,.028f,.022f,beam,207);}
 B(.19f,y+.611f,-2.18f,.133f,.453f,.046f,oak,217);
 B(.14f,y+1.07f,-2.211f,.059f,.164f,.038f,gold,207);}
 }
 for(int k=0;k<4;k++){
 float x=-2.04f+1.36f*k;
 Rod(P(x,y+.18f,s*2.069f),P(x,y+2.54f,s*2.069f),.104f,detail==2?red:beam,8);
 Rod(P(x,y+.151f,s*2.069f),P(x,y+.361f,s*2.069f),.174f,stone,10,.146f,171);
 Rod(P(x,y+.36f,s*2.069f),P(x,y+.436f,s*2.069f),.122f,beam,10,.122f,207);
 Rod(P(x,y+2.193f,s*2.069f),P(x,y+2.247f,s*2.069f),.117f,beam,9,.118f,207);
 if(detail>0){L(P(x,y+1.981f,s*2.061f),P(x+.32f,y+2.34f,s*2.06f),.079f,oak);L(P(x,y+1.981f,s*2.061f),P(x-.32f,y+2.34f,s*2.06f),.079f,oak);}
 if(detail>0){B(x,y+2.27f,s*2.088f,.38f,.14f,.32f,oak);B(x,y+2.39f,s*2.089f,.52f,.12f,.49f,beam);}
 }
 B(0,y+2.38f,s*2.089f,4.51f,.18f,.21f,red);
 if(detail>0)for(int u=-8;u<=8;u++){
 B(u*.26f,y+2.509f,s*2.24f,.102f,.134f,.462f,oak);
 B(u*.26f,y+2.472f,s*2.471f,.072f,.065f,.023f,beam,207);}
 }
 B(0,y+2.55f,0,4.76f,.17f,4.51f,beam);
 if(detail>0){
 if(upper){B(0,y+.94f,-2.31f,4.73f,.098f,.107f,red);for(int i=-8;i<=8;i++)B(i*.27f,y+.57f,-2.31f,.058f,.69f,.06f,oak);}
 else{
 for(int i=-6;i<=6;i++)L(P(i*.325f,y+1.79f,-2.56f),P(i*.325f,y+2.22f,-2.11f),.337f,i%6==0?0xcdba97:accent,.027f,107);
 B(-1.33f,y+.71f,-2.28f,1.36f,.84f,.5f,oak);
 for(int i=0;i<10;i++)B(U(-1.86f,-.81f),y+1.21f,-2.37f,U(.105f,.23f),U(.14f,.28f),.25f,Pick(accent,wall,gold));}
 if(type==1&&!upper&&detail>=1){
 for(int g=0;g<3;g++){float xx=1.32f+.041f*g;
 B(xx,y+.55f+g*.43f,-2.249f,.756f-g*.146f,.434f,.447f,stone,225);}
 Rod(P(1.364f,y+1.711f,-2.246f),P(1.364f,y+2.372f,-2.246f),.14f,beam,9,.116f,207);
 B(1.392f,y+2.38f,-2.199f,.708f,.222f,.133f,dark,225);}
 B(0,y+2.22f,-2.318f,1.4f,.441f,.09f,dark);
 for(int j=-1;j<=1;j++)B(j*.3f,y+2.22f,-2.372f,.165f,.185f,.026f,gold);
 Light(1.82f,y+1.49f,-2.412f,.9f);
 L(P(1.83f,y+.67f,-2.42f),P(1.83f,y+2.9f,-2.42f),.065f,beam);
 B(1.733f,y+1.32f,-2.543f,.614f,.96f,.051f,accent);Mark(type,1.733f,y+1.34f,-2.585f,.60f,-1);
 }
 }
 void House(int t,int n,int d){if(d>=1&&t==1){
 float top=n*2.62f+.79f;
 B(1.45f,top+.22f,.15f,.46f,1.548f,.488f,stone,124);
 B(1.45f,top+.931f,.15f,.571f,.21f,.571f,beam,225);
 B(1.45f,top+1.046f,.15f,.351f,.054f,.377f,dark,225);}
 int glaze=t==1?0x1f616d:t==2?0x2e4770:0x216659;
 if(d==0&&T.m03< -24)glaze=t==0?0xcc5737:0xd79137;
 for(int i=0;i<n;i++){
 float f=2.62f*i;Floor(f,t,d,i>0);
 if(d>0&&i>0)Balcony(f,glaze);
 if(d>0&&i==0)Silk(t);}
 float y=n*2.62f;
 Roof(y,2.68f,2.47f,t==0?1.23f:1.56f,glaze,d);
 if(d>0&&t==2){B(0,y+1.39f,0,2.58f,.64f,1.56f,red);B(0,y+1.48f,0,2.72f,.18f,1.64f,gold);Roof(y+1.68f,1.83f,1.21f,.77f,tile,1);}
 }
 void Bridge(){
 At(0,0,0);
 for(int i=-29;i<=29;i++){
 float x=i*.25f,h=Height(x);
 B(x,h-.108f,0,.248f,.218f,5.06f,Pick(0x864c2f,0x945537,0x71402a),i%16==0?217:177);
 for(int j=-1;j<=1;j+=2){B(x,h+.01f,j*1.96f,.038f,.022f,.056f,dark,207);if(i%3==0)B(x,h-.078f,j*2.548f,.15f,.21f,.061f,beam,207);}
 for(int j=-1;j<=1;j+=2){
 B(x,h-.26f,j*2.38f,.25f,.27f,.275f,beam);
 if(i%2==0){B(x,h+.523f,2.364f*j,.121f,1.08f,.123f,oak);B(x,h+1.08f,2.364f*j,.167f,.132f,.165f,gold);
 if(i<28)for(int a=1;a<=2;a++)L(P(x,h+.45f*a,2.364f*j),P(x+.5f,Height(x+.5f)+a*.45f,2.364f*j),.089f,red);}
 }}
 for(int j=-1;j<=1;j+=2){
 for(int k=-4;k<=4;k++){
 float z=k*.542f;
 L(P(j*7,-.55f,z),P(j*.51f,1.94f,z),.26f,oak);
 L(P(j*6,-.79f,z),P(-j*1.83f,1.72f,z),.3f,beam);
 L(P(j*4.79f,1.02f,z),P(-j*.91f,1.86f,z),.23f,oak);}
 for(int k=-1;k<=1;k+=2){
 B(6.98f*j,1.34f,k*2.34f,.178f,2.78f,.183f,beam);Light(j*6.98f,2.54f,k*2.34f,1.52f);
 }}
 for(int j=-4;j<=4;j++){B(j*1.25f,1.02f-j*j*.051f,0,.19f,.261f,4.98f,oak);}
 Bake("编木叠梁 · 虹桥");
 }
 void Booth(float x,float y,float z,float a,int col){
 At(x,y,z,a,.84f);
 for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)B(i*1.013f,1.05f,j*.593f,.076f,2.13f,.071f,beam);
 for(int k=-4;k<=4;k++)L(P(k*.286f,1.98f,-.824f),P(k*.286f,2.33f,.882f),.289f,k%7==0?wall:col,.039f,107);
 B(0,.65f,-.398f,2.13f,.764f,.685f,oak);
 for(int i=-2;i<=2;i++){
 B(i*.41f,1.04f,-.398f,.382f,.164f,.57f,0xd9b881);
 for(int k=0;k<6;k++)Orb(P(i*.41f+U(-.118f,.118f),1.19f,U(-.62f,-.21f)),P(.081f,.092f,.081f),Pick(red,gold,0x738032),5,107);}
 Light(-.94f,1.56f,-.76f,.87f);}
 void Ship(float x,float z,float a,float scale,bool sail){
 At(x,-.65f,z,a,scale);
 for(int i=-13;i<=13;i++){
 float t=M.Pow(M.Abs(i/13f),3),w=2.21f-1.22f*t;
 B(0,.236f+t*.45f,i*.306f,w,.487f,.32f,beam);
 B(0,.47f+t*.45f,i*.306f,w,.118f,.306f,oak);
 for(int s=-1;s<=1;s+=2)B(s*w*.49f,.683f+t*.45f,i*.306f,.128f,.439f,.332f,oak);}
 for(int i=-8;i<=8;i++){
 float h=1.172f+.691f*M.Sqrt(1-i*i/68f);
 B(i*.118f,h,1,.126f,.16f,3.12f,0xbe9f6e);
 for(int j=0;j<4;j++)B(i*.118f,h+.096f,j-.49f,.119f,.06f,.087f,beam);}
 for(int k=0;k<9;k++)B((k%3-1)*.52f,.741f,-k/3*.64f-.97f,.472f,.381f,.59f,Pick(stone,wall,oak));
 if(sail){
 B(0,3.28f,-.82f,.123f,6.01f,.123f,beam);
 for(int i=0;i<15;i++){float v=M.Sin(i*.225f);B(0,2.02f+i*.25f,-.9f-.51f*v,3.137f-i*.079f,.251f,.095f,0xffe1a1,107);if(i%2==0)B(0,1.95f+i*.25f,-.971f-.51f*v,3.29f-i*.079f,.052f,.059f,oak);}
 for(int i=-1;i<2;i+=2)L(P(0,5.92f,-.82f),P(i*.861f,.62f,2),.034f,beam);}
 else L(P(-.89f,.91f,-3.47f),P(-.96f,1.775f,3.68f),.122f,oak);
 Light(.592f,1.19f,-2.7f,.87f);}
 void Gate(){
 At(30,0,4, -90);
 for(int s=-1;s<=1;s+=2){
 B(s*13.6f,2.354f,0,21.4f,4.7f,3.8f,0x847769,124);
 for(int k=0;k<19;k++){
 float x=(k*1.13f+3.47f)*s;
 B(x,5,0,.827f,.79f,3.82f,stone,171);
 for(int j=0;j<10;j++)B(x,.229f+j*.458f,2f,1.126f,.444f,.46f,Pick(0x857d70,0x797467,0x948a7a),124);}
 B(s*2.73f,2.31f,0,.444f,4.6f,4.83f,beam);
 for(int i=-2;i<=2;i++){B(s*2.48f,2.22f,i*.91f,.178f,4.44f,.89f,red);for(int q=0;q<8;q++)B(s*2.363f,.4f+q*.49f,i*.91f,.123f,.093f,.11f,gold,207);}
 Light(3.05f*s,3.78f,2.63f,1.86f);}
 B(0,4.96f,0,12,1.04f,5.28f,0x6b665d);B(0,4.74f,2.81f,2.36f,.831f,.16f,beam);
 Mark(4,.37f,4.74f,2.926f,.77f,1);Mark(5,-.37f,4.74f,2.926f,.77f,1);
 for(int j=-3;j<=3;j++){
 B(j*1.46f,6.936f,0,.28f,3,3.82f,red);
 B(j*1.46f,8.155f,0,.772f,.319f,4.69f,oak);
 for(int s=-1;s<2;s+=2)Light(j*1.46f,7.25f,2.189f*s,.98f);}
 B(0,6.81f,0,9.21f,2.69f,3.44f,beam);
 Roof(8.54f,6.36f,3.44f,1.925f,tile,2);
 B(0,9.87f,0,8.23f,1.38f,3.59f,red);Roof(10.55f,5.61f,3.085f,2.42f,dark,2);
 Bake("城门与夹道");
 }
 void Palace(){
 At(81,0,5,90);
 B(0,2.28f,0,82,4.56f,2.6f,red);
 for(int j=-16;j<=16;j++){B(j*2.48f,4.7f,0,2.48f,.45f,3.13f,dark);B(j*2.48f,.45f,0,2.49f,.9f,2.92f,stone);}
 B(0,2.42f,-.438f,26,4.85f,6.39f,0xac4226);
 for(int i=-2;i<=2;i++){float x=i*4.61f;
 B(x,1.94f,-3.698f,3.22f,3.86f,.171f,beam);
 B(x,2.07f,-3.801f,.184f,4.2f,.218f,gold);
 for(int k=-3;k<=3;k++)for(int j=1;j<=7;j++)B(x+k*.42f,j*.459f,-3.84f,.075f,.074f,.077f,gold);
 for(int s=-1;s<2;s+=2){Rod(P(x+1.78f*s,0,-3.826f),P(x+1.78f*s,4.33f,-3.826f),.183f,red);
 Light(x+s*1.21f,3.79f,-4.14f,1.64f);}}
 B(0,5,-.66f,26.84f,.39f,7.36f,wall);
 for(int j=-10;j<=10;j++){
 B(j*1.27f,5.61f,-4.171f,.145f,1.15f,.149f,wall);
 B(j*1.27f,6.19f,-4.171f,.212f,.21f,.212f,wall);}
 B(0,5.97f,-4.172f,26,.12f,.147f,wall);
 B(0,7.04f,0,21.89f,3.76f,5.61f,beam);
 for(int i=-7;i<=7;i++){
 float x=1.527f*i;Rod(P(x,5.16f,-3.37f),P(x,9.12f,-3.37f),.178f,red,12);
 B(x,8.74f,-3.32f,.626f,.247f,.971f,oak);B(x,8.99f,-3.46f,.94f,.28f,1.41f,red);
 if(i<7){B(x+.76f,7.4f,-2.91f,1.16f,1.8f,.11f,0xffb44b,255);
 for(int k=-3;k<=3;k++)B(x+.76f+k*.168f,7.42f,-3,.046f,1.91f,.057f,beam);
 B(x+.76f,7.79f,-3.05f,1.14f,.068f,.064f,beam);}
 Light(x,8.12f,-3.71f);}
 Roof(9.37f,13.44f,4.79f,2.35f,0x145e63,2);
 B(0,11,0,19.88f,2.3f,5.9f,red);
 for(int i=-8;i<=8;i++){
 float x=i*1.15f;Rod(P(x,10.1f,-3.22f),P(x,12.13f,-3.22f),.119f,red,10);
 B(x,11.91f,-3.23f,.75f,.21f,1.31f,oak);B(x,11.69f,-3.25f,.51f,.21f,.79f,red);
 if(i<8){B(x+.57f,11.02f,-3.01f,.898f,.99f,.08f,0xeb8837,255);for(int j=-2;j<=2;j++)B(x+.57f+j*.171f,11,-3.11f,.041f,1.12f,.06f,beam);}
 if(i%2==0)Light(x,11.04f,-3.73f,.92f);}
 B(0,10.44f,-3.44f,20.4f,.15f,.14f,oak);
 B(0,11.91f,-3.78f,20.4f,.12f,.09f,gold);
 Roof(12.14f,12.34f,4.51f,3.6f,0x856b42,2);
 for(int a=-1;a<=1;a+=2){
 At(78,0,5+16*a,90);B(0,4,0,6.34f,8,6.2f,red);Roof(8,4.9f,4.44f,2.41f,tile,2);
 B(0,9.87f,0,5.43f,2.21f,5.37f,beam);Roof(11.13f,4.23f,3.91f,2.48f,tile,2);}
 Bake("宣德楼 · 五门双阙");
 At(0,0,0);for(int k=0;k<26;k++)for(int j=-8;j<=8;j++)B(51.5f+k,.176f,5+j*.963f,.986f,.117f,.946f,0x948c7f,183);
 for(int a=-1;a<=1;a+=2){
 for(int i=0;i<24;i++){float x=52+i,z=5+6.76f*a;
 B(x,.301f,z,.99f,.053f,1.816f,0x286766,189);
 for(int j=-1;j<2;j+=2)B(x,.357f,z+.98f*j,.99f,.211f,.18f,stone,177);
 B(x,.707f,5+3.4f*a,.097f,1.04f,.113f,red);B(x,.978f,5+3.4f*a,1,.092f,.098f,red);
 if(i%2==0)Light(x,1.33f,5+3.4f*a,.71f);
 for(int j=0;j<3;j++)Rod(P(x+U(-.39f,.38f),.33f,z+U(-.7f,.73f)),P(x,.364f,z),.179f,0x4c7353,6);}
 }
 Bake("御街 · 朱杈子与双沟");
 for(int j=-1;j<=1;j+=2)for(int i=0;i<3;i++){
 At(55.51f+i*7.97f,0,5+10.26f*j,0);
 for(int k=-2;k<3;k++)for(int a=-1;a<=1;a+=2){Rod(P(k*1.71f,0,1.14f*a),P(k*1.71f,3.15f,1.14f*a),.14f,red);Light(k*1.71f,2.38f,1.29f*a);}
 Roof(3.17f,4.09f,2.02f,1.13f,dark,1);}
 Bake("御廊");
 }
 public GameObject Car(){
 At(0,0,0);
 for(int j=-1;j<2;j+=2){
 for(int a=0;a<16;a++){
 float k=a*M.PI/8;V p=P(.66f*M.Cos(k),.705f+.66f*M.Sin(k),j*.89f),q=P(.66f*M.Cos(k+.393f),.705f+.66f*M.Sin(k+.393f),j*.89f);
 L(p,q,.08f,beam);if(a%2==0)L(p,P(0,.705f,j*.89f),.045f,oak);}
 L(P(-1.3f,.77f,.65f*j),P(3,1.08f,.465f*j),.09f,beam);}
 B(0,.911f,0,2.55f,.24f,1.56f,oak);B(0,1.42f,0,2,.96f,1.41f,0x82452d);
 for(int i=-6;i<=6;i++)B(0,1.94f+.39f*M.Cos(i*.228f),.136f*i,2.44f,.119f,.157f,0xd6bf94);
 Orb(P(2.67f,1.21f,0),P(.914f,.442f,.357f),0x663924,12);
 Rod(P(3.18f,1.38f,0),P(3.53f,2.04f,0),.34f,0x684027,9,.174f);
 Orb(P(3.72f,2.009f,0),P(.4f,.224f,.18f),0x684027);
 for(int a=-1;a<=1;a+=2)for(int j=-1;j<2;j+=2){
 Rod(P(2.67f+.542f*a,1.24f,j*.205f),P(2.67f+a*.64f+j*.136f,.05f,j*.233f),.125f,0x503023,6,.064f);}
 return Bake("驿车");}
 public GameObject Ferry(){Ship(0,0,0,.76f,true);return Bake("客舟");}
 public void World(){
 for(int k=-65;k<=65;k++){
 float z=k*.82f,x=Bend(z);
 for(int s=-1;s<=1;s+=2){
 B(x+60.32f*s,-1.13f,z,108,2.23f,.835f,0x75734d,32);
 for(int i=0;i<4;i++)B(x+(6.77f+U(-.08f,.1f))*s,-.128f-i*.337f,z,1.14f,.335f,.817f,0x968b74,171);
 B(x+s*6.81f,.045f,z,1.05f,.112f,.813f,stone,181);
 if(I(4)==0)Rod(P(x+s*6.033f,-.83f,z),P(x+s*6.033f,U(.22f,.43f),z),.094f,beam,6);
 }}
 for(int j=-72;j<77;j++){if(j>=-7&&j<7)continue;
 float z=Road(j+.5f);
 B(j+.5f,.004f,z,1,.076f,6.31f,0x957563);
 for(int k=-5;k<=5;k++)B(j+.5f,U(.054f,.068f),z+k*.554f,.986f,.093f,.547f,j< -24?0xa39676:0x938f81,188);}
 Bake("石街与纤道");
 for(int i=-83;i<83;i++){float x=Bend(i),b=Bend(i+1);Q(P(x-6.53f,-.513f,i),P(b-6.53f,-.513f,i+1),P(b+6.53f,-.513f,i+1),P(x+6.53f,-.513f,i),Color.white);}
 var waterGo=Bake("汴河",water);waterGo.layer=4;waterGo.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 Bridge();Gate();Palace();
 Ship(-3.6f,-9.91f,12,.86f,false);Ship(3.49f,-16,174,.82f,true);Ship(3.61f,8.6f,183,.96f,true);Ship(-3.7f,12,6,.84f,false);Ship(7,27,20,.84f,true);
 for(int a=-1;a<=1;a+=2)for(int i=-2;i<=2;i++)Booth(i*2.51f,Height(i*2.51f),1.79f*a,a>0?0:180,Pick(0xfa6541,0x1bb6aa,0xffbd57));
 for(int j=0;j<92;j++){float x=U(-53,72);if(M.Abs(x-30)<3)continue;Person(x,Height(x),Road(x)+Pick(1,-1)*U(1.21f,M.Abs(x)<7?1.25f:2.42f),U(0,360),Pick(red,0x3a6c68,wall,0x325569,oak,0x835738));}
 Bake("船市与行旅");
 NewCity();Garden();
 for(int s=-1;s<=1;s+=2){
 for(int j=0;j<54;j++){
 float x=U(-69,83),z=s*U(14,43);
 if(M.Abs(x-Bend(z))<7||M.Abs(z)<30||x>49&&M.Abs(z-5)<18||M.Abs(x-30)<2)continue;
 Tree(x,z,U(.78f,1.85f));}
 Bake("春林");
 for(int k=0;k<4;k++)for(int a=-1;a<=1;a+=2)Tree(Mid(k)+a*7.1f,Road(Mid(k))+s*9.46f,U(.86f,1.11f)*(s<0?.64f:1f),true);
 for(int j=0;j<4;j++){float z=s*(25+j*5.38f);Tree(Bend(z)+Pick(-1,1)*7.84f,z,U(.88f,1.33f),true);}
 for(int i=0;i<6;i++)Tree(53+i*3.8f,5+s*8.41f,.825f);
 Bake("岸柳");}
 At(0,0,0);

 B(0,-1.95f,0,230,.5f,230,0x465447,35);
 for(int a=-1;a<2;a+=2)for(int j=-1;j<2;j+=2)B(13*a+54*j,-.84f,a*74,96,1.65f,42,0x676039,32);
 for(int side=-1;side<2;side+=2){
 for(int i=-17;i<=17;i++){
 float z=side*U(38,52),x=i*4.36f;
 if(M.Abs(x-Bend(z))<6.5f||M.Abs(z)<46)continue;
 At(x,0,z,U(-26,26));B(0,1.58f,0,4.5f,3.26f,4.17f,0xffcd98);Roof(3.21f,2.83f,2.53f,1.26f,tile,0);}
 Bake("烟村");}
 for(int side=-1;side<=1;side+=2){
 for(int j=0;j<36;j++){
 float z=U(39,53)*side,x=U(-65,84);
 if(M.Abs(x-Bend(z))>7)Tree(x,z,U(.88f,1.74f));}
 for(int j=0;j<21;j++){
 float z=side*U(17,47);
 Tree(Bend(z)+Pick(1,-1)*U(7.55f,10.04f),z,U(.79f,1.44f),j%4==0);}
 Bake("汴岸 · 远树");}
 At(0,0,0);
 for(int layer=0;layer<3;layer++){
 int shade=layer==0?0x5d6b5c:layer==1?0x778076:0x919589;
 V Bank(int i,float j){
 float a=i*M.PI/312f;float r=94+layer*16+M.Sin(a*13+layer)*4+j*4;
 float h=M.PerlinNoise(2+layer*5+M.Sin(a)*5,6+M.Cos(a)*5)*13+layer*5.3f+M.Sin(a*11+layer)*1.41f+M.Sin(a*37)*.37f;
 return P(r*M.Cos(a),-2+j*(h+4),r*M.Sin(a));}
 for(int i=0;i<624;i++){
 V a=Bank(i,0),b=Bank(i+1,0),c=Bank(i+1,1),e=Bank(i,1);
 Q(a,b,c,e,C(shade,1,66));Q(a,e,c,b,C(shade,1,66));}}
 Bake("烟汀");Grove();
}}
