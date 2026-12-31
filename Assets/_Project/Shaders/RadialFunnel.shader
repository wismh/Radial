// Body of the hole: a rim with a spiral that runs down the funnel. Drawn before the dark walls and the matter, so both
// cover it. It clears the depth under itself, so fragments that sink into it are not cut by the funnel. The model has
// radius 1.2; the innermost rings come first in the mesh.
Shader "Radial/Funnel"
{
    Properties
    {
        _Shape ("Scale, spin, pulse, intake", Vector) = (1, 0, 0, 0)
        _Lean ("Lean: xy", Vector) = (0, 0, 0, 0)
        _RimDark ("Rim calm", Color) = (0.024, 0, 0, 1)
        _RimRed ("Rim pulse", Color) = (0.733, 0.188, 0.188, 1)
        _BladeLight ("Blade", Color) = (0.871, 0.875, 0.886, 1)
        _Core ("Core", Color) = (0.008, 0.102, 0.118, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Background+210" "RenderType" = "Opaque" }
        ZWrite On
        ZTest Always
        Stencil
        {
            // Shadows of the matter do not fall into the hole.
            Ref 1
            Pass Replace
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "RadialLight.hlsl"

            #define BLADES 12.0
            #define RIM 1.0

            CBUFFER_START(UnityPerMaterial)
                float4 _Shape;
                float4 _Lean;
                half4 _RimDark;
                half4 _RimRed;
                half4 _BladeLight;
                half4 _Core;
            CBUFFER_END

            struct Attributes
            {
                float3 position : POSITION;
                float3 normal : NORMAL;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 local : TEXCOORD0;
                float3 normal : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float2 p = input.position.xy;
                output.local = p;
                output.normal = input.normal;

                p += _Lean.xy * max(input.position.z, 0);
                output.position = TransformObjectToHClip(float3(p, input.position.z) * _Shape.x);
                output.position.z = UNITY_RAW_FAR_CLIP_VALUE * output.position.w;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float unit = length(input.local);
                float pixel = max(fwidth(unit), 1e-4);

                // Spiral: angle runs ahead towards the centre, dark gaps widen until they meet in the core.
                float angle = atan2(input.local.y, input.local.x) / TWO_PI;
                float turn = angle + 0.30 * pow(saturate(1 - unit), 1.4) + _Shape.y;
                float blade = abs(frac(turn * BLADES) - 0.5) * 2;
                float gap = lerp(0.24, 1.05, pow(saturate(1.08 - unit), 1.7));
                float bladePixel = pixel * BLADES / max(unit * PI, 0.05);
                float light = saturate((blade - gap) / bladePixel + 0.5) * smoothstep(0.24, 0.42, unit);
                half3 spiral = lerp(_Core.rgb, _BladeLight.rgb, light);
                spiral = RadialLight(spiral, input.normal) * lerp(0.55, 1.1, smoothstep(0.3, 1, unit));

                float pulse = 0.5 - 0.5 * cos(_Shape.z * TWO_PI);
                half3 rim = lerp(_RimDark.rgb, _RimRed.rgb, pulse);
                float3 toEye = float3(0, 0.5, -0.87);
                float gloss = pow(saturate(dot(normalize(input.normal), normalize(_MainLightPosition.xyz + toEye))), 24);
                rim = RadialLight(rim, input.normal) + gloss * 0.35;

                float rimShare = saturate((unit - RIM) / pixel + 0.5);
                return half4(lerp(spiral, rim, rimShare), 1);
            }
            ENDHLSL
        }
    }
}
