Shader "UltimaChamada/Experiments/FountainWaterShimmer"
{
    Properties
    {
        [PerRendererData] _MainTex("Original sprite",2D)="white"{}
        _GlowColor("Glint",Color)=(0.65,0.95,1,1)
        _Strength("Strength",Range(0,1))=0.26
        _DebugMask("Show water mask",Float)=0
    }
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
        Cull Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Tags {"LightMode"="Universal2D"}
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes {float3 positionOS:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
            struct Varyings {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
            TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _GlowColor;float _Strength;float _DebugMask;
            CBUFFER_END
            Varyings Vert(Attributes v)
            {Varyings o;o.positionCS=TransformObjectToHClip(v.positionOS);o.uv=v.uv;o.color=v.color;return o;}
            float Ellipse(float2 uv,float2 center,float2 radius)
            {float d=length((uv-center)/radius);return 1-smoothstep(.94,1,d);}
            half4 Frag(Varyings i):SV_Target
            {
                half4 original=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
                // Analytic basin regions plus the original blue pigment exclude stone, flowers and pedestal.
                float outer=Ellipse(i.uv,float2(.502,.455),float2(.377,.224));
                float innerStructure=Ellipse(i.uv,float2(.522,.538),float2(.226,.152));
                float middle=Ellipse(i.uv,float2(.519,.548),float2(.162,.092));
                float top=Ellipse(i.uv,float2(.519,.717),float2(.074,.038));
                float pigment=smoothstep(.012,.075,original.b-original.r)*smoothstep(-.012,.035,original.b-original.g);
                float mask=saturate(max(outer*(1-innerStructure),max(middle,top))*pigment)*original.a;
                float time=_Time.y;
                float band=pow(.5+.5*sin(i.uv.y*105+sin(i.uv.x*35+time*.8)*1.4-time*2.2),12);
                float fleck=pow(saturate(sin(i.uv.x*91+time*1.1)*sin(i.uv.y*113-time*.7)),18);
                float alpha=mask*_Strength*(band*.8+fleck*.7);
                return _DebugMask>.5?half4(.15,1,.7,mask*.85):half4(_GlowColor.rgb,alpha*i.color.a);
            }
            ENDHLSL
        }
    }
}
