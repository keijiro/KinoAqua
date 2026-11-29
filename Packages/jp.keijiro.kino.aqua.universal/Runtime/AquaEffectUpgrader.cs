using UnityEngine;

namespace Kino.Aqua.Universal {

public sealed partial class AquaEffect
{
    Shader GetShader()
    {
#if UNITY_EDITOR
        if (Shader == null)
        {
            UnityEditor.Undo.RecordObject(this, "Upgrade Aqua Effect Shader");
            Shader = Shader.Find("Hidden/Kino/Aqua");
            Debug.Log("[KinoAqua] Upgraded shader reference.", this);
        }
#endif
        return Shader;
    }
}

} // namespace Kino.Aqua.Universal
