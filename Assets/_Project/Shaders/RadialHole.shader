// Field of the hole on one flat quad: waves, ring and glow. The body of the hole is Radial/Funnel.
Shader "Radial/Hole"
{
    Properties
    {
        _Sizes ("Field radius, disc radius, quad size, presence", Vector) = (4, 1.2, 9, 1)
        _Phases ("Wave", Vector) = (0, 0, 0, 0)
        _State ("Intake, alarm", Vector) = (0, 0, 0, 0)
        _RingTop ("Ring top", Color) = (0.60, 0.93, 0.80, 1)
        _RingBottom ("Ring bottom", Color) = (0.894, 1, 0.729, 1)
        _Glow ("Glow", Color) = (1, 0.96, 0.82, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Background+200" "RenderType" = "Transparent" }
        Blend One OneMinusSrcAlpha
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

            #define WAVES 3

            CBUFFER_START(UnityPerMaterial)
                float4 _Sizes;
                float4 _Phases;
                float4 _State;
                half4 _RingTop;
                half4 _RingBottom;
                half4 _Glow;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 local : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.local = position.xy * _Sizes.z;
                return output;
            }

            float Line(float distance, float halfWidth, float pixel)
            {
                return saturate((halfWidth - abs(distance)) / pixel + 0.5);
            }

            half4 Over(half4 below, half3 color, float alpha)
            {
                return half4(color * alpha, alpha) + below * (1 - alpha);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.local;
                float r = length(p);
                float pixel = max(fwidth(p.x), 1e-4);
                float field = _Sizes.x;
                float presence = _Sizes.w;
                half4 color = 0;

                half3 ringColor = lerp(_RingBottom.rgb, _RingTop.rgb, saturate(p.y / field * 0.5 + 0.5));

                // Waves are born on the ring and shrink towards the centre: "this way everything goes".
                for (int i = 0; i < WAVES; i++)
                {
                    float phase = frac(_Phases.x + i / (float)WAVES);
                    float radius = field * (1 - phase * 0.85);
                    float alpha = Line(r - radius, lerp(0.022, 0.01, phase), pixel) * (1 - phase) * 0.55;
                    color = Over(color, ringColor, alpha * presence);
                }

                float ring = Line(r - field, 0.026, pixel);
                float halo = exp(-abs(r - field) * 9) * 0.22;
                color = Over(color, ringColor, max(ring, halo) * presence);

                float disc = _Sizes.y;
                float glow = exp(-max(r - disc, 0) * lerp(5, 2.2, _State.x)) * _State.x * 0.55;
                return Over(color, _Glow.rgb, glow * step(0.01, disc));
            }
            ENDHLSL
        }
    }
}
