using UnityEngine;
using UnityEngine.Serialization;

namespace Kino.Aqua.Universal {

public sealed partial class AquaEffect
{
    // Public properties

    [field:SerializeField, Range(0, 1), FormerlySerializedAs("_opacity")]
    public float Opacity { get; set; } = 1;

    [field:SerializeField, FormerlySerializedAs("_edgeColor")]
    public Color EdgeColor { get; set; } = Color.black;

    [field:SerializeField, Range(0.01f, 4), FormerlySerializedAs("_edgeContrast")]
    public float EdgeContrast { get; set; } = 1.2f;

    [field:SerializeField, FormerlySerializedAs("_fillColor")]
    public Color FillColor { get; set; } = Color.white;

    [field:SerializeField, Range(0, 2), FormerlySerializedAs("_blurWidth")]
    public float BlurWidth { get; set; } = 1;

    [field:SerializeField, Range(0, 1), FormerlySerializedAs("_blurFrequency")]
    public float BlurFrequency { get; set; } = 0.5f;

    [field:SerializeField, Range(0, 0.3f), FormerlySerializedAs("_hueShift")]
    public float HueShift { get; set; } = 0.1f;

    [field:SerializeField, Range(0.1f, 5), FormerlySerializedAs("_interval")]
    public float Interval { get; set; } = 1;

    [field:SerializeField, Range(4, 32), FormerlySerializedAs("_iteration")]
    public int Iteration { get; set; } = 20;

    [field:SerializeField, FormerlySerializedAs("_overlayMode")]
    public OverlayMode OverlayMode { get; set; } = OverlayMode.Off;

    [field:SerializeField, FormerlySerializedAs("_overlayTexture")]
    public Texture2D OverlayTexture { get; set; }

    [field:SerializeField, Range(0, 1), FormerlySerializedAs("_overlayOpacity")]
    public float OverlayOpacity { get; set; }

    [field:SerializeField, HideInInspector]
    public Shader Shader { get; set; }

    public Material Material => UpdateMaterial();
}

} // namespace Kino.Aqua.Universal
