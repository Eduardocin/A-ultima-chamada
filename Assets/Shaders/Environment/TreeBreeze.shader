// Local adaptation of the installed URP Sprite-Lit-Default; package source remains unchanged.
Shader "UltimaChamada/Environment/TreeBreeze"
{
    Properties
    {
        _BreezeUv("Breeze UV displacement", Float) = 0
        _BreezeTime("Breeze time", Float) = 0
        _TreeUvRect("Source UV rectangle", Vector) = (0,0,1,1)
        _CanopyStart("Fixed trunk height", Range(0,1)) = 0.43
        _MainTex("Diffuse", 2D) = "white" {}
        _MaskTex("Mask", 2D) = "white" {}
        _NormalMap("Normal Map", 2D) = "bump" {}
        [MaterialToggle] _ZWrite("ZWrite", Float) = 0

        // Legacy properties. They're here so that materials using this shader can gracefully fallback to the legacy sprite shader.
        [HideInInspector] _Color("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _AlphaTex("External Alpha", 2D) = "white" {}
        [HideInInspector] _EnableExternalAlpha("Enable External Alpha", Float) = 0
    }

    SubShader
    {
        Tags {"Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite [_ZWrite]

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            #pragma vertex LitVertex
            #pragma fragment LitFragment

            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"

            // GPU Instancing
            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY
            #pragma multi_compile _ SKINNED_SPRITE

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color        : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_LIT_OUTPUTS
                half4 color        : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Lit2DCommon.hlsl"

            // NOTE: Do not ifdef the properties here as SRP batcher can not handle different layouts.
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _BreezeUv;
                float _BreezeTime;
                float4 _TreeUvRect;
                float _CanopyStart;
            CBUFFER_END

            // Leaves move by UV sampling; positions and the lower trunk stay fixed.
            float2 BreezeUv(float2 uv)
            {
                float2 localUv = (uv - _TreeUvRect.xy) / max(_TreeUvRect.zw, float2(0.0001,0.0001));
                float weight = smoothstep(_CanopyStart, 0.76, localUv.y);
                float t = _BreezeTime * 1.1;
                float wind = sin(t + localUv.y * 2) * 0.78 + sin(t * 0.61 + localUv.y * 5) * 0.22;
                uv.x -= wind * weight * _BreezeUv * _TreeUvRect.z;
                return uv;
            }


            Varyings LitVertex(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);

                Varyings o = CommonLitVertex(input);
                o.color = input.color * _Color * unity_SpriteColor;

                return o;
            }

            half4 LitFragment(Varyings input) : SV_Target
            {
                input.uv = BreezeUv(input.uv);
                return CommonLitFragment(input, input.color);
            }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode" = "NormalsRendering"}

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            #pragma vertex NormalsRenderingVertex
            #pragma fragment NormalsRenderingFragment

            // GPU Instancing
            #pragma multi_compile_instancing
            #pragma multi_compile _ SKINNED_SPRITE

            struct Attributes
            {
                COMMON_2D_NORMALS_INPUTS
                float4 color        : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_NORMALS_OUTPUTS
                half4   color           : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Normals2DCommon.hlsl"

            // NOTE: Do not ifdef the properties here as SRP batcher can not handle different layouts.
            CBUFFER_START( UnityPerMaterial )
                half4 _Color;
                float _BreezeUv;
                float _BreezeTime;
                float4 _TreeUvRect;
                float _CanopyStart;
            CBUFFER_END

            // Leaves move by UV sampling; positions and the lower trunk stay fixed.
            float2 BreezeUv(float2 uv)
            {
                float2 localUv = (uv - _TreeUvRect.xy) / max(_TreeUvRect.zw, float2(0.0001,0.0001));
                float weight = smoothstep(_CanopyStart, 0.76, localUv.y);
                float t = _BreezeTime * 1.1;
                float wind = sin(t + localUv.y * 2) * 0.78 + sin(t * 0.61 + localUv.y * 5) * 0.22;
                uv.x -= wind * weight * _BreezeUv * _TreeUvRect.z;
                return uv;
            }


            Varyings NormalsRenderingVertex(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);

                Varyings o = CommonNormalsVertex(input);
                o.color = input.color * _Color * unity_SpriteColor;

                return o;
            }

            half4 NormalsRenderingFragment(Varyings input) : SV_Target
            {
                // Setup instancing for SpriteFlip is used in NormalsRenderingShared
                SetUpSpriteInstanceProperties();

                input.uv = BreezeUv(input.uv);
                return CommonNormalsFragment(input, input.color);
            }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" "Queue"="Transparent" "RenderType"="Transparent"}

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            #pragma vertex UnlitVertex
            #pragma fragment UnlitFragment

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"
          
            // GPU Instancing
            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY SKINNED_SPRITE

            // NOTE: Do not ifdef the properties here as SRP batcher can not handle different layouts.
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _BreezeUv;
                float _BreezeTime;
                float4 _TreeUvRect;
                float _CanopyStart;
            CBUFFER_END

            // Leaves move by UV sampling; positions and the lower trunk stay fixed.
            float2 BreezeUv(float2 uv)
            {
                float2 localUv = (uv - _TreeUvRect.xy) / max(_TreeUvRect.zw, float2(0.0001,0.0001));
                float weight = smoothstep(_CanopyStart, 0.76, localUv.y);
                float t = _BreezeTime * 1.1;
                float wind = sin(t + localUv.y * 2) * 0.78 + sin(t * 0.61 + localUv.y * 5) * 0.22;
                uv.x -= wind * weight * _BreezeUv * _TreeUvRect.z;
                return uv;
            }


            Varyings UnlitVertex(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);

                Varyings o = CommonUnlitVertex(input);
                o.color = input.color *_Color * unity_SpriteColor;
                return o;
            }

            half4 UnlitFragment(Varyings input) : SV_Target
            {
                input.uv = BreezeUv(input.uv);
                return CommonUnlitFragment(input, input.color);
            }
            ENDHLSL
        }
    }
}
