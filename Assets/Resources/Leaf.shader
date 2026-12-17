Shader "River/Leaf" {
Properties{_MainTex("Sprig",2D)="white"{}}
SubShader {Tags{"Queue"="AlphaTest" "RenderType"="TransparentCutout"} Cull Off
CGINCLUDE
#include "UnityCG.cginc"
sampler2D _MainTex;float _Dusk,_Amber,_Quick;
float3 Drift(float3 p,float t){
 float gust=sin(_Time.y*1.15+p.x*.36+p.z*.57);
 float swing=.066*gust+.019*sin(_Time.y*2.51+p.z*1.2+p.x*.66);
 return p+float3(swing,.012*gust,swing*.39)*t;}
ENDCG
Pass {
AlphaToMask On
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
struct vo {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;UNITY_FOG_COORDS(1)};
vo vert(appdata_full v){
 vo o;float3 p=Drift(mul(unity_ObjectToWorld,v.vertex).xyz,v.texcoord.y);
 o.pos=UnityWorldToClipPos(p);o.uv=v.texcoord;
 float high=saturate((p.y-1.4)*.245);
 float diff=.77+.21*high+.081*sin(p.x*1.5+p.z-.7*p.y);
 float3 tint=lerp(float3(.83,.86,1.05),float3(1.15,1.11,.93),high);
 float3 c=v.color.rgb*diff*tint;
 c*=lerp(float3(1.04,1.,.98),float3(.38,.47,.68),_Dusk)+_Amber*float3(.21,.04,0);
 o.color=float4(c,high);
 UNITY_TRANSFER_FOG(o,o.pos);return o;}
half4 frag(vo i):SV_Target{
 half4 s=tex2D(_MainTex,i.uv);
 float aa=max(.1,fwidth(s.a)*.8);
 float3 light=s.rgb/max(.04,s.a);
 float a=saturate((s.a-.38)/aa+.5);
 clip(a-lerp(.06,.50,_Quick));
 half3 c=i.color.rgb*(.38+.84*light);
 c+=float3(.036,.027,.045)+float3(.074,.051,.015)*i.color.w*smoothstep(.74,.95,light.r)*(1-_Dusk);
 half4 col=half4(c,a);
 UNITY_APPLY_FOG(i.fogCoord,col);return col;}
ENDCG
}
Pass { Tags {"LightMode"="ShadowCaster"} ZWrite On
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_shadowcaster
struct vf{V2F_SHADOW_CASTER;float2 uv:TEXCOORD1;};
vf vert(appdata_full v){vf o;o.uv=v.texcoord;v.vertex.xyz=Drift(v.vertex.xyz,v.texcoord.y);TRANSFER_SHADOW_CASTER(o) return o;}
float4 frag(vf i):SV_Target{clip(tex2D(_MainTex,i.uv).a-.48);SHADOW_CASTER_FRAGMENT(i)}
ENDCG
}
}}
