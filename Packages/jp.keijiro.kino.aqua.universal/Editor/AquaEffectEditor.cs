using UnityEngine;
using UnityEditor;

namespace Kino.Aqua.Universal.Editor {

[CanEditMultipleObjects]
[CustomEditor(typeof(AquaEffect))]
sealed class AquaEffectEditor : UnityEditor.Editor
{
    // Private members

    #pragma warning disable CS0649

    AutoProperty Opacity;
    AutoProperty EdgeColor;
    AutoProperty EdgeContrast;
    AutoProperty FillColor;
    AutoProperty BlurWidth;
    AutoProperty BlurFrequency;
    AutoProperty HueShift;
    AutoProperty Interval;
    AutoProperty Iteration;
    AutoProperty OverlayMode;
    AutoProperty OverlayTexture;
    AutoProperty OverlayOpacity;

    #pragma warning restore CS0649

    Label LabelTexture = "Texture";
    Label LabelOpacity = "Opacity";

    // Editor implementation

    void OnEnable() => AutoProperty.Scan(this);

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(Opacity);
        EditorGUILayout.Space();

        EditorGUILayout.PropertyField(EdgeColor);
        EditorGUILayout.PropertyField(EdgeContrast);
        EditorGUILayout.Space();

        EditorGUILayout.PropertyField(FillColor);
        EditorGUILayout.PropertyField(BlurWidth);
        EditorGUILayout.PropertyField(BlurFrequency);
        EditorGUILayout.PropertyField(HueShift);
        EditorGUILayout.Space();

        EditorGUILayout.PropertyField(Interval);
        EditorGUILayout.PropertyField(Iteration);
        EditorGUILayout.Space();

        EditorGUILayout.PropertyField(OverlayMode);
        if (OverlayMode.Target.hasMultipleDifferentValues ||
            OverlayMode.Target.enumValueIndex != 0)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(OverlayTexture, LabelTexture);
            EditorGUILayout.PropertyField(OverlayOpacity, LabelOpacity);
            EditorGUI.indentLevel--;
        }

        serializedObject.ApplyModifiedProperties();
    }
}

} // namespace Kino.Aqua.Universal.Editor
