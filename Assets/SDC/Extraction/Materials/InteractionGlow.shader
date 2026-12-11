Shader "SDC/Interaction Glow"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (0, 4, 8, 1)
        _Opacity ("Opacity", Range(0,1)) = 0.2
        _Beam ("Beam", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Opacity, _Beam;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float2 uv : TEXCOORD2; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.world = TransformObjectToWorld(input.position.xyz);
                output.position = TransformWorldToHClip(output.world);
                output.normal = TransformObjectToWorldNormal(input.normal);
                output.uv = input.uv;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float facing = saturate(abs(dot(normalize(input.normal), GetWorldSpaceNormalizeViewDir(input.world))));
                float rim = pow(1 - facing, 3);
                float pulse = 0.8 + 0.2 * sin(_Time.y * 2 + input.world.y * 0.8);
                float alpha = lerp(rim, pow(facing, 1.5), _Beam) * _Opacity;
                alpha *= lerp(1, 1 - smoothstep(0.75, 1, input.uv.y), _Beam);
                return half4(_Color.rgb * pulse, alpha);
            }
            ENDHLSL
        }
    }
}
