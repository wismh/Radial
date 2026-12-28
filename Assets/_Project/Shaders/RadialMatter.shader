// Solid vertex-coloured matter: whole obstacles, edge fragments, dark walls, the balloon, flying splinters.
Shader "Radial/Matter"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _Contrast ("Light and shade", Range(0, 1)) = 1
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
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return half4(lerp(input.color.rgb, RadialLight(input.color.rgb, input.normal), _Contrast), 1);
            }
            ENDHLSL
        }
    }
}
