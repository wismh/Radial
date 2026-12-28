// The whole hole on one quad, from the bottom up: waves of the field, its ring, glow, rim, spiral, core.
Shader "Radial/Hole"
{
    Properties
    {
        _Sizes ("Field radius, disc radius, quad size, presence", Vector) = (4, 1.2, 9, 1)
        _Phases ("Spin, pulse, wave", Vector) = (0, 0, 0, 0)
        _Squash ("Axis xy, amount", Vector) = (1, 0, 0, 0)
        _State ("Intake, alarm", Vector) = (0, 0, 0, 0)
        _RingTop ("Ring top", Color) = (0.60, 0.93, 0.80, 1)
        _RingBottom ("Ring bottom", Color) = (0.894, 1, 0.729, 1)
        _RimDark ("Rim calm", Color) = (0.024, 0, 0, 1)
        _RimRed ("Rim pulse", Color) = (0.733, 0.188, 0.188, 1)
        _BladeLight ("Blade", Color) = (0.871, 0.875, 0.886, 1)
        _Core ("Core", Color) = (0.008, 0.102, 0.118, 1)
        _Glow ("Glow", Color) = (1, 0.96, 0.82, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+12" "RenderType" = "Transparent" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            #define BLADES 12.0
            #define WAVES 3
            #define RIM 0.2

            CBUFFER_START(UnityPerMaterial)
                float4 _Sizes;
                float4 _Phases;
                float4 _Squash;
                float4 _State;
                half4 _RingTop;
                half4 _RingBottom;
                half4 _RimDark;
                half4 _RimRed;
                half4 _BladeLight;
                half4 _Core;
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
                    float phase = frac(_Phases.z + i / (float)WAVES);
                    float radius = field * (1 - phase * 0.85);
                    float alpha = Line(r - radius, lerp(0.022, 0.01, phase), pixel) * (1 - phase) * 0.55;
                    color = Over(color, ringColor, alpha * presence);
                }

                float ring = Line(r - field, 0.026, pixel);
                float halo = exp(-abs(r - field) * 9) * 0.22;
                color = Over(color, ringColor, max(ring, halo) * presence);

                // Disc, flattened against a wall.
                float2 axis = _Squash.xy;
                float along = dot(p, axis);
                float2 q = p + axis * along * _Squash.z * 1.6 - (p - axis * along) * _Squash.z * 0.6;
                float disc = _Sizes.y;
                float d = length(q);

                if (disc < 0.01)
                {
                    return color;
                }

                float pulse = 0.5 - 0.5 * cos(_Phases.y * TWO_PI);
                pulse = max(pulse, _State.y * (0.5 + 0.5 * pulse));
                float glow = exp(-max(d - disc, 0) * lerp(5, 2.2, _State.x)) * _State.x * 0.55;
                color = Over(color, _Glow.rgb, glow * step(disc, d));

                float unit = d / disc * 1.2;
                float unitPixel = pixel / disc * 1.2;
                float inside = saturate((1.2 - unit) / unitPixel + 0.5);
                half3 rim = lerp(_RimDark.rgb, _RimRed.rgb, pulse);

                // Spiral: angle runs ahead towards the centre, dark gaps widen until they meet in the core.
                float angle = atan2(q.y, q.x) / TWO_PI;
                float turn = angle + 0.30 * pow(saturate(1 - unit), 1.4) + _Phases.x;
                float blade = abs(frac(turn * BLADES) - 0.5) * 2;
                float gap = lerp(0.24, 1.05, pow(saturate(1.08 - unit), 1.7));
                float bladePixel = unitPixel * BLADES / max(unit * PI, 0.05);
                float light = saturate((blade - gap) / bladePixel + 0.5);
                light *= smoothstep(0.24, 0.42, unit);
                half3 spiral = lerp(_Core.rgb, _BladeLight.rgb, light);
                spiral *= lerp(0.82, 1, smoothstep(0.3, 0.95, unit));

                float rimShare = saturate((unit - (1.2 - RIM)) / unitPixel + 0.5);
                color = Over(color, lerp(spiral, rim, rimShare), inside);
                return color;
            }
            ENDHLSL
        }
    }
}
