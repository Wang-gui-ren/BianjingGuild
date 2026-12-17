Shader "River/Timber"{
SubShader {Tags {"RenderType"="Opaque"}
CGPROGRAM
#pragma surface surf Porcelain fullforwardshadows addshadow noambient novertexlights
#pragma target 3.5
#include "UnityCG.cginc"
float4 _Picked;
float _Dusk,_Amber,_HasStreet;
sampler2D _StreetMirror,_PondWaves;float _FlowTime;
struct Input{float4 color:COLOR;float3 worldPos;float3 worldNormal;float4 screenPos;};
half4 LightingPorcelain(SurfaceOutput s,half3 lightDir,half3 viewDir,half atten){
 half a=dot(s.Normal,lightDir);
 half diffuse=.28*saturate(a)+.72*smoothstep(-.06,.22,a);
 half rim=pow(saturate(1.-dot(viewDir,s.Normal)),4.)*saturate(a+.13);
 half3 c=(_LightColor0.rgb*atten)*(.62*s.Albedo*diffuse+.15*rim);
 return half4(c,1);
}
void surf(Input i,inout SurfaceOutput o){
 float3 p=i.worldPos;float3 c=i.color.rgb;
 float A=round(i.color.a*255.);
 float day=1.-_Dusk;
 float v=saturate(i.worldNormal.y);
 float t=sin(p.x*.31+sin(.19*p.z)*2.)*.44+sin(p.z*.48+.15*p.x)*.34+sin(.72*p.x+p.z*.78)*.22;
 if(A==32||A==35){
 float road=p.x>22?min(5.,(p.x-22.)*.665):p.x< -49?sin((p.x+49.)*.16)*3.3:0;
 float edge=abs(p.z-road)+.69*t;
 c=lerp(float3(.41,.73,.52),float3(.81,.87,.46),smoothstep(-.85,.45,t));
 c=lerp(c,float3(.98,.86,.57),.66*smoothstep(.46,.82,t));
 c=lerp(c,float3(.95,.78,.55),1.-smoothstep(3.,7.,edge));
 c=lerp(c,float3(.67,.76,.50),.43*smoothstep(19.,36.,edge));
 }
 if(A==87){float d=abs(p.x-(p.x<-27?-40:p.x<0?-15:p.x<28?15:43));float k=max(abs(d-round(d/5.45)*5.45),abs(abs(p.z-(p.x>28?5:0))-5.6));
 c=lerp(float3(.86,.76,.56),float3(.85,.63,.41),smoothstep(1.99,2.05,k))+.043*t;
 if(k>2.23&&k<2.32)c=float3(1.,.93,.64);}
 if(A==188||A==183){c=float3(.86,.75,.64)*(.96+t*.039);if(A==183)c+=float3(.01,.045,.09);}
 if(A==124||A==181||A==171||A==142)c=lerp(c,float3(.62,.66,.74),.47)+.06*v;
 if(A==119)c=float3(1.,.91,.74)*(.89+.11*saturate(p.y*.8));
 if(A==169||A==177)c=lerp(c,float3(.87,.42,.24),.46);
 if(A==64)c=float3(.99,.69,.41)*(.87-.39*_Dusk);
 if(A==163||A==158)c*=.79+.18*v+.08*sin(p.y*3.6)+.04*t;
 if(A==96)c*=.73+.31*v+.15*smoothstep(-.2,.4,t)+.08*sin(p.y*1.4+p.x*.46);
 if(A==189){
 float2 wave=tex2D(_PondWaves,p.xz*float2(.064,.17)+float2(-.025,.013)*_FlowTime).rg-.5;
 c=lerp(c,float3(.19,.71,.71),.58)+wave.x*.115+.21*smoothstep(.23,.37,wave.y+.36*wave.x); }
 if(A==93)c*=.84+.22*v+.09*t+.055*smoothstep(.48,.56,sin(p.x*4.+p.y*6.5)*sin(p.z*4.4));
 float3 base=lerp(float3(.43,.48,.595),float3(.235,.305,.50),_Dusk);
 if(A==163)c*=.962+.014*sin(p.y*23.)*(1-smoothstep(.03,.17,fwidth(p.y)));
 if(A==32||A==188||A==183||A==87)c*=1.-.12*smoothstep(.1,.47,sin(p.x*.28-p.z*.15)*cos(.54*p.z+p.x*.29));
 o.Albedo=c;
 o.Emission=c*base+float3(.052,.032,.054)*(.74+.26*v);
 if(A==255){o.Albedo=c*.17;o.Emission=lerp(float3(1,.72,.33),float3(1,.64,.20),_Dusk)+.09*c;}
 if(A==96||A==93||A==32){float mist=.72*smoothstep(23.,53.,abs(p.z))*(1.-smoothstep(1.,18.,p.y));o.Emission=lerp(o.Emission,0.,mist*.48);o.Emission+=mist*lerp(float3(.39,.46,.51),float3(.088,.119,.164),_Dusk);}
 if(A==66){o.Emission=lerp(float3(.62,.76,.85),float3(.25,.31,.51),_Dusk)+.08*c;o.Albedo=0;}
 float2 dif=abs(p.xz-_Picked.xz);
 o.Emission+=float3(.22,.14,.026)*_Picked.w*(1.-smoothstep(2.38,2.89,max(dif.x,dif.y)));
 float river=saturate(1.-abs(p.x)*.105)*saturate(1.-abs(p.z)*.24);
 o.Emission+=float3(.25,.085,.014)*_Dusk*(river+.68*saturate(1.-abs(p.x-76)*.26));
 #ifndef UNITY_PASS_FORWARDADD
 if(_HasStreet>.5&&(A==183||A==188)){float2 scr=i.screenPos.xy/max(.00001,i.screenPos.w);
 float3 refc=tex2D(_StreetMirror,scr+.001*t).rgb;o.Emission=lerp(o.Emission,refc,.19);}
 #endif
}
ENDCG
} FallBack "Diffuse"}
