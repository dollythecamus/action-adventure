using UnityEngine;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// Every tunable number of the radial five-leg pursuer, in one asset (DESIGN §14: data over hardcode, one
    /// design surface). The body, the brain and the attack strategy read this and own no numbers of their own.
    ///
    /// Her tuning surface, 2026-11-18: change a value here, re-enter play mode, and the gait, the stance, the
    /// rear-up, the strike and the flee all follow. The asset lives at
    /// <c>Assets/_Project/Data/PursuerProfile.asset</c> and is wired into the arena by the arena builder.
    /// </summary>
    [CreateAssetMenu(menuName = "Action Adventure/Pursuer Profile", fileName = "PursuerProfile")]
    public sealed class PursuerProfile : ScriptableObject
    {
        [Header("Rig")]
        [Tooltip("Five legs, radially placed. Changing this at runtime is not supported.")]
        public int legCount = 5;
        public float hipRadius = 0.26f;
        public float thighLength = 0.80f;
        public float shinLength = 0.74f;
        public float clawLength = 0.18f;
        public float legThickness = 0.075f;
        public float coreSize = 0.34f;

        [Header("Stance")]
        [Tooltip("Core-centre height above the surface with all five feet level. Shell top sits coreSize/2 higher.")]
        public float standHeight = 0.80f;

        [Tooltip("Core-centre height when fully reared to strike — what the legs push the core up to.")]
        public float rearHeight = 1.60f;

        [Tooltip("Radius of the five feet around the body while standing.")]
        public float footCircleRadius = 0.72f;

        [Tooltip("Radius the feet pull in to while rearing.")]
        public float rearFootCircleRadius = 0.50f;

        [Tooltip("How fast the rear-up rises and drops, in raise-units per second.")]
        public float raiseRate = 2.4f;

        [Tooltip("Smoothing on the core height follow. Higher = snappier.")]
        public float stanceSmoothing = 9f;

        [Tooltip("A planted foot whose rest position drifts further than this steps to a new spot.")]
        public float stepStride = 0.42f;

        [Tooltip("Time a foot spends in the air per step.")]
        public float stepDuration = 0.18f;

        [Tooltip("How high a stepping foot lifts off the surface.")]
        public float stepLift = 0.11f;

        [Tooltip("Pause before the same leg may step again.")]
        public float stepCooldown = 0.04f;

        [Header("Movement")]
        public float moveSpeed = 2.2f;

        [Tooltip("How fast the core turns to face its heading, in body rotations per second.")]
        public float turnRate = 7f;

        [Header("Travel between surfaces")]
        [Tooltip("Seconds a floor → wall → ceiling travel takes.")]
        public float travelDuration = 1.1f;

        [Tooltip("How far the core arcs off the surface it is leaving during a travel.")]
        public float travelArcHeight = 0.4f;

        [Header("Attack")]
        [Tooltip("The dodge window. The fight's dominant number — starts generous on purpose (DESIGN §5.1, D46).")]
        public float windupDuration = 1.0f;
        public float swingDuration = 0.26f;
        public float recoverDuration = 0.55f;
        public float attackCooldown = 0.70f;

        [Tooltip("Horizontal reach of the frozen arc from the core. A wall strike is only legal when it reaches her.")]
        public float reach = 2.2f;

        [Tooltip("Half-angle of the arc, degrees. The aim is frozen at commit, so moving during the wind-up evades it.")]
        public float arcHalfAngle = 55f;

        [Tooltip("How far off the surface plane she can be and still be inside the arc.")]
        public float verticalTolerance = 1.7f;

        public float damage = 18f;

        [Header("Brain")]
        public float sightRange = 14f;
        public float loseSightSeconds = 3f;

        [Tooltip("Distance at which it commits to a strike.")]
        public float attackEnterDistance = 2.6f;

        [Tooltip("Distance at which a fight it cannot finish is dropped back to a chase.")]
        public float attackExitDistance = 3.6f;

        [Tooltip("Below this fraction of health it leaves the floor.")]
        public float fleeHealthFraction = 0.4f;

        [Tooltip("Player distance that counts as disengaged.")]
        public float disengageDistance = 8f;

        [Tooltip("Seconds she has to stay outside the exchange before the flee ends and the body comes back down.")]
        public float fleeHoldSeconds = 6f;

        [Header("Health")]
        public float maxHealth = 90f;
        public float staggerSeconds = 0.28f;

        [Header("Telegraph")]
        public Color idleGlow = new Color(0.25f, 0.85f, 1f);
        public Color alertGlow = new Color(1f, 0.72f, 0.2f);
        public Color commitGlow = new Color(1f, 0.28f, 0.2f);
        public float idleLightIntensity = 1.1f;
        public float alertLightIntensity = 2.1f;
        public float commitLightIntensity = 3.4f;

        [Header("Debug")]
        [Tooltip("Logs stance, travel, damage and strike events to the console.")]
        public bool logEvents = true;

        /// <summary>Total reach of one leg from hip to claw tip.</summary>
        public float Reach { get { return thighLength + shinLength + clawLength; } }

        /// <summary>The profile used when a body has none wired — the arena builder always wires the asset.</summary>
        public static PursuerProfile CreateDefault()
        {
            PursuerProfile profile = CreateInstance<PursuerProfile>();
            profile.name = "PursuerProfile (runtime default)";
            return profile;
        }
    }
}
