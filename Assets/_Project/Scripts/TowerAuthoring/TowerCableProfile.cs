using UnityEngine;

namespace ActionAdventure.TowerAuthoring
{
    /// <summary>Which authored curve family a cable run belongs to. Each family is a distinct silhouette, not a tint.</summary>
    public enum TowerCableFamily
    {
        AsymmetricSpan = 0,
        TrayBend = 1,
        ReturnLoop = 2
    }

    /// <summary>
    /// One cable silhouette. The profile owns shape numbers only; the run owns its endpoints.
    /// A shared profile is what keeps a kit consistent while individual runs vary by seed.
    /// </summary>
    [CreateAssetMenu(menuName = "Action Adventure/Tower/Cable Profile", fileName = "CableProfile")]
    public sealed class TowerCableProfile : ScriptableObject
    {
        [Tooltip("Stable catalog ID. Runs reference this, never a file path.")]
        public string profileId = "asymmetric-span";

        public TowerCableFamily family = TowerCableFamily.AsymmetricSpan;

        [Tooltip("Tube radius in metres. Sits inside the accepted study's density budget.")]
        [Min(0.005f)] public float radius = 0.022f;

        [Tooltip("Mid-span sag in metres. 0 gives a straight run.")]
        [Min(0f)] public float sag = 0.55f;

        [Tooltip("Curve samples per run. Higher is smoother and costs more vertices.")]
        [Range(6, 64)] public int samples = 22;

        [Tooltip("How far the cable drops off its anchor before the free span begins, in metres.")]
        [Min(0f)] public float mountDropM = 0.16f;

        [Tooltip("Seeded sideways wobble, in metres. 0 gives a planar run.")]
        [Min(0f)] public float lateralJitterM = 0.07f;

        [Tooltip("Longest span this profile may bridge, in metres.")]
        [Min(0.5f)] public float maxSpanM = 14f;

        [Tooltip("Visible cable length allowed per corridor metre when runs are proposed. Density is capped here, not by adding more runs.")]
        [Min(0.1f)] public float budgetPerMetre = 1.1f;
    }
}
