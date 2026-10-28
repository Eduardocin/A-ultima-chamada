Shader "UltimaChamada/Experiments/FountainFallingWater"
{
    Properties
    {
        [PerRendererData] _MainTex("Original sprite",2D)="white"{}
        _Strength("Flow opacity",Range(0,1))=.85
        _SplashScale("Impact splash size",Range(1,3))=1
    }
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
            TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float _Strength;float _SplashScale;
            CBUFFER_END
            V Vert(A i){V o;o.positionCS=TransformObjectToHClip(i.positionOS);o.uv=i.uv;o.color=i.color;return o;}
            // Coordinates are pixels from the top of this particular 297x290 source sprite.
            float2 Flow(float2 p,float2 start,float2 end,float width,float bow,float phase,float waterPigment)
            {
                float t=(p.y-start.y)/(end.y-start.y);
                float clamped=saturate(t);
                float x=lerp(start.x,end.x,clamped)+sin(clamped*3.141593)*bow;
                x+=sin(clamped*17-_Time.y*6+phase)*.25;
                float w=width*lerp(.8,1.18,clamped);
                float crossSection=1-smoothstep(w*.28,w*.52,abs(p.x-x));
                float ends=smoothstep(-.015,.06,t)*(1-smoothstep(.92,1.015,t));
                // Constant phase moves toward increasing t, hence down from the rim to the receiving pool.
                float pulse=pow(.5+.5*cos((clamped*3.4-_Time.y*2.3+phase)*6.283185),7);
                float alpha=crossSection*ends*(.55+.4*pulse);
                float radius=(1.3+frac(_Time.y*1.8+phase)*3.2)*_SplashScale;
                float ellipse=length((p-end)/float2(radius,radius*.36));
                float splash=(1-smoothstep(.12,.5,abs(ellipse-1)))*(1-frac(_Time.y*1.8+phase))*.45*waterPigment;
                return float2(max(alpha,splash),pulse*crossSection*ends);
            }
            half4 Frag(V i):SV_Target
            {
                float2 p=float2(i.uv.x*297,(1-i.uv.y)*290);
                half4 source=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
                float water=smoothstep(.012,.075,source.b-source.r)*smoothstep(-.012,.035,source.b-source.g)*source.a;
                float2 flow=Flow(p,float2(133,99),float2(126,124),3.8,-1.1,0,water);
                flow=max(flow,Flow(p,float2(176,99),float2(184,124),3.8,1.1,.3,water));
                flow=max(flow,Flow(p,float2(116,166),float2(107,193),4.8,-1.4,.6,water));
                flow=max(flow,Flow(p,float2(184,169),float2(193,193),4.8,1.4,.9,water));
                half3 color=lerp(half3(.28,.73,.95),half3(.88,.98,1),saturate(.28+flow.y*.72));
                return half4(color,saturate(flow.x*_Strength)*i.color.a);
            }
            ENDHLSL
        }
    }
}
