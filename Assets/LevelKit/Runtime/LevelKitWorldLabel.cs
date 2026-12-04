using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(TextMesh))]
    public sealed class LevelKitWorldLabel : MonoBehaviour
    {
        private static readonly int MainTex = Shader.PropertyToID("_MainTex");
        private TextMesh label;
        private Renderer surface;
        private MaterialPropertyBlock properties;

        private void OnEnable()
        {
            label = GetComponent<TextMesh>();
            surface = GetComponent<Renderer>();
            Font.textureRebuilt += BindAtlas;
            BindAtlas(label.font);
        }

        private void OnDisable() => Font.textureRebuilt -= BindAtlas;

        private void BindAtlas(Font font)
        {
            if (!font || !surface || font != label.font || !font.material.mainTexture) return;
            properties ??= new MaterialPropertyBlock();
            surface.GetPropertyBlock(properties);
            // The built-in font's material is an overlay. Borrow only its dynamic glyph atlas.
            properties.SetTexture(MainTex, font.material.mainTexture);
            surface.SetPropertyBlock(properties);
        }
    }
}
