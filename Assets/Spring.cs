using UnityEngine;
using V=UnityEngine.Vector3;
using M=UnityEngine.Mathf;
public partial class Town {
 void Balcony(float y,int c){
 for(int k=-1;k<2;k+=2){
 B(0,y+.08f,2.38f*k,5.07f,.19f,.69f,red);
 B(0,y+.81f,2.55f*k,4.92f,.101f,.108f,gold);
 for(int i=-4;i<5;i++)B(.59f*i,y+.39f,2.55f*k,.082f,.87f,.106f,red);
 for(int i=-5;i<=5;i++){
 float f=i*.44f,t=M.Pow(M.Abs(i*.2f),4)*.29f;
 L(P(f,y+.03f,1.99f*k),P(f,y-.34f+t,2.71f*k),.455f,c,.115f,163);
 B(f,y-.4f+t,k*2.71f,.46f,.091f,.1f,gold);}
 for(int a=-1;a<=1;a+=2) Light(a*2.13f,y-.66f,2.55f*k,.85f);}
 }
 void Silk(int t){
 for(int i=-4;i<=4;i++){
 float x=i*.426f,f=.18f+.16f*M.Cos(i*1.6f);
 B(x,1.76f-f*.5f,-2.56f,.41f,f,.049f,tones[t]);
 B(x,1.76f-f,-2.56f,.41f,.04f,.052f,wall);}
 for(int s=-1;s<2;s+=2){
 B(s*2.19f,.69f,0,.36f,.29f,2.57f,red);
 for(int i=-3;i<=3;i++){Orb(P(s*2.21f,.89f,i*.35f),P(.25f,.22f,.29f),0x62bc58,6,93);Orb(P(s*2.21f,1.06f,i*.35f),P(.15f,.12f,.16f),i%2==0?0xff8170:0xffcb43,6,93);}
 Light(s*2.13f,1.98f,2.32f,1.26f);}
 }
 void Tower(float x,float z,int n,float scale){
 At(x,0,z,0,scale);
 B(0,.47f,0,6.16f,.94f,6.16f,stone,124);
 for(int i=0;i<n;i++){
 float f=.99f+i*2.69f,r=3.78f-i*.32f;
 B(0,f+1,0,1.31f*r,2.34f,1.31f*r,wall,119);
 for(int a=-1;a<=1;a+=2){
 for(int j=-1;j<=1;j++){
 float u=j*r*.67f;
 B(u,f+1.18f,r*.66f*a,.24f,2.5f,.24f,red);
 B(r*.66f*a,f+1.18f,u,.24f,2.5f,.24f,red);}
 for(int j=-1;j<2;j+=2){
 B(j*.34f*r,f+1.32f,r*.66f*a,r*.41f,1.22f,.13f,beam);
 B(j*.34f*r,f+1.32f,r*.66f*a,r*.33f,1.08f,.14f,gold,255);
 Light(a*r*.78f,f+1.77f,j*r*.78f,1.28f);}}
 Roof(f+2.29f,r,r,i==n-1?2.76f:1.36f,i%2==0?tile:dark,1);}
 float h=3.39f+n*2.69f;
 Rod(P(0,h,0),P(0,h+2.54f,0),.34f,gold,12,.02f);
 for(int i=0;i<4;i++)Rod(P(0,h+.42f*i,0),P(0,h+.42f*i+.19f,0),.69f-.11f*i,gold,12,.16f);
 }
 void Yard(float x,float z,int width){
 At(x,0,z);
 B(0,.75f,0,width,1.5f,.31f,wall,119);
 B(0,1.59f,0,width+.12f,.24f,.63f,tile);
 for(int j=0;j<=width;j+=3)B(j-width*.5f,.84f,0,.19f,1.68f,.44f,red);
 }
 void Bower(float x,float z,float r){
 At(x,0,z,0,r);
 Rod(P(0,.02f,0),P(0,2.48f,0),.068f,beam);
 int tint=Pick(0xef5336,0xffaa3a,0x1da894,0xf6898b);
 for(int j=0;j<16;j++){
 V Edge(int k)=>P(1.33f*M.Cos(k*.3926991f),2,1.33f*M.Sin(k*.3926991f));
 V p=Edge(j),q=Edge(j+1),mid=P(0,2.59f,0);
 Quad(mid,p,q,mid,j%4==0?wall:tint,107,true);L(p,q,.047f,gold);}
 Rod(P(0,.55f,0),P(0,.68f,0),.64f,oak,16);
 }
 void Quay(int side){
 At(-7.7f,0,side*9.5f);
 for(int i=-11;i<=11;i++)B(0,.135f,.513f*i,3.65f,.27f,.492f,0xba7140);
 for(int i=-2;i<=2;i++){B(1.71f,.062f,2.69f*i,.197f,1.8f,.197f,beam);B(1.71f,.93f,2.69f*i,.26f,.131f,.26f,gold);}
 for(int i=-2;i<=2;i++)B(-.56f,.53f,i*.92f,.69f,.61f,.75f,i%2==0?oak:wall);
 B(-.57f,2.29f,0,.19f,4.57f,.17f,beam);
 L(P(-.57f,2,0),P(2.75f,5.18f,0),.16f,oak);
 L(P(2.75f,5.18f,0),P(-1.9f,3.92f,0),.08f,gold);
 L(P(2.66f,5.14f,0),P(2.66f,1.66f,0),.044f,beam);
 B(2.66f,1.63f,0,.77f,.75f,.72f,oak);
 B(2.66f,1.56f,0,.79f,.1f,.76f,gold);
 }
 void Irrigate(int s){
 At(-42,0,18*s);
 B(0,.035f,0,32,.108f,3.91f,0x39beba,189);
 for(int j=-1;j<2;j+=2){
 B(0,.161f,j*1.87f,32,.38f,.25f,stone,171);
 for(int k=0;k<3;k++){
 float z=j*(3.68f+k*3.42f),y=.17f+.295f*k;
 B(0,y*.5f,z,30,y,3.37f,0xa9814a);
 for(int i=-13;i<=13;i++){
 int c=(i+15)/5%2==0?0xffc33e:0x93c840;
 B(i*1.05f,y+.144f,z,1.02f,.29f,3.22f,c);
 for(int a=-1;a<=1;a++)Orb(P(i*1.05f,y+.28f,z+a*.9f),P(.51f,.25f,.64f),c,6,93);}
 }}
 for(int k=-5;k<=5;k++)B(-4,.61f-.015f*k*k,k*.48f,2.61f,.18f,.482f,oak);
 for(int k=-1;k<=1;k+=2){
 V mid=P(7.5f,2.56f,k*.64f);
 for(int i=0;i<20;i++){
 V Wheel(int n)=>mid+P(2.4f*M.Cos(n*.314159f),2.4f*M.Sin(n*.314159f),0);
 V p=Wheel(i);L(p,Wheel(i+1),.152f,red);
 if(i%2==0)L(p,mid,.119f,oak);
 if(k==1)B(p.x,p.y,0,.216f,.235f,1.61f,gold);}
 L(P(6.43f,.24f,k*1.39f),P(7.5f,2.6f,k*1.39f),.21f,beam);
 L(P(8.57f,.24f,k*1.39f),P(7.5f,2.6f,k*1.39f),.21f,beam);}
 Rod(P(7.5f,2.56f,-1.52f),P(7.5f,2.56f,1.52f),.224f,oak);
 }
 void NewCity(){
 for(int s=-1;s<=1;s+=2){
 Irrigate(s);Bake("稻浪 · 双渠与水车");
 for(int i=0;i<3;i++){At(-53-6.5f*i,0,Road(-53-6.5f*i)+s*7.1f,i*7+(s<0?180:0));House(i,1,0);}
 for(int i=0;i<5;i++)Tree(-57+U(-4,4),s*(11+4*i),1.31f);
 Tree(-29,11*s,.91f);Tree(-49,10*s,.93f);
 Bake("杏花村");
 Quay(s);
 for(int i=0;i<3;i++){
 At(-20+i*5.91f,0,s*(13.6f+i*.48f),s>0?0:180,.98f);
 if(i==2){for(int a=-1;a<=1;a+=2)for(int j=-1;j<=1;j+=2)B(a*2,1.81f,2*j,.24f,3.66f,.24f,red);
 Roof(3.52f,2.86f,2.45f,1.45f,tile,1);}
 else House(i,s<0?1:2,1);}
 Yard(-17,s*18,12);
 Bake("漕运码头 · 桅杆与吊货架");
 for(int i=0;i<3;i++){
 float x=10.51f+i*6.53f;
 At(x,0,s*(14.53f-i*.57f),s>0?0:180,i==1?1.09f:.94f);
 House((i+1)%3,s>0?(i==1?3:2):1,1);
 Bower(x+1,s*10.13f,.82f);}
 Yard(17,19*s,18);
 for(int i=0;i<3;i++){At(12+i*5.96f,0,24*s,U(-9,9));House(i,1+i%2,0);}
 Tree(24.92f,9.9f*s,1.37f);
 Bake("虹桥茶坊 · 彩棚相连");
 for(int i=0;i<3;i++){
 At(36.6f+6.35f*i,0,5+s*(14.47f+i*.36f),s>0?0:180,1.08f);
 House((i+2)%3,s>0?2+i%2:1,1);}
 Yard(43,5+19*s,15);Yard(40.5f,5+10.69f*s,9);
 for(int i=0;i<4;i++)Tree(33+5*i,5+21.92f*s,1.15f);
 Tower(44,5+s*27,5,.9f);
 Tower(66,5+s*24,4,1.07f);
 Tower(23,29*s,4,.91f);
 Bake("古城 · 叠阁与坊墙");
 for(int z=0;z<4;z++){
 float x=Mid(z);At(x,0,Road(x));B(0,.021f,s*9.57f,19,.069f,2.63f,0xebc98e,188);
 B(-8.97f,.034f,s*6.45f,1.42f,.062f,7.39f,wall,188);
 for(int k=-1;k<2;k+=2){float a=k*8.24f;
 Rod(P(a,0,s*3.35f),P(a,3.23f,s*3.35f),.10f,red);
 B(a,3.18f,s*3.35f,1.29f,.12f,.18f,beam);
 for(int j=-1;j<=1;j+=2)Light(a+j*.48f,2.74f,s*3.35f,1.16f);}}
 Bake("春灯长街");
 }
 At(0,0,0);
 for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2){
 float x=7.13f*j;
 B(x,2.1f,2.37f*k,.226f,4.2f,.226f,red);
 B(x,4.31f,2.37f*k,.34f,.22f,.34f,gold);
 for(int i=0;i<7;i++){
 V A(int n)=>P(x*(1-n/7f),4.16f+.89f*n/7-.49f*M.Sin(n*.449f),k*2.37f);
 L(A(i),A(i+1),.033f,gold);
 if(i%2==1){V p=A(i);Light(p.x,p.y-.32f,p.z,1.07f);}}}
 for(int k=-1;k<=1;k+=2)B(0,3.41f,k*2.37f,.14f,3.42f,.14f,red);
 Bake("虹桥灯串");
 }
}
