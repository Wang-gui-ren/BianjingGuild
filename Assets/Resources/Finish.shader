Shader "River/Finish"{
Properties{_MainTex("Image",2D)="white"{}}
SubShader{Cull Off ZWrite Off ZTest Always Pass{
CGPROGRAM
#pragma target 3.5
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;float4 _MainTex_TexelSize;
UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
float _Dusk,_Fine,_Lift;
float Z(float2 uv){return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));}
half4 frag(v2f_img i):SV_Target{
float2 p=i.uv-.5;float3 c=tex2D(_MainTex,i.uv).rgb;float2 uv=i.uv;
#if UNITY_UV_STARTS_AT_TOP
if(_MainTex_TexelSize.y<0)uv.y=1.-uv.y;
#endif
float depth=Z(uv),r=min(17.,268./max(1.,depth));
 // Gentle subpixel resolve along high-contrast silhouettes, before the HUD.
 float2 pixel=abs(_MainTex_TexelSize.xy);
 float3 kL=tex2D(_MainTex,i.uv-float2(pixel.x,0)).rgb;
 float3 kR=tex2D(_MainTex,i.uv+float2(pixel.x,0)).rgb;
 float3 kU=tex2D(_MainTex,i.uv+float2(0,pixel.y)).rgb;
 float3 kD=tex2D(_MainTex,i.uv-float2(0,pixel.y)).rgb;
 float3 lum=float3(.299,.587,.114);
 float2 grad=float2(dot(kL-kR,lum),dot(kD-kU,lum));
 float edge=smoothstep(.13,.48,length(grad));
 float3 tangent=abs(grad.x)>abs(grad.y)?kU+kD:kL+kR;
 c=lerp(c,.5*tangent,.29*edge);
float ao=0.;
float3 bloom=0;
[unroll] for(int k=0;k<8;k++){
float2 a=float2(cos(k*2.4),sin(k*2.4));
float2 d=a*abs(_MainTex_TexelSize.xy);
float v=depth-Z(uv+d*(1.42+.124*r*k));
ao+=saturate((v-.012-depth*.00076)*12.)*saturate(1.-v*1.18);
float3 b=tex2D(_MainTex,i.uv+d*(1.8+k*1.53)).rgb;
bloom+=b*smoothstep(.61,1.,b.r)*saturate((b.r-b.b)*2);}
if(_Fine>.5){
[unroll]for(int j=0;j<6;j++){
float2 a=float2(cos(j*2.4+.6),sin(j*2.4+.6))*abs(_MainTex_TexelSize.xy);
float v=depth-Z(uv+a*(.7+.069*r*j));
ao+=saturate((v-.008-depth*.0005)*19.)*saturate(1.-v*2.35);}}
c*=1.-min(.28,ao*(.032-.014*_Fine));
c+=bloom*(.013+.027*_Dusk);
c=lerp(c,dot(c,float3(.299,.587,.114)),.006);
c=(c-.44)*1.035+.44;
c=c*float3(1.018,1.013,1.003)+float3(.013,.02,.029);
c-=.39*max(c-.84,0.);
c+=_Lift*(.121+.085*_Dusk)*saturate(1.-c)*sqrt(saturate(c));float vignette=1-dot(p,p)*.21;
return half4(c*vignette,1);}
ENDCG
}}}
