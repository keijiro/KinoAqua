using UnityEngine;
using UnityEngine.Rendering;

namespace Kino.Aqua.Universal {

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public sealed partial class AquaEffect : MonoBehaviour
{
    // MonoBehaviour implementation

    void OnDestroy() => CoreUtils.Destroy(_material);

    void OnDisable() => OnDestroy();

    void Update() {} // Just for providing the component enable switch.

    // Private members

    ShaderBindings _bindings;
    Material _material;

    // Material update

    public Material UpdateMaterial()
    {
        if (_material == null)
        {
            var shader = GetShader();
            _bindings = new ShaderBindings(shader);
            _material = CoreUtils.CreateEngineMaterial(shader);
        }

        var bfreq = Mathf.Exp((BlurFrequency - 0.5f) * 6);

        _material.SetVector(_bindings.EffectParams1,
          new Vector4(Opacity, Interval, BlurWidth, bfreq));
        _material.SetVector(_bindings.EffectParams2,
          new Vector2(EdgeContrast, HueShift));

        _material.SetColor(_bindings.EdgeColor, EdgeColor);
        _material.SetColor(_bindings.FillColor, FillColor);
        _material.SetInteger(_bindings.Iteration, Iteration);

        _material.SetKeyword(_bindings.Multiply, OverlayMode == OverlayMode.Multiply);
        _material.SetKeyword(_bindings.Overlay, OverlayMode == OverlayMode.Overlay);
        _material.SetKeyword(_bindings.Screen, OverlayMode == OverlayMode.Screen);

        var overlay = OverlayMode != OverlayMode.Off && OverlayTexture != null;
        _material.SetTexture(_bindings.OverlayTexture,
                             overlay ? OverlayTexture : Texture2D.whiteTexture);
        _material.SetFloat(_bindings.OverlayOpacity, overlay ? OverlayOpacity : 0);

        return _material;
    }
}

} // namespace Kino.Aqua.Universal
