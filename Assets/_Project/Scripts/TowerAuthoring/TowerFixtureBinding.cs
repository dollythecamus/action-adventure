using UnityEngine;

namespace ActionAdventure.TowerAuthoring
{
    public enum TowerFixtureCategory
    {
        WallBaseStrip = 0,
        Streak = 1,
        WorkLamp = 2,
        EmissiveLens = 3,
        ServiceIndicator = 4
    }

    /// <summary>
    /// Binds one environmental light or emissive material slot to the tower alert profile.
    /// Every Light and every emissive renderer in a generated section must be reachable through one
    /// of these, or the build is refused: the building is the alert display, so an unbound fixture is
    /// a light that would stay calm while the tower is in pursuit.
    /// </summary>
    public sealed class TowerFixtureBinding : MonoBehaviour
    {
        [Tooltip("Set by the section builder from the owning module and this object's name.")]
        public string fixtureId;

        public TowerFixtureCategory category = TowerFixtureCategory.WallBaseStrip;

        [Tooltip("Index inside the category, used for alternating blink phase. -1 means no phase offset.")]
        public int streakIndex = -1;

        public Light[] lights = new Light[0];

        public Renderer[] renderers = new Renderer[0];

        [Tooltip("One material slot per renderer entry; -1 skips that renderer's emission.")]
        public int[] emissionSlots = new int[0];

        [Tooltip("Multiplier applied to this fixture's calm and alert intensities, for local variation.")]
        public float calmScale = 1f, alertScale = 1f;

        public bool HasLight
        {
            get
            {
                if (lights == null) return false;
                for (int i = 0; i < lights.Length; i++) if (lights[i] != null) return true;
                return false;
            }
        }
    }
}
