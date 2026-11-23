using UnityEngine;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    public sealed class TowerSectionStyle : ScriptableObject
    {
        public string styleId;
        public Material body, trim, panel, alternatePanel, metal;
        public float baselineWidth;
    }
}
