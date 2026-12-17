using UnityEngine;
using System.Collections.Generic;
using M=UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Town{
 public Material leaves;public readonly List<MeshRenderer> crowns=new List<MeshRenderer>();
 List<V> foliage=new List<V>();
 List<Color32> dye=new List<Color32>();
 List<Vector2> st=new List<Vector2>();
 List<int> faces=new List<int>();
 // A clustered spray with cut-out edges and broad, painted leaf highlights.
 Texture2D Sprig(){
 const int W=256;var pixels=new Color32[W*W];var spr=new System.Random(921);
 float R(float a,float b)=>a+(b-a)*(float)spr.NextDouble();
 void Leaf(float x,float y,float a,float r,float w,float tint){
 float dx=M.Cos(a),dy=M.Sin(a);
 float u=x+r*dx,v=y+r*dy;
 int l=M.Max(0,(int)(M.Min(x,u)-w-1)),h=M.Min(W-1,(int)(M.Max(x,u)+w+1));
 int b=M.Max(0,(int)(M.Min(y,v)-w-1)),t=M.Min(W-1,(int)(M.Max(y,v)+w+1));
 for(int j=b;j<=t;j++)for(int i=l;i<=h;i++){
 float s=((i-x)*dx+(j-y)*dy)/r;if(s<=0||s>=1)continue;
 float d=(i-x)*dy-(j-y)*dx;
 if(M.Abs(d+w*.23f*s*(1-s))>w*(1-M.Abs(2*s-1)*(.71f+.29f*M.Abs(2*s-1))))continue;
 pixels[j*W+i]=C(0xffffff,tint*(d<0?.95f:1.03f)*(.84f+.17f*s),255);}}
 for(int j=0;j<35;j++){
 float ang=R(0,6.283f),r=M.Sqrt(R(.01f,1));
 float x=128+M.Cos(ang)*r*92,y=127+M.Sin(ang)*r*93;
 float tilt=1.57f+(128-x)*.011f;
 Leaf(128,51,M.Atan2(y-51,x-128),M.Max(1,M.Sqrt((x-128)*(x-128)+(y-51)*(y-51))),2,.58f);
 for(int k=0;k<14;k++){
 float a=tilt+R(-1.82f,1.82f),dist=R(0,27),size=R(14,29);
 float xx=x+M.Cos(a)*dist,yy=y+M.Sin(a)*dist;
 float tone=R(.64f,.94f)+.00023f*yy;
 Leaf(xx,yy,a,size,size*.266f,tone);
 if(k%2==0)for(int side=-1;side<=1;side+=2)Leaf(xx,yy,a+side*.71f,size*.62f,size*.146f,tone*.98f);
 }}
 var tex=new Texture2D(W,W,TextureFormat.RGBA32,true);tex.SetPixels32(pixels);tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Trilinear;tex.anisoLevel=2;tex.Apply(true,true);return tex;}
 void Twig(V p,V d,V b,int color,float l){
 int index=foliage.Count;foreach(V point in new[]{p-b,p+b,p+b+d,p-b+d})foliage.Add(T.MultiplyPoint3x4(point));
 st.Add(Vector2.zero);st.Add(Vector2.right);st.Add(Vector2.one);st.Add(Vector2.up);
 for(int i=0;i<4;i++)dye.Add(C(color,l*(i<2?.83f:1.08f),255));
 faces.Add(index);faces.Add(index+1);faces.Add(index+2);faces.Add(index);faces.Add(index+2);faces.Add(index+3);}
 void Grove(){
 leaves=new Material(Resources.Load<Shader>("Leaf"));leaves.mainTexture=Sprig();
 // Cull the far bank independently, including during planar reflection passes.
 var batches=new Dictionary<Vector2Int,List<int>>();
 for(int i=0;i<foliage.Count;i+=4){
 V p=foliage[i];var cell=new Vector2Int(M.FloorToInt(p.x/24),M.FloorToInt(p.z/21));
 if(!batches.TryGetValue(cell,out var list))batches.Add(cell,list=new List<int>());list.Add(i);}
 foreach(var batch in batches){
 var v=new List<V>();var uv=new List<Vector2>();var color=new List<Color32>();faces.Clear();
 foreach(int id in batch.Value){
 int n=v.Count;for(int j=0;j<4;j++){v.Add(foliage[id+j]);uv.Add(st[id+j]);color.Add(dye[id+j]);}
 faces.Add(n);faces.Add(n+1);faces.Add(n+2);faces.Add(n);faces.Add(n+2);faces.Add(n+3);}
 var o=new GameObject("春树 "+batch.Key);var m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetColors(color);m.SetTriangles(faces,0);
 m.RecalculateBounds();var bounds=m.bounds;bounds.Expand(.29f);m.bounds=bounds;
 if(Application.isPlaying)m.UploadMeshData(true);
 o.AddComponent<MeshFilter>().sharedMesh=m;var renderer=o.AddComponent<MeshRenderer>();renderer.sharedMaterial=leaves;crowns.Add(renderer);}
 foliage.Clear();st.Clear();dye.Clear();faces.Clear();}
 void Tree(float x,float z,float s,bool willow=false,float baseY=0){
 if(z< -13&&z> -27&&M.Abs(x)<16)s=M.Min(s,.73f);
 At(x,baseY,z,U(0,360),s);int hue=willow?0x749e45:Pick(0xd94738,0xf07468,0xe55626,0xf2ab35,0x23806b,0x509148);
  V crotch=P(.42f,1.48f,.17f);
 Rod(P(0,-.11f,0),crotch,.185f,0x4f4637,8,.11f,61);
 int count=willow?10:7;
 for(int j=0;j<count;j++){
 float a=j*2.399f;V v=P(M.Cos(a),0,M.Sin(a)),lat=P(-v.z,0,v.x);
 V q=crotch+v*U(.56f,1.23f)+V.up*U(.72f,2.31f);
 Rod(crotch,q,.097f,0x453a2b,6,.049f,61);
 float size=U(.75f,1.15f);
 // Keep the street seed stable when switching crown construction.
 for(int r=0;r<64;r++)rng.NextDouble();
 if(M.Abs(z)<34)for(int r=0;r<5;r++)rng.NextDouble();
 V center=q+v*.73f;
 int blades=M.Abs(z)>34?4:8;
 for(int k=0;k<blades;k++){
 float theta=k*2.39996f+a;
 V outwards=P(M.Cos(theta),0,M.Sin(theta)),side=P(-outwards.z,0,outwards.x);
 float tilt=(k%4-1.5f)*.55f;
 V dir=outwards*M.Cos(tilt)+V.up*M.Sin(tilt);
 float extent=size*(.84f+.13f*M.Cos(theta*4));
 V anchor=center+outwards*(size*.55f)+V.up*(size*.34f*tilt);
 Twig(anchor-dir*extent,dir*extent*2,(side+V.up*(.31f*M.Sin(theta*2.8f)))*extent,hue,.96f+tilt*.19f);
 }
 Twig(center-V.up*size,size*V.up*2,lat*size*1.04f,hue,1.08f);
 Twig(center-v*size+V.up*.44f*size,v*size*2,lat*size,hue,1.1f);
 if(willow)for(int k=-1;k<2;k++){
 V origin=q+v*1.41f+lat*.43f*k;float l=U(1.15f,2.05f);
 Twig(origin,P(.21f,-l,.06f),lat*.32f+v*U(-.27f,.27f),0xb1dd4f,1);
  }}}
}
