#ifndef RADIAL_LIGHT_INCLUDED
#define RADIAL_LIGHT_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

// One light for the whole world: upper sides are clean, fronts almost, lower and far sides take the colour of the air.
// The whole obstacle and its fragments go through the same function, so the switch between them is invisible.
half3 RadialLight(half3 color, float3 normal)
{
    const half3 air = half3(0.4, 0.55, 0.57);
    half lit = saturate(dot(normalize(normal), _MainLightPosition.xyz) * 0.9 + 0.33);
    return color * lerp(air, 1, lit);
}

#endif
