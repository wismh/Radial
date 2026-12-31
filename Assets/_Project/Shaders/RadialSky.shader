// Plain gradient: it covers the whole screen, so every operation here is paid for by every pixel.
Shader "Radial/Sky"
{
    Properties
    {
        _Top ("Top", Color) = (0.314, 0.569, 0.494, 1)
        _Middle ("Middle", Color) = (0.533, 0.694, 0.478, 1)
        _Bottom ("Bottom", Color) = (0.702, 0.784, 0.463, 1)
        _Wave ("Wave: xy, radius, strength", Vector) = (0, 0, 0, 0)
        _View ("View: centre y, half height", Vector) = (0, 7.5, 0, 0)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Background" "RenderType" = "Background" }
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Top;
                half4 _Middle;
                half4 _Bottom;
                float4 _Wave;
                float4 _View;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 world : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION)
            {
                Varyings output;
                output.world = TransformObjectToWorld(position).xy;
                output.position = TransformWorldToHClip(float3(output.world, 0));
                return output;
            }

            float Hash(float2 p)
            {
                p = frac(p * float2(0.1031, 0.1030));
                p += dot(p, p.yx + 33.33);
                return frac((p.x + p.y) * p.x);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float height = saturate((input.world.y - _View.x) / (_View.y * 2) + 0.5);
                half3 color = height > 0.5
                    ? lerp(_Middle.rgb, _Top.rgb, height * 2 - 1)
                    : lerp(_Bottom.rgb, _Middle.rgb, height * 2);

                float wave = abs(length(input.world - _Wave.xy) - _Wave.z);
                color += _Wave.w * 0.35 * smoothstep(1.6, 0, wave);

                // Eight bits are not enough for such a slow gradient: break the bands with noise.
                color += (Hash(input.position.xy) - 0.5) / 255.0;
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
