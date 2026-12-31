#ifndef RADIAL_LIGHT_INCLUDED
#define RADIAL_LIGHT_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

// Colours of the current level, set by SkyView. Alpha is 0 until then, so previews in the Editor are not black.
half4 _RadialAir;
half4 _RadialMatter;

// One light for the whole world: upper sides are clean, fronts almost, lower and far sides take the colour of the air.
// The whole obstacle and its fragments go through the same function, so the switch between them is invisible.
half3 RadialLight(half3 color, float3 normal)
{
    half3 air = lerp(half3(0.4, 0.55, 0.57), _RadialAir.rgb, _RadialAir.a);
    half lit = saturate(dot(normalize(normal), _MainLightPosition.xyz) * 0.9 + 0.33);
    return color * lerp(air, 1, lit);
}

// White obstacles take a little of the palette.
half3 RadialTint(half3 color)
{
    return color * lerp(1, _RadialMatter.rgb, _RadialMatter.a);
}

#endif
