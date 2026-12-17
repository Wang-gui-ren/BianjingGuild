using UnityEngine;
using M=UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Town{
 void Rock(float x,float y,float z,float r,float height,bool moss){
 At(x,y,z,U(0,360));
 const int count=9;
 V[] edge=new V[count],lo=new V[count];
 int hue=Pick(0x6c8098,0x889bab,0x67839a,0x5e778a);
 for(int k=0;k<count;k++){
 float a=k*6.28318f/count;edge[k]=P(M.Cos(a),0,M.Sin(a)*.76f)*r*U(.87f,1.16f);
 lo[k]=edge[k]-V.up*.91f;}
 for(int band=0;band<4;band++){
 V[] hi=new V[count];
 for(int i=0;i<count;i++){
 float t=band==0?.21f:band==1?.76f:band==2?.97f:1;
 hi[i]=edge[i]*(band==3?.46f:band==2?.58f:band==1?.82f:1)+P(t*r*.2f,(t+U(-.039f,.033f))*height,0);}
 for(int i=0;i<count;i++){
 int j=(i+1)%count;
 Quad(lo[i],hi[i],hi[j],lo[j],band==3&&moss?0x86b758:hue,band==3?93:96);
 if(band==3)Quad(hi[i],P(.2f*r,height,0),hi[j],hi[j],moss?0x8eb84b:0xb1bec2,96);}
 lo=hi;}
 }
 void Garden(){
 for(int s=-1;s<=1;s+=2){
 for(int i=0;i<26;i++){
 float x=-79+i*7.42f,z=s*(58+M.Sin(i*.75f)*6);
 float h=U(5,14);
 Rock(x,0,z,8,h,false);Rock(x+2,0,z+s*8,11,h+2,false);}
 Bake("云间山色");

 for(int i=0;i<35;i++){
 float x=i*5.4f-79;float z=s*(38+M.Cos(x*.11f)*4);if(M.Abs(x-Bend(z))<9)continue;
 float h=U(2,10)*(.5f+.53f*M.Abs(M.Sin(x*.134f)));Rock(x,0,z,U(4,8),h,true);
 Rock(x+2,0,z+s*4,U(3,6),h*U(1.24f,1.7f),true);
 if(i%3!=0){Tree(x,z,1.06f,false,h-.27f);}}
 Bake("层峦 · 青黛");
 for(int j=0;j<2;j++){
 float x=j==0?-17:56,z=s*26+(j==1?5:0);
 At(x,0,z);Rod(P(0,.024f,0),P(0,.092f,0),9.88f,0x34aba7,28,-1,189);
 for(int i=0;i<19;i++){
 float a=i*.33f;
 Rock(x+M.Cos(a)*9.59f,0,z+M.Sin(a)*9.31f,U(.81f,2.2f),U(.39f,2.06f),i%2==0);}
 for(int i=-2;i<3;i++)Rock(x-i*2.63f,0,z+s*6.29f,2.63f,U(4,8),true);
 for(int i=-1;i<=1;i++)Tree(x+i*3.71f,z+s*3.5f,1.25f);
 At(x,0,z);
 Rod(P(0,0,0),P(0,.61f,0),3.7f,stone,8);
 for(int k=-1;k<=1;k+=2)for(int a=-1;a<2;a+=2){
 B(1.94f*k,2.19f,1.94f*a,.25f,3.17f,.25f,red);Light(2.24f*k,3.14f,2.24f*a,1.44f);}
 Roof(3.9f,3.5f,3.5f,2.53f,0x176c67,2);
 Rod(P(0,6.43f,0),P(0,7.77f,0),.25f,gold,10,.03f);
 for(int k=0;k<11;k++){
 float dz=-s*(k*.63f+2.82f);
 float y=.51f+.64f*M.Sin(k*.31f);
 B(0,y,dz,2.32f,.28f,.64f,wall,171);
 for(int a=-1;a<2;a+=2){B(a,y+.38f,dz,.119f,.88f,.13f,wall,171);B(a,y+.74f,dz,.15f,.17f,.68f,wall,171);}}
 Bake("水榭 · 石栏曲桥");}
 for(int a=-1;a<2;a+=2){
 for(int j=0;j<9;j++){
 float z=(16+j*1.84f)*s;float x=Bend(z)+(6+U(-.63f,.35f))*a;
 Rock(x,-.77f,z,U(1.22f,2.29f),U(1.1f,2.9f),true);
 if(j%2==1)Tree(x+1.63f*a,z,U(.91f,1.65f));}}
 for(int j=0;j<10;j++){
 float x=U(-26,-21);float z=s*U(5,14);
 Rock(x,0,z,1.12f,U(.35f,1.26f),true);}
 Tree(-25,9*s,1.32f);Tree(25.38f,12*s,1.29f);
 for(int i=-2;i<=2;i++){
 float x=Mid(i+2);
 if(i==2)x=56;
 for(int j=-1;j<2;j+=2)for(int k=0;k<5;k++){
 float a=x+j*8.92f,b=Road(x)+s*(4.72f+k*.74f);
 if(M.Abs(a)<7.5f)continue;
 At(a,0,b);
 Orb(P(0,.33f,0),P(.58f,.52f,.62f),0x60ac61,8,93);
 for(int h=0;h<4;h++)Orb(P(U(-.42f,.42f),U(.56f,.81f),U(-.32f,.32f)),P(.14f,.13f,.14f),Pick(0xffca39,0xff9573,wall),6,93);
 }}
 Bake("枫岸 · 花篱");}
 }
}
