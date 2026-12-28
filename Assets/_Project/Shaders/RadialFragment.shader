// Full cells drawn with instancing: one cube for all of them. Also ghosts, with blending turned on in the material.
Shader "Radial/Fragment"
{
    Properties
    {
        _BaseColor ("Matter", Color) = (1, 1, 1, 1)
        _DarkColor ("Swallowed", Color) = (0.008, 0.102, 0.118, 1)
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Source blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Destination blend", Float) = 0
        [ToggleUI] _ZWrite ("Write depth", Float) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "RenderType" = "Opaque" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma instancing_options nolightprobe nolightmap

            #include "RadialLight.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _DarkColor;
                float _SrcBlend;
                float _DstBlend;
                float _ZWrite;
            CBUFFER_END

            // Darkness, alpha, brightness, looseness.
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
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float4x4 model = GetObjectToWorldMatrix();
                half4 shade = UNITY_ACCESS_INSTANCED_PROP(PerFragment, _Shade);

                Varyings output;
                output.position = TransformWorldToHClip(mul(model, float4(input.position, 1)).xyz);
                output.normal = mul((float3x3)model, input.normal);
                output.uvLoose = float3(input.uv, shade.w * (1 - shade.x));
                output.color.rgb = lerp(_BaseColor.rgb * shade.z, _DarkColor.rgb, shade.x);
                output.color.a = shade.y;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 color = RadialLight(input.color.rgb, input.normal);

                // Torn cubes get a soft edge, otherwise a white heap melts into one spot.
                float2 toEdge = 0.5 - abs(input.uvLoose.xy - 0.5);
                half edge = smoothstep(0.12, 0.02, min(toEdge.x, toEdge.y));
                color *= 1 - edge * input.uvLoose.z * 0.16;
                return half4(color, input.color.a);
            }
            ENDHLSL
        }
    }
}
