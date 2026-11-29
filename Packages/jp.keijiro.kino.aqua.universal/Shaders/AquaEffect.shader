Shader "Hidden/Kino/Aqua"
{
    Properties
    {
        _NoiseTexture("", 2D) = "gray" {}
        _OverlayTexture("", 2D) = "white" {}
    }

HLSLINCLUDE

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
#include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

TEXTURE2D(_NoiseTexture);
SAMPLER(sampler_NoiseTexture);

TEXTURE2D(_OverlayTexture);
SAMPLER(sampler_OverlayTexture);

float4 _EffectParams1; // opacity, interval, blur width, blur frequency
float2 _EffectParams2; // edge contrast, hue shift
float4 _EdgeColor;
float4 _FillColor;
uint _Iteration;
float _OverlayOpacity;

#include "Packages/jp.keijiro.kino.aqua.universal/Shaders/AquaFilter.hlsl"

float4 Frag(Varyings input) : SV_Target
{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

    float2 uv = input.texcoord;
    float4 source = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

    AquaFilter aqua;

    aqua.edgeColor = _EdgeColor;
    aqua.fillColor = _FillColor;

    aqua.aspectRatio = _BlitTexture_TexelSize.z * _BlitTexture_TexelSize.y;
    aqua.aspectRatioRcp = 1 / aqua.aspectRatio;

    aqua.iteration = _Iteration;
    aqua.iterationRcp = 1.0 / _Iteration;

    aqua.interval      = _EffectParams1.y;
    aqua.blurWidth     = _EffectParams1.z;
    aqua.blurFrequency = _EffectParams1.w;
    aqua.edgeContrast  = _EffectParams2.x;
    aqua.hueShift      = _EffectParams2.y;

    // Main effect
    float3 c = aqua.ProcessAt(uv);

    // Overlay blending in sRGB
    float3 overlay = SAMPLE_TEXTURE2D(_OverlayTexture, sampler_OverlayTexture, uv).rgb;
    c = LinearToSRGB(c);
#ifndef UNITY_COLORSPACE_GAMMA
    overlay = LinearToSRGB(overlay);
#endif
    c = AquaOverlay(c, overlay, _OverlayOpacity);
#ifndef UNITY_COLORSPACE_GAMMA
    c = SRGBToLinear(c);
#endif

    return float4(lerp(source.rgb, c, _EffectParams1.x), source.a);
}

ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "AquaEffect"
            ZTest Always ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ _OVERLAY_MULTIPLY _OVERLAY_OVERLAY _OVERLAY_SCREEN
            ENDHLSL
        }
    }
}
