Shader "River/Ink"{
Properties{_MainTex("Font",2D)="white"{}}
SubShader{Pass{ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;float _Picture;
struct v2f{float4 p:SV_POSITION;fixed4 tint:COLOR;float2 uv:TEXCOORD0;};
v2f vert(appdata_full v){v2f o;o.p=UnityObjectToClipPos(v.vertex);o.tint=v.color;o.uv=v.texcoord;return o;}
fixed4 frag(v2f i):SV_Target{fixed4 pix=tex2D(_MainTex,i.uv);return fixed4(i.tint.rgb*lerp(1,pix.rgb,_Picture),i.tint.a*pix.a);}
ENDCG
}}}
