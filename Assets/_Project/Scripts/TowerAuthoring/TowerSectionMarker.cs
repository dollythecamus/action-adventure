using UnityEngine;

namespace ActionAdventure.TowerAuthoring
{
    public enum TowerSectionMarkerKind
    {
        PlayerSpawn = 0,
        PursuerSpawn = 1,
        Console = 2,
        Landmark = 3,
        ProofCamera = 4,
        Gate = 5
    }

    /// <summary>
    /// A named gameplay hook authored by a section recipe and rebuilt with it. It records intent
    /// (where the player enters, where the pursuer waits, where the console is, what landmark is
    /// visible) without inventing the encounter or the critical path.
    /// </summary>
    public sealed class TowerSectionMarker : MonoBehaviour
    {
        public string markerId;
        public TowerSectionMarkerKind kind;
        [Tooltip("Free-text note from the recipe; agents and Chloe both read it.")]
        public string note;
    }
}
