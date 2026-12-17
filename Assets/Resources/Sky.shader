Shader "River/Heavens"{
SubShader{Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"} Cull Off ZWrite Off
Pass{
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct vout {float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
vout vert(appdata_base v){vout o;o.pos=UnityObjectToClipPos(v.vertex);o.dir=v.vertex.xyz;return o;}
float _Dusk,_Amber;float hash(float2 p){float3 q=frac(float3(p.xyx)*.1023);q+=dot(q,q.yzx+31.23);return frac((q.x+q.y)*q.z);}
float n(float2 p){float2 a=frac(p),b=floor(p);a=a*a*(3.-2.*a);return lerp(lerp(hash(b),hash(b+float2(1,0)),a.x),lerp(hash(b+float2(0,1)),hash(b+1.),a.x),a.y);}
float4 frag(vout i):SV_Target{
float3 d=normalize(i.dir);float2 p=d.xz/(max(.024,d.y+.08))*1.18+_Time.y*.005;
float cloud=n(p)*.53+n(p*2.4)*.24+n(p*5.8)*.15+n(p*11.9)*.08;
float3 sky=lerp(float3(.99,.87,.7),float3(.30,.70,.97),saturate(pow(max(d.y,0.),.62)*1.48));
float b=saturate(dot(d,normalize(float3(.8,.33,.5))));
sky=lerp(sky,sky*float3(.41,.48,.61)+float3(.21,.073,.028)*saturate(1-d.y*5),_Dusk);sky=lerp(sky,float3(.94,.654,.438)*(1.-.48*saturate(d.y*2.4)),_Amber*.78);
sky=lerp(sky,float3(1,.97,.87)*lerp(float3(1,1,1),float3(.39,.41,.65),_Dusk),smoothstep(.48,.52,cloud)*.93);sky+=step(.997,hash(floor(d.xy*186.)))*_Dusk*.65;sky+=pow(b,3300.)*float3(.94,.76,.49)*(_Amber+.17);
return float4(sky+(cloud-.5)*.15*saturate(d.y*5)+pow(b,13.)*float3(.23,.16,.11),1);}
ENDCG
}}}
