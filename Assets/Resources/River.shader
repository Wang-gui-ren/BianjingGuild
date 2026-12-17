Shader "River/Canal"{
Properties{ _Mirror("Mirror",2D)="black"{} _Ripples("Ripples",2D)="gray"{} }
SubShader{Tags{"Queue"="Geometry+10" "RenderType"="Opaque"}
Pass{Cull Off
CGPROGRAM
#pragma target 3.5
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
sampler2D _Mirror,_Ripples;
float4 _Mirror_TexelSize,_Skiff;
float _FlowTime,_Glints,_Dusk,_Quick,_Fine,_Amber;
struct v2f{ float4 pos:SV_POSITION;float4 screen:TEXCOORD0;float3 w:TEXCOORD1;UNITY_FOG_COORDS(2) };
v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.screen=ComputeScreenPos(o.pos);o.w=mul(unity_ObjectToWorld,v.vertex).xyz; UNITY_TRANSFER_FOG(o,o.pos);return o;}
// Advect two tiled wave fields in river coordinates. The staggered crossfade
// resets the shear before the banks get stretched into thin lines.
float2 drift(float2 baseUV,float speed,float phase) {
 return tex2D(_Ripples,baseUV+float2(0,speed*(phase-.5))).rg-.5;}
fixed4 frag(v2f i):SV_Target{
 float2 uv=i.screen.xy/i.screen.w;
 float z=i.w.z, t=_FlowTime;
 float center=clamp(max(0,z-11.)*.49+min(0,z+14.)*.48,-14.,13.);
 float x=i.w.x-center;
 float bank=saturate(abs(x)/6.24);
 float speed=.66-.48*bank*bank+.12*exp2(-z*z*.078);
 float travel=z+.30*t;
 float2 river=float2(x,travel);
 float2 st=river*float2(.041,.087);
 float phase=frac(t*.154);
 float2 large=lerp(drift(st,(speed-.3)*.565,phase),drift(st,(speed-.3)*.565,frac(phase+.5)),abs(phase*2.-1.));
 float2 small=tex2D(_Ripples,river*float2(.093,.23)+large*.07+float2(.014*t,.059*t)).ba-.5;
 float footprint=length(fwidth(i.w.xz));
 float detail=(1.-smoothstep(.035,.25,footprint))*(1.-.54*_Quick);
 float2 wave=river*float2(.115,.41)+float2(-.011,.117)*t+large*.105;
 float2 riff=tex2D(_Ripples,wave).rg-.5;
 float2 slope=.75*large+(.63*small+.59*riff)*detail;
 float rim=6.2-abs(x);
 float shoal=1.-smoothstep(.0,2.1,rim+large.y*.49);
 float froth=(1.-smoothstep(.02,.23,abs(rim-.18+.19*large.x)))*smoothstep(-.20,.13,large.y+.42*small.x);
 float2 p=i.w.xz-_Skiff.xy;
 float along=dot(p,_Skiff.zw),across=abs(dot(p,float2(_Skiff.w,-_Skiff.z)));
 float wedge=across-(.88-along*.265)+.32*small.x+.08*large.x;
 float wakeFade=(1.-smoothstep(1.1,6.9,-along))*(1.-smoothstep(0.,2.1,along));
 float wake=(1.-smoothstep(.015,.165,abs(wedge)))*wakeFade;
 wake+=.52*(1.-smoothstep(.01,.11,abs(wedge-.26-.11*riff.x)))*wakeFade;
 float bow=1.-smoothstep(.05,.23,abs(length(float2(across,along*.306))-.89+.14*small.y));
 slope+=float2(.21,.15)*(wake+bow);
 float2 screenSlope=float2(dot(slope,UNITY_MATRIX_V[0].xz),dot(slope,UNITY_MATRIX_V[2].xz));
 float2 offset=screenSlope*float2(.024,.056)*(.43+.57*detail);
 float2 q=clamp(uv+offset,.002,.998);
 float3 refl=tex2D(_Mirror,q).rgb;
 if(_Fine>.5){
  float2 tap=float2(.49,1.52)*_Mirror_TexelSize.xy;
  refl=refl*.5+.25*(tex2D(_Mirror,q+tap).rgb+tex2D(_Mirror,q-tap).rgb);}
 float3 V=normalize(_WorldSpaceCameraPos-i.w);
 float fresnel=1.-abs(V.y);
 float3 color=lerp(float3(.045,.535,.594),float3(.054,.20,.34),_Dusk);
 color+=lerp(float3(.26,.27,.15),float3(.07,.10,.11),_Dusk)*shoal;
 color+=large.y*.084+float3(.021,.058,.045)*_Amber;
 float shade=smoothstep(1.62,3.67,abs(z+.19*large.x));
 color*=.64+.36*shade;
 float3 c=lerp(color,refl,.27+.48*fresnel*fresnel);
 float spec=smoothstep(.215,.37,slope.y-.21*abs(slope.x))*(.28+.72*detail)*shade;
 float streak=smoothstep(.16,.32,riff.y+.49*small.y)*smoothstep(-.07,.14,large.x)*detail;
 float bands=sin(16.*(z+t*.55)+7.*large.x+3.8*small.x+1.2*riff.y+x*.7);
 float lace=smoothstep(.84,.99,bands)*smoothstep(.10,.28,riff.x+small.y)*detail;
 c+=float3(.018,.046,.052)*(riff.x+small.x)*detail;
 float foam=saturate(froth*.52+wake*(.24+.65*small.x+.36*riff.y)+bow*.27);
 c+=_Glints*lerp(float3(1,.98,.83),float3(.84,.81,1.),_Dusk)*(.26*spec+.26*streak+.35*foam+.37*lace);
 c+=max(0.,refl.r-refl.b)*float3(.33,.15,.015)*_Dusk;
 float4 col=float4(c,1);UNITY_APPLY_FOG(i.fogCoord,col);return col;}
ENDCG
}
}}
