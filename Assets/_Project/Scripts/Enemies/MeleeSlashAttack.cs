using ActionAdventure.Player;
using UnityEngine;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// The pursuer's attack strategy: one claw, one arc, one window (DESIGN §5.1, D46). The numbers live here; the
    /// body animates the limb and the brain decides when to commit.
    ///
    /// The arc does not track her. The aim is captured when the wind-up starts, so moving during the wind-up is the
    /// dodge — and a swing that lands on nothing is still spent, because a limb that snapped back instantly would
    /// tell her nothing about whether she escaped.
    /// </summary>
    public sealed class MeleeSlashAttack : MonoBehaviour
    {
        public enum Phase
        {
            Idle,
            WindUp,
            Swing,
            Recover
        }

        [Header("Wiring")]
        [SerializeField] private PursuerBody body;
        [SerializeField] private Transform target;

        [Header("Tuning")]
        [Tooltip("Timings, reach, arc and damage all come from here. Falls back to the body's profile when empty.")]
        [SerializeField] private PursuerProfile profile;

        private Vector3 _origin;
        private Vector3 _aim;
        private float _timer;
        private float _cooldownLeft;
        private bool _hitEvaluated;

        public Phase CurrentPhase { get; private set; } = Phase.Idle;
        public float PhaseProgress { get; private set; }
        public int LimbIndex { get; private set; }
        public int Swings { get; private set; }
        public int DamageEvents { get; private set; }
        public bool LastSwingHit { get; private set; }
        public bool IsAttacking { get { return CurrentPhase != Phase.Idle; } }

        private PursuerProfile _fallbackProfile;

        /// <summary>Tuning: its own asset, or the body's when this one is empty.</summary>
        public PursuerProfile Profile
        {
            get
            {
                if (profile != null) return profile;
                if (body != null) return body.Profile;
                if (_fallbackProfile == null) _fallbackProfile = PursuerProfile.CreateDefault();
                return _fallbackProfile;
            }
        }

        public float WindupDuration { get { return Profile.windupDuration; } }
        public float SwingDuration { get { return Profile.swingDuration; } }
        public float Reach { get { return Profile.reach; } }
        public float ArcHalfAngle { get { return Profile.arcHalfAngle; } }
        public float DamageAmount { get { return Profile.damage; } }

        private void Awake()
        {
            if (body == null) body = GetComponent<PursuerBody>();
            if (target == null)
            {
                PlayerCombat combat = Object.FindAnyObjectByType<PlayerCombat>();
                if (combat != null) target = combat.transform;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            if (_cooldownLeft > 0f) _cooldownLeft -= dt;
            if (CurrentPhase == Phase.Idle) return;

            if (body == null || !body.IsAlive)
            {
                Abort();
                return;
            }

            _timer += dt;

            switch (CurrentPhase)
            {
                case Phase.WindUp:
                    PhaseProgress = Mathf.Clamp01(_timer / Mathf.Max(0.05f, Profile.windupDuration));
                    body.SetStrike(PursuerBody.StrikePhase.WindUp, LimbIndex, PhaseProgress);
                    if (PhaseProgress >= 1f) BeginSwing();
                    break;

                case Phase.Swing:
                    PhaseProgress = Mathf.Clamp01(_timer / Mathf.Max(0.05f, Profile.swingDuration));
                    body.SetStrike(PursuerBody.StrikePhase.Swing, LimbIndex, PhaseProgress);
                    if (!_hitEvaluated && PhaseProgress >= 0.45f) EvaluateHit();
                    if (PhaseProgress >= 1f) BeginRecover();
                    break;

                default:
                    PhaseProgress = Mathf.Clamp01(_timer / Mathf.Max(0.05f, Profile.recoverDuration));
                    body.SetStrike(PursuerBody.StrikePhase.Recover, LimbIndex, PhaseProgress);
                    if (PhaseProgress >= 1f) Finish();
                    break;
            }
        }

        /// <summary>
        /// Commits to a swing: freezes the aim, picks the limb whose arc line is closest to it, and hands the body
        /// its wind-up. Returns false when the attack is not available this frame.
        /// </summary>
        public bool TryBegin()
        {
            if (IsAttacking || _cooldownLeft > 0f || body == null || !body.IsAlive) return false;

            // A strike rears off a settled stance: the attacking limb is the only foot that leaves the surface.
            if (body.PlantedCount < body.Legs.Length) return false;
            if (target == null)
            {
                PlayerCombat combat = Object.FindAnyObjectByType<PlayerCombat>();
                if (combat == null) return false;
                target = combat.transform;
            }

            _origin = body.CoreCenter;
            Vector3 flat = Vector3.ProjectOnPlane(target.position - _origin, body.SurfaceUp);
            if (flat.sqrMagnitude < 0.01f) return false;

            _aim = flat.normalized;
            _hitEvaluated = false;
            LastSwingHit = false;
            Swings++;
            _timer = 0f;
            PhaseProgress = 0f;
            LimbIndex = ChooseLimb(_aim);

            CurrentPhase = Phase.WindUp;
            body.FaceTowards(target.position);
            body.SetAlert(2);
            body.SetStrike(PursuerBody.StrikePhase.WindUp, LimbIndex, 0f);
            return true;
        }

        /// <summary>The armed limb that faces her: only the limb answers "where does the arc come from".</summary>
        private int ChooseLimb(Vector3 aim)
        {
            int best = 0;
            float bestDot = float.MinValue;
            PursuerLeg[] legs = body.Legs;
            for (int i = 0; i < legs.Length; i++)
            {
                if (!legs[i].Armed) continue;
                Vector3 radial = Vector3.ProjectOnPlane(
                    body.CoreRotation * new Vector3(Mathf.Cos(legs[i].Angle), 0f, Mathf.Sin(legs[i].Angle)), body.SurfaceUp);
                if (radial.sqrMagnitude < 1e-4f) continue;
                float dot = Vector3.Dot(radial.normalized, aim);
                if (dot <= bestDot) continue;
                bestDot = dot;
                best = legs[i].Index;
            }
            return best;
        }

        private void BeginSwing()
        {
            CurrentPhase = Phase.Swing;
            _timer = 0f;
            PhaseProgress = 0f;
            body.SetStrike(PursuerBody.StrikePhase.Swing, LimbIndex, 0f);
        }

        private void BeginRecover()
        {
            CurrentPhase = Phase.Recover;
            _timer = 0f;
            PhaseProgress = 0f;
            body.SetStrike(PursuerBody.StrikePhase.Recover, LimbIndex, 0f);
        }

        private void Finish()
        {
            CurrentPhase = Phase.Idle;
            PhaseProgress = 0f;
            _cooldownLeft = Profile.attackCooldown;
            body.ClearStrike();
        }

        public void Abort()
        {
            CurrentPhase = Phase.Idle;
            PhaseProgress = 0f;
            if (body != null) body.ClearStrike();
        }

        /// <summary>
        /// The hit test against the aim frozen at commit. Movement during the wind-up moves her out of this arc,
        /// which is the whole point of the dodge rule.
        /// </summary>
        private void EvaluateHit()
        {
            _hitEvaluated = true;

            if (target == null)
            {
                LastSwingHit = false;
                return;
            }

            Vector3 toTarget = target.position - _origin;
            Vector3 flat = Vector3.ProjectOnPlane(toTarget, body.SurfaceUp);
            float vertical = Mathf.Abs(Vector3.Dot(toTarget, body.SurfaceUp));

            bool inReach = flat.magnitude <= Profile.reach;
            bool inBand = vertical <= Profile.verticalTolerance;
            bool inArc = flat.sqrMagnitude > 0.0001f && Vector3.Angle(_aim, flat) <= Profile.arcHalfAngle;

            LastSwingHit = inReach && inBand && inArc;
            if (!LastSwingHit)
            {
                Debug.Log("[MeleeSlashAttack] swing spent on nothing — distance=" + flat.magnitude.ToString("0.00") +
                          " (reach " + Profile.reach.ToString("0.00") + ") angle=" +
                          Vector3.Angle(_aim, flat).ToString("0.0") + "° (arc ±" + Profile.arcHalfAngle.ToString("0") + "°)");
                return;
            }

            PlayerCombat combat = target.GetComponent<PlayerCombat>();
            if (combat == null) return;

            combat.TakeDamage(Profile.damage, this);
            DamageEvents++;
            Debug.Log("[MeleeSlashAttack] arc landed for " + Profile.damage + " (swing " + Swings + ") distance=" +
                      flat.magnitude.ToString("0.00") + " angle=" + Vector3.Angle(_aim, flat).ToString("0.0") +
                      "° origin=" + _origin.ToString("0.00") + " player=" + target.position.ToString("0.00"));
        }
    }
}
