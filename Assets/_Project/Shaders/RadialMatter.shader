// Solid vertex-coloured matter: whole obstacles, edge fragments, dark walls, the balloon, flying splinters.
// Materials of things that should not drop a shadow turn the shadow pass off.
Shader "Radial/Matter"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _Contrast ("Light and shade", Range(0, 1)) = 1
        [ToggleUI] _Tinted ("Takes the tint of the level", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "RenderType" = "Opaque" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "RadialLight.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Contrast;
                half _Tinted;
            CBUFFER_END

            struct Attributes
            {
                float3 position : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 normal : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = TransformObjectToHClip(input.position);
                output.normal = TransformObjectToWorldNormal(input.normal);
                output.color = input.color * _BaseColor;
                output.color.rgb = lerp(output.color.rgb, RadialTint(output.color.rgb), _Tinted);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return half4(lerp(input.color.rgb, RadialLight(input.color.rgb, input.normal), _Contrast), 1);
            }
            ENDHLSL
        }

        Pass
        {
            // The pipeline draws this tag together with the lit pass, no renderer feature is needed.
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend DstColor Zero
            ZWrite Off
            Stencil
            {
                Ref 1
                Comp NotEqual
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "RadialShadow.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Contrast;
                half _Tinted;
            CBUFFER_END

            float4 Vert(float3 position : POSITION) : SV_POSITION
            {
                return RadialShadowPosition(TransformObjectToWorld(position));
            }

            half4 Frag() : SV_Target
            {
                return RadialShadowColor();
            }
            ENDHLSL
        }
    }
}
