Shader "SDC/Day Sky"
{
    Properties
    {
        _SkyColor ("Sky", Color) = (0.16, 0.46, 0.85, 1)
        _HorizonColor ("Horizon", Color) = (0.72, 0.88, 1, 1)
        _CloudColor ("Clouds", Color) = (1, 0.99, 0.96, 1)
        _SunDirection ("Sun Direction", Vector) = (0.4,0.7,0.4,0)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            float4 _SkyColor, _HorizonColor, _CloudColor;
            float4 _SunDirection;
            struct Varyings { float4 position : SV_POSITION; float3 direction : TEXCOORD0; };
            Varyings Vert(float4 vertex : POSITION)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.direction = vertex.xyz;
                return output;
            }
            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float Noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(cell), Hash(cell + float2(1, 0)), f.x),
                    lerp(Hash(cell + float2(0, 1)), Hash(cell + 1), f.x), f.y);
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);
                float height = saturate(direction.y);
                float3 sky = lerp(_HorizonColor.rgb, _SkyColor.rgb, pow(height, 0.45));
                float2 p = direction.xz / max(0.16, direction.y + 0.2) * 2.2 + 13;
                float clouds = Noise(p) * 0.55 + Noise(p * 2.1) * 0.28 + Noise(p * 4.3) * 0.12 + Noise(p * 8.2) * 0.05;
                float coverage = smoothstep(0.52, 0.72, clouds) * smoothstep(0.015, 0.12, direction.y);
                float3 cloudColor = lerp(float3(0.76, 0.84, 0.94), _CloudColor.rgb, smoothstep(0.5, 0.75, clouds));
                sky = lerp(sky, cloudColor, coverage);
                float sun = saturate(dot(direction, normalize(_SunDirection.xyz)));
                sky += float3(1, 0.85, 0.61) * (pow(sun, 1000) * 1.8 + pow(sun, 30) * 0.08) * (1 - coverage);
                return half4(sky, 1);
            }
            ENDHLSL
        }
    }
}
