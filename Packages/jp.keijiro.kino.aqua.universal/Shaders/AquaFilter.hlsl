#pragma once

// Watercolor filter core
//
// Requires the following resources to be declared before inclusion:
// _BlitTexture (TEXTURE2D_X), sampler_LinearClamp,
// _NoiseTexture (TEXTURE2D), sampler_NoiseTexture,
// _EdgeField, _FillField, _ColorField (TEXTURE2D_X)
//
// The filter runs in two stages. The prepass (GenerateFields) evaluates
// everything that only depends on the sample position -- the gradient fields,
// the edge pattern and the hue-shifted color -- and stores them in the field
// textures. The main pass (ProcessAt) traces the gradient fields by sampling
// those textures, which keeps the per-step cost of the loop low.

struct AquaFilter
{
    // Data members

    float4 edgeColor;
    float4 fillColor;

    float aspectRatio;
    float aspectRatioRcp;

    uint iteration;
    float iterationRcp;

    float interval;
    float blurWidth;
    float blurFrequency;
    float edgeContrast;
    float hueShift;

    // Basic math function

    float2 Rotate90(float2 v)
    {
        return v.yx * float2(-1, 1);
    }

    // Coordinate system conversion

    // UV to vertically normalized screen coordinates
    float2 UV2SC(float2 uv)
    {
        float2 p = uv - 0.5;
        p.x *= aspectRatio;
        return p;
    }

    // Vertically normalized screen coordinates to UV
    float2 SC2UV(float2 p)
    {
        p.x *= aspectRatioRcp;
        return p + 0.5;
    }

    // Texture sampling functions

    float3 SampleColor(float2 p)
    {
        float3 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, SC2UV(p)).rgb;
    #ifdef UNITY_COLORSPACE_GAMMA
        c = SRGBToLinear(c);
    #endif
        return c;
    }

    float SampleLuminance(float2 p)
    {
        return Luminance(SampleColor(p));
    }

    float3 SampleNoise(float2 p)
    {
        return SAMPLE_TEXTURE2D(_NoiseTexture, sampler_NoiseTexture, p).rgb;
    }

    // Gradient functions

    float2 GetLuminanceGradient(float2 p)
    {
        const float2 dx = float2(interval / 200, 0);
        float ldx = SampleLuminance(p + dx.xy) - SampleLuminance(p - dx.xy);
        float ldy = SampleLuminance(p + dx.yx) - SampleLuminance(p - dx.yx);
        return float2(ldx, ldy);
    }

    float2 GetGradientNoise(float2 p, float freq)
    {
        return (SampleNoise(p * 0.4 * freq).gb - 0.5) * 0.05;
    }

    // Edge gradient encoding
    //
    // The edge gradient is stored in a 10-bit UNorm texture. g / (|g| + k)
    // keeps the direction (the only thing the tracer uses) and keeps small
    // vectors linear, so bilinear filtering around zero crossings behaves like
    // filtering the raw gradient.

    float2 EncodeEdgeGradient(float2 g)
    {
        return g / (length(g) + 0.05) * 0.5 + 0.5;
    }

    float2 DecodeEdgeGradient(float2 v)
    {
        return v * 2 - 1;
    }

    // Field texture sampling functions

    // Edge field: Compressed gradient (xy) and edge pattern intensity (z)
    float3 SampleEdgeField(float2 p)
    {
        float3 v = SAMPLE_TEXTURE2D_X(_EdgeField, sampler_LinearClamp, SC2UV(p)).xyz;
        return float3(DecodeEdgeGradient(v.xy), v.z);
    }

    // Fill field: Gradient (xy)
    float2 SampleFillField(float2 p)
    {
        return SAMPLE_TEXTURE2D_X(_FillField, sampler_LinearClamp, SC2UV(p)).xy;
    }

    // Color field: Hue-shifted source color (rgb)
    float3 SampleColorField(float2 p)
    {
        return SAMPLE_TEXTURE2D_X(_ColorField, sampler_LinearClamp, SC2UV(p)).rgb;
    }

    // Field generation function (prepass)

    void GenerateFields(float2 uv,
                        out float3 edge, out float2 fill, out float3 color)
    {
        float2 p = UV2SC(uv);
        float2 grad = GetLuminanceGradient(p);

        float2 grad_e = grad + GetGradientNoise(p, 1);
        float pattern = SampleNoise(p * 0.8).r;
        edge.xy = EncodeEdgeGradient(grad_e);
        edge.z = pattern * saturate(length(grad_e) * 10);

        fill = grad + GetGradientNoise(p, blurFrequency);

        float shift = SampleNoise(p * 0.1).r * 2;
        color = SampleColor(p) * HsvToRgb(float3(shift, hueShift, 1));
    }

    // Edge / fill processing functions

    float ProcessEdge(inout float2 p, float stride)
    {
        float3 field = SampleEdgeField(p);
        p += normalize(Rotate90(field.xy)) * stride;
        return field.z;
    }

    float3 ProcessFill(inout float2 p, float stride)
    {
        p += normalize(SampleFillField(p)) * stride;
        return SampleColorField(p);
    }

    // Main filter function

    float3 ProcessAt(float2 uv)
    {
        // Gradient oriented blur effect

        float2 p = UV2SC(uv);

        float2 p_e_n = p;
        float2 p_e_p = p;
        float2 p_c_n = p;
        float2 p_c_p = p;

        const float Stride = 0.04 * iterationRcp;

        float  acc_e = 0;
        float3 acc_c = 0;
        float  sum_e = 0;
        float  sum_c = 0;

        for (uint i = 0; i < iteration; i++)
        {
            float w_e = 1.5 - i * iterationRcp;
            acc_e += ProcessEdge(p_e_n, -Stride) * w_e;
            acc_e += ProcessEdge(p_e_p, +Stride) * w_e;
            sum_e += w_e * 2;

            float w_c = 0.2 + i * iterationRcp;
            acc_c += ProcessFill(p_c_n, -Stride * blurWidth) * w_c;
            acc_c += ProcessFill(p_c_p, +Stride * blurWidth) * w_c * 0.3;
            sum_c += w_c * 1.3;
        }

        // Normalization and contrast

        acc_e /= sum_e;
        acc_c /= sum_c;

        acc_e = saturate((acc_e - 0.5) * edgeContrast + 0.5);

        // Color blending

        float3 rgb_e = lerp(1, edgeColor.rgb, edgeColor.a * acc_e);
        float3 rgb_f = lerp(1, acc_c, fillColor.a) * fillColor.rgb;

        return rgb_e * rgb_f;
    }
};

// Overlay blending (in sRGB)
float3 AquaOverlay(float3 c1, float3 c2, float alpha)
{
    float3 c;
#if defined(_OVERLAY_MULTIPLY)
    c = c1 * c2;
#elif defined(_OVERLAY_OVERLAY)
    float3 a = c1 * c2 * 2;
    float3 b = 1 - (1 - c1) * (1 - c2) * 2;
    c = lerp(a, b, c1 > 0.5);
#elif defined(_OVERLAY_SCREEN)
    c = 1 - (1 - c1) * (1 - c2);
#else
    c = c1;
#endif
    return lerp(c1, c, alpha);
}
