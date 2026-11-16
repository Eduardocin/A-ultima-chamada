Shader "UltimaChamada/Experiments/FountainWaterDrop"
{
    Properties {_Color("Drop tint",Color)=(.65,.92,1,.8)}
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Tags {"LightMode"="Universal2D"}
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A {float3 positionOS:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
            struct V {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
            CBUFFER_END
            V Vert(A i){V o;o.positionCS=TransformObjectToHClip(i.positionOS);o.uv=i.uv;o.color=i.color*_Color;return o;}
            half4 Frag(V i):SV_Target
            {float d=length((i.uv-float2(.5,.5))/float2(.28,.48));return half4(i.color.rgb,i.color.a*(1-smoothstep(.55,1,d)));}
            ENDHLSL
        }
    }
}
