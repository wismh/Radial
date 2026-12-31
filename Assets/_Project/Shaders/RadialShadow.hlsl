#ifndef RADIAL_SHADOW_INCLUDED
#define RADIAL_SHADOW_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

// A shadow without shadow maps: the body itself, flattened along the light onto a plane right behind the matter.
// Multiplies the sky, the stencil keeps overlapping shadows from adding up.
#define SHADOW_PLANE 1.05

float4 RadialShadowPosition(float3 world)
{
    float3 way = -_MainLightPosition.xyz;
    world.xy += way.xy / max(way.z, 0.1) * max(SHADOW_PLANE - world.z, 0);
    world.z = max(world.z, SHADOW_PLANE);
    return TransformWorldToHClip(world);
}

half4 RadialShadowColor()
{
    return half4(0.40, 0.42, 0.50, 1);
}

#endif
