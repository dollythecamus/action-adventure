using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [DisallowMultipleComponent]
    public sealed class LevelKitStatusIndicator : MonoBehaviour
    {
        [SerializeField] private TextMesh label;
        [SerializeField] private Renderer lens;
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private MaterialPropertyBlock properties;

        internal static readonly Color Ready = new Color32(115, 224, 204, 255);
        internal static readonly Color Warning = new Color32(255, 172, 69, 255);
        internal static readonly Color Alert = new Color32(255, 72, 49, 255);
        internal static readonly Color Off = new Color32(144, 157, 163, 255);

        internal void Show(string message, Color color, float lensStrength = 1f)
        {
            if (label && (label.text != message || label.color != color))
            {
                label.text = message;
                label.color = color;
            }
            if (!lens) return;
            properties ??= new MaterialPropertyBlock();
            lens.GetPropertyBlock(properties);
            Color emission = color * lensStrength;
            if (properties.GetColor(EmissionColor) != emission)
            {
                properties.SetColor(EmissionColor, emission);
                lens.SetPropertyBlock(properties);
            }
        }
    }
}
