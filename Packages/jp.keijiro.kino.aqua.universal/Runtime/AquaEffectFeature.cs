using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Kino.Aqua.Universal {

sealed class AquaEffectPass : ScriptableRenderPass
{
    // Shader pass indices

    const int PrepassIndex = 0;
    const int CompositeIndex = 1;

    static readonly Vector4 ScaleBias = new Vector4(1, 1, 0, 0);

    // Field texture property IDs

    static readonly int EdgeFieldID = Shader.PropertyToID("_EdgeField");
    static readonly int FillFieldID = Shader.PropertyToID("_FillField");
    static readonly int ColorFieldID = Shader.PropertyToID("_ColorField");

    // Render pass data

    sealed class PassData
    {
        public Material Material;
        public TextureHandle Source;
        public TextureHandle EdgeField;
        public TextureHandle FillField;
        public TextureHandle ColorField;
    }

    // Field texture formats
    //
    // The main pass is bound by the bandwidth of the field textures, so
    // they use the most compact formats that keep the result intact.

    const GraphicsFormat EdgeFormat = GraphicsFormat.A2B10G10R10_UNormPack32;
    const GraphicsFormat FillFormat = GraphicsFormat.R16G16_SFloat;

    static GraphicsFormat ColorFormat
      => SystemInfo.IsFormatSupported(GraphicsFormat.B10G11R11_UFloatPack32,
                                      GraphicsFormatUsage.Render)
           ? GraphicsFormat.B10G11R11_UFloatPack32
           : GraphicsFormat.R16G16B16A16_SFloat;

    // Field texture allocation

    static TextureHandle CreateField
      (RenderGraph graph, TextureDesc desc, string name, GraphicsFormat format)
    {
        desc.name = name;
        desc.format = format;
        desc.msaaSamples = MSAASamples.None;
        desc.bindTextureMS = false;
        desc.filterMode = FilterMode.Bilinear;
        desc.wrapMode = TextureWrapMode.Clamp;
        return graph.CreateTexture(desc);
    }

    public override void RecordRenderGraph(RenderGraph graph,
                                           ContextContainer context)
    {
        // AquaEffect component reference
        var camera = context.Get<UniversalCameraData>().camera;
        var fx = camera.GetComponent<AquaEffect>();
        if (fx == null || !fx.enabled) return;

        // Not supported: Back buffer source
        var resource = context.Get<UniversalResourceData>();
        if (resource.isActiveTargetBackBuffer) return;

        var material = fx.Material;
        var source = resource.activeColorTexture;
        var desc = graph.GetTextureDesc(source);
        desc.clearBuffer = false;
        desc.depthBufferBits = 0;

        // Field texture allocation
        var edgeField = CreateField(graph, desc, "AquaEdge", EdgeFormat);
        var fillField = CreateField(graph, desc, "AquaFill", FillFormat);
        var colorField = CreateField(graph, desc, "AquaColor", ColorFormat);

        // Prepass: Field generation
        using (var builder = graph.AddRasterRenderPass<PassData>
                 ("AquaEffect Prepass", out var data))
        {
            data.Material = material;
            data.Source = source;
            builder.UseTexture(source);
            builder.SetRenderAttachment(edgeField, 0);
            builder.SetRenderAttachment(fillField, 1);
            builder.SetRenderAttachment(colorField, 2);
            builder.SetRenderFunc(static (PassData data, RasterGraphContext ctx)
              => Blitter.BlitTexture(ctx.cmd, (RTHandle)data.Source, ScaleBias,
                                     data.Material, PrepassIndex));
        }

        // Destination texture allocation
        desc.name = "AquaEffect";
        var dest = graph.CreateTexture(desc);

        // Main pass: Gradient tracing and compositing
        using (var builder = graph.AddRasterRenderPass<PassData>
                 ("AquaEffect", out var data))
        {
            data.Material = material;
            data.Source = source;
            data.EdgeField = edgeField;
            data.FillField = fillField;
            data.ColorField = colorField;
            builder.UseTexture(source);
            builder.UseTexture(edgeField);
            builder.UseTexture(fillField);
            builder.UseTexture(colorField);
            builder.SetRenderAttachment(dest, 0);
            builder.SetRenderFunc(static (PassData data, RasterGraphContext ctx) =>
            {
                data.Material.SetTexture(EdgeFieldID, data.EdgeField);
                data.Material.SetTexture(FillFieldID, data.FillField);
                data.Material.SetTexture(ColorFieldID, data.ColorField);
                Blitter.BlitTexture(ctx.cmd, (RTHandle)data.Source, ScaleBias,
                                    data.Material, CompositeIndex);
            });
        }

        // Destination texture as the camera texture
        resource.cameraColor = dest;
    }
}

public sealed class AquaEffectFeature : ScriptableRendererFeature
{
    [SerializeField]
    RenderPassEvent _passEvent = RenderPassEvent.BeforeRenderingPostProcessing;

    AquaEffectPass _pass;

    public override void Create()
      => _pass = new AquaEffectPass { renderPassEvent = _passEvent,
                                      requiresIntermediateTexture = true };

    public override void AddRenderPasses(ScriptableRenderer renderer,
                                         ref RenderingData data)
      => renderer.EnqueuePass(_pass);
}

} // namespace Kino.Aqua.Universal
