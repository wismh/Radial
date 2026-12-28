// Calm gradient with soft haze that drifts down as the balloon climbs. The hole bends the picture around itself.
Shader "Radial/Sky"
{
    Properties
    {
        _Top ("Top", Color) = (0.314, 0.569, 0.494, 1)
        _Middle ("Middle", Color) = (0.533, 0.694, 0.478, 1)
        _Bottom ("Bottom", Color) = (0.702, 0.784, 0.463, 1)
        _Hole ("Hole: xy, lens", Vector) = (0, 0, 0, 0)
        _Wave ("Wave: xy, radius, strength", Vector) = (0, 0, 0, 0)
        _View ("View: centre y, half height", Vector) = (0, 7.5, 0, 0)
        _Haze ("Haze", Range(0, 0.3)) = 0.09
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
                float4 _Hole;
                float4 _Wave;
                float4 _View;
                half _Haze;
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

            float Noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = p - cell;
                f = f * f * (3 - 2 * f);
                return lerp(
                    lerp(Hash(cell), Hash(cell + float2(1, 0)), f.x),
                    lerp(Hash(cell + float2(0, 1)), Hash(cell + float2(1, 1)), f.x), f.y);
            }

            // Layers further away climb with the camera and so seem to move slower.
            float Layer(float2 world, float depth, float2 scale)
            {
                float2 p = float2(world.x, world.y - _View.x * depth) * scale + depth * 37;
                return smoothstep(0.45, 0.85, Noise(p) * 0.65 + Noise(p * 2.1) * 0.35);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 world = input.world;
                float2 toHole = _Hole.xy - world;
                float distanceToHole = length(toHole) + 0.001;
                world += toHole / distanceToHole * _Hole.z * exp(-distanceToHole * 0.45);

                float height = saturate((world.y - _View.x) / (_View.y * 2) + 0.5);
                half3 color = height > 0.5
                    ? lerp(_Middle.rgb, _Top.rgb, height * 2 - 1)
                    : lerp(_Bottom.rgb, _Middle.rgb, height * 2);

                float haze = Layer(world, 0.75, float2(0.16, 0.42)) * 0.55 + Layer(world, 0.45, float2(0.27, 0.7)) * 0.45;
                color += haze * _Haze;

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
