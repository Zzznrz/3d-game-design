Shader "SDC/Soft Toon"
{
    Properties
    {
        _BaseMap ("Texture", 2D) = "white" {}
        [MainColor] _BaseColor ("Color", Color) = (1,1,1,1)
        _AmbientColor ("Shade Light", Color) = (0.4,0.44,0.5,1)
        _Portrait ("Character Light", Range(0,1)) = 0
        _Cull ("Cull", Float) = 0
        _Cutoff ("Cutoff", Float) = 0.5
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "SoftToon"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _AmbientColor;
                float _Cull, _Cutoff, _Portrait;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPosition : TEXCOORD1;
                half3 normal : TEXCOORD2;
                half fog : TEXCOORD3;
            };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.worldPosition = TransformObjectToWorld(input.position.xyz);
                output.position = TransformWorldToHClip(output.worldPosition);
                output.normal = TransformObjectToWorldNormal(input.normal);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.fog = ComputeFogFactor(output.position.z);
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                half3 normal = normalize(input.normal);
                Light sun = GetMainLight(TransformWorldToShadowCoord(input.worldPosition));
                half facing = dot(normal, sun.direction);
                half band = smoothstep(-0.12, 0.12, facing);
                half light = band * lerp(0.16, 1.0, sun.shadowAttenuation);
                AmbientOcclusionFactor ao = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(input.position));
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;
                half3 sky = half3(0.39, 0.46, 0.59) + _AmbientColor.rgb + SampleSH(normal) * 0.18;
                half3 shade = lerp(sky, half3(0.73, 0.77, 0.91), _Portrait);
                half3 direct = sun.color * half3(0.85, 0.75, 0.62) * light;
                half3 color = albedo * (shade * ao.indirectAmbientOcclusion + direct * ao.directAmbientOcclusion);
                half edge = 1 - saturate(dot(normal, GetWorldSpaceNormalizeViewDir(input.worldPosition)));
                color += _Portrait * smoothstep(0.58, 0.96, edge) * half3(0.04, 0.08, 0.12);
                color += half3(0.008, 0.012, 0.023) * (1 - light);
                return half4(MixFog(color, input.fog), 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
