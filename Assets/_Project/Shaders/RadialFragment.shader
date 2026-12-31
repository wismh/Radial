// Full cells drawn with instancing: one cube for all of them.
Shader "Radial/Fragment"
{
    Properties
    {
        _BaseColor ("Matter", Color) = (1, 1, 1, 1)
        _DarkColor ("Swallowed", Color) = (0.008, 0.102, 0.118, 1)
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
            #pragma multi_compile_instancing
            #pragma instancing_options nolightprobe nolightmap

            #include "RadialLight.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _DarkColor;
            CBUFFER_END

            // Darkness, brightness, looseness.
            UNITY_INSTANCING_BUFFER_START(PerFragment)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Shade)
            UNITY_INSTANCING_BUFFER_END(PerFragment)

            struct Attributes
            {
                float3 position : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 normal : TEXCOORD0;
                float3 uvLoose : TEXCOORD1;
                half3 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float4x4 model = GetObjectToWorldMatrix();
                half4 shade = UNITY_ACCESS_INSTANCED_PROP(PerFragment, _Shade);

                Varyings output;
                output.position = TransformWorldToHClip(mul(model, float4(input.position, 1)).xyz);
                output.normal = mul((float3x3)model, input.normal);
                output.uvLoose = float3(input.uv, shade.z * (1 - shade.x));
                output.color = lerp(RadialTint(_BaseColor.rgb) * shade.y, _DarkColor.rgb, shade.x);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 color = RadialLight(input.color, input.normal);

                // Torn cubes get a soft edge, otherwise a white heap melts into one spot.
                float2 toEdge = 0.5 - abs(input.uvLoose.xy - 0.5);
                half edge = smoothstep(0.12, 0.02, min(toEdge.x, toEdge.y));
                color *= 1 - edge * input.uvLoose.z * 0.16;
                return half4(color, 1);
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
            #pragma multi_compile_instancing
            #pragma instancing_options nolightprobe nolightmap

            #include "RadialShadow.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _DarkColor;
            CBUFFER_END

            struct Attributes
            {
                float3 position : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 Vert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                return RadialShadowPosition(mul(GetObjectToWorldMatrix(), float4(input.position, 1)).xyz);
            }

            half4 Frag() : SV_Target
            {
                return RadialShadowColor();
            }
            ENDHLSL
        }
    }
}
