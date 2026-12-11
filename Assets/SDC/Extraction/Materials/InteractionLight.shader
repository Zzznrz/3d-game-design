Shader "SDC/Interaction Light"
{
    Properties { [HDR] _Color ("Light Color", Color) = (4,0.1,0.2,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
            CBUFFER_END
            float4 Vert(float4 position : POSITION) : SV_POSITION { return TransformObjectToHClip(position.xyz); }
            half4 Frag() : SV_Target { return _Color; }
            ENDHLSL
        }
    }
}
