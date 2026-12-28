// Fragments drawn with instancing. Meshes are flat (z = 0), so the third column of the instance matrix never touches
// positions; it carries per-instance data instead: x = darkness, y = alpha, z = brightness.
Shader "Radial/Fragment"
{
    Properties
    {
        _BaseColor ("Matter", Color) = (1, 1, 1, 1)
        _DarkColor ("Swallowed", Color) = (0.008, 0.102, 0.118, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+21" "RenderType" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling nolightprobe nolightmap

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _DarkColor;
            CBUFFER_END

            struct Attributes
            {
                float3 position : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float4x4 model = GetObjectToWorldMatrix();
                float2 world = mul(model, float4(input.position.xy, 0, 1)).xy;
                half3 data = half3(model._m02, model._m12, model._m22);

                Varyings output;
                output.position = TransformWorldToHClip(float3(world, 0));
                output.color.rgb = lerp(_BaseColor.rgb * data.z, _DarkColor.rgb, data.x);
                output.color.a = data.y;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return input.color;
            }
            ENDHLSL
        }
    }
}
