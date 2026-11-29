using UnityEngine;
using UnityEngine.Rendering;

namespace Kino.Aqua.Universal {

public sealed partial class AquaEffect
{
    struct ShaderBindings
    {
        public int EffectParams1;
        public int EffectParams2;
        public int EdgeColor;
        public int FillColor;
        public int Iteration;
        public int OverlayTexture;
        public int OverlayOpacity;

        public LocalKeyword Multiply;
        public LocalKeyword Overlay;
        public LocalKeyword Screen;

        public ShaderBindings(Shader shader)
        {
            EffectParams1 = Shader.PropertyToID("_EffectParams1");
            EffectParams2 = Shader.PropertyToID("_EffectParams2");
            EdgeColor = Shader.PropertyToID("_EdgeColor");
            FillColor = Shader.PropertyToID("_FillColor");
            Iteration = Shader.PropertyToID("_Iteration");
            OverlayTexture = Shader.PropertyToID("_OverlayTexture");
            OverlayOpacity = Shader.PropertyToID("_OverlayOpacity");

            Multiply = new LocalKeyword(shader, "_OVERLAY_MULTIPLY");
            Overlay = new LocalKeyword(shader, "_OVERLAY_OVERLAY");
            Screen = new LocalKeyword(shader, "_OVERLAY_SCREEN");
        }
    }
}

} // namespace Kino.Aqua.Universal
