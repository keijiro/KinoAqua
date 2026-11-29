using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace Kino.Aqua.Universal {

sealed class AquaEffectPass : ScriptableRenderPass
{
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

        // Destination texture allocation
        var source = resource.activeColorTexture;
        var desc = graph.GetTextureDesc(source);
        desc.name = "AquaEffect";
        desc.clearBuffer = false;
        desc.depthBufferBits = 0;
        var dest = graph.CreateTexture(desc);

        // Blit
        var param = new RenderGraphUtils.
          BlitMaterialParameters(source, dest, fx.Material, 0);
        graph.AddBlitPass(param, passName: "AquaEffect");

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
