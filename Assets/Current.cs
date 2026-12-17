using UnityEngine;
using M=UnityEngine.Mathf;
public partial class River{
 // Seamless multi-scale noise, baked once for all ponds and the river.
 static Texture2D RippleTile(){
 const int W=128;
 var r=new System.Random(4815);var data=new Color32[W*W];float[] sum=new float[4*W*W];
 for(int channel=0;channel<4;channel++){
 for(int k=0;k<3;k++){
 int n=7<<k;float[] grid=new float[n*n];
 for(int a=0;a<n*n;a++)grid[a]=(float)r.NextDouble()-.5f;
 float Value(int x,int y)=>grid[(x%n)+(y%n)*n];
 for(int j=0;j<W;j++)for(int i=0;i<W;i++){
 float u=i*n/(float)W,v=j*n/(float)W;
 int a=(int)u,b=(int)v;u-=a;v-=b;
 u=u*u*(3-2*u);v=v*v*(3-2*v);
 float q=M.Lerp(M.Lerp(Value(a,b),Value(a+1,b),u),M.Lerp(Value(a,b+1),Value(a+1,b+1),u),v);
 sum[4*(i+W*j)+channel]+=q*(k==0?.73f:k==1?.33f:.15f);
 }}}
 byte Encode(int i)=>(byte)M.RoundToInt(255*M.Clamp01(.5f+sum[i]));
 for(int i=0;i<data.Length;i++)data[i]=new Color32(Encode(i*4),Encode(i*4+1),Encode(i*4+2),Encode(i*4+3));
 var tex=new Texture2D(W,W,TextureFormat.RGBA32,true,true);
 tex.wrapMode=TextureWrapMode.Repeat;tex.filterMode=FilterMode.Trilinear;
 tex.SetPixels32(data);tex.Apply(true,true);return tex;}
 void FerryMotion(){
 if(!boat)return;
 float a=waterT*.097f;
 float z=-12.1f-6.4f*M.Cos(a),x=.18f-.77f*M.Sin(a)+Town.Bend(z);
 float vz=6.4f*M.Sin(a),vx=-.77f*M.Cos(a)+.48f*vz*M.Clamp01((-z-13.65f)*1.43f);
 float inv=1/M.Sqrt(vx*vx+vz*vz);
 var pos=P(x,-.018f+.033f*M.Sin(1.63f*waterT),z);
 boat.transform.SetPositionAndRotation(pos,Quaternion.Euler(.51f*M.Sin(a*18),180+M.Atan2(vx,vz)*M.Rad2Deg,1.24f*M.Sin(waterT*1.23f)));
 Shader.SetGlobalVector("_Skiff",new Vector4(x,z,vx*inv,vz*inv));}
}
