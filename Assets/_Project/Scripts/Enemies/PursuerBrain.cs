using UnityEngine;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// The radial five-leg pursuer's decisions (DESIGN §5.1). It shares the five-state loop with every other body
    /// through <see cref="EnemyBrain"/>; what it adds is the two things this body can do that a drone cannot:
    /// strike from whatever surface it stands on, and flee upward onto a wall or the ceiling.
    /// </summary>
    public sealed class PursuerBrain : EnemyBrain
    {
        [Header("Wiring")]
        [SerializeField] private PursuerBody body;
        [SerializeField] private MeleeSlashAttack attack;
        [SerializeField] private WalkableSurfaceSet surfaceSet;

        [Header("Post")]
        [Tooltip("World point on the floor the body patrols back to.")]
        [SerializeField] private Vector3 postPosition;

        [Header("Tuning")]
        [Tooltip("Engagement, flee and sight numbers all come from here. Falls back to the body's profile when empty.")]
        [SerializeField] private PursuerProfile profile;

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

        private bool _fleeTravelBegun;
        private bool _fleeing;
        private int _attacksStarted;
        private float _fleeLogTimer;
        private float _fleeWait;

        protected override Vector3 EyePosition
        {
            get { return body != null ? body.CoreCenter : transform.position; }
        }

        public PursuerBody Body { get { return body; } }
        public int AttacksStarted { get { return _attacksStarted; } }

        protected override void Awake()
        {
            base.Awake();
            if (body == null) body = GetComponent<PursuerBody>();
            if (attack == null) attack = GetComponent<MeleeSlashAttack>();

            // The shared brain's perception numbers are the profile's, so there is one surface to tune.
            sightRange = Profile.sightRange;
            loseSightSeconds = Profile.loseSightSeconds;
        }

        protected override void TickBeforeState(float dt)
        {
            if (body == null || !body.IsAlive) return;

            if (State != BrainState.Flee && body.HealthFraction <= Profile.fleeHealthFraction)
            {
                Transition(BrainState.Flee);
                return;
            }

            body.SetAlert(CanSeeTarget ? (State == BrainState.Attack ? 2 : 1) : 0);
        }

        protected override void OnStateEntered(BrainState state)
        {
            if (body == null) return;

            if (state == BrainState.Flee)
            {
                _fleeTravelBegun = false;
                _fleeWait = 0f;
            }
            if (state == BrainState.Return) _fleeing = false;
            if (state == BrainState.Attack) _attacksStarted++;
        }

        protected override void TickSearch(float dt)
        {
            if (body == null || !body.IsAlive) return;

            Vector3 toPost = Vector3.ProjectOnPlane(postPosition - body.CoreCenter, body.SurfaceUp);
            if (toPost.magnitude > 1.2f)
            {
                body.MoveTowards(postPosition, 0.45f);
            }
            else
            {
                body.StopMoving();
                // A slow sweep of the core light: it is looking, and that is readable before it moves.
                Vector3 forward = body.CoreRotation * Vector3.forward;
                Vector3 sweep = Quaternion.AngleAxis(Mathf.Sin(Time.time * 0.7f) * 75f, body.SurfaceUp) * forward;
                body.FaceTowards(body.CoreCenter + sweep * 3f);
            }

            if (CanSeeTarget) Transition(BrainState.Chase);
        }

        protected override void TickChase(float dt)
        {
            if (body == null || !body.IsAlive || target == null) return;

            body.MoveTowards(target.position, 1f);

            if (TimeSinceSeen > loseSightSeconds)
            {
                Transition(BrainState.Return);
                return;
            }

            if (CanSeeTarget && DistanceToTarget <= Profile.attackEnterDistance) Transition(BrainState.Attack);
        }

        protected override void TickAttack(float dt)
        {
            if (body == null || !body.IsAlive || target == null) return;

            body.StopMoving();
            body.FaceTowards(target.position);

            if (DistanceToTarget > Profile.attackExitDistance || TimeSinceSeen > Profile.loseSightSeconds)
            {
                if (logStates) Debug.Log("[PursuerBrain] dropping the attack: distance=" + DistanceToTarget.ToString("0.00") +
                                         " unseen=" + TimeSinceSeen.ToString("0.00") + " phase=" + (attack != null ? attack.CurrentPhase.ToString() : "none"));
                if (attack != null) attack.Abort();
                Transition(BrainState.Chase);
                return;
            }

            if (attack != null && attack.IsAttacking) return;

            if (!attack.TryBegin()) return;
        }

        protected override void TickFlee(float dt)
        {
            if (body == null || !body.IsAlive) return;

            if (!_fleeTravelBegun)
            {
                _fleeTravelBegun = true;
                _fleeing = true;
                body.StopMoving();
                body.SetAlert(2);

                WalkableSurface escape = surfaceSet != null
                    ? surfaceSet.FindEscapeSurface(body.CurrentSurface, body.CoreCenter)
                    : null;

                if (escape == null || !body.BeginTravel(escape))
                {
                    // Nothing to climb onto: it can only hold its ground.
                    Debug.LogWarning("[PursuerBrain] no escape surface reachable — flee has nowhere to go");
                }
            }

            if (body.IsTransitioning) return;

            bool outOfReach = body.CurrentSurface != null && !body.CurrentSurface.IsFloorLike;
            // "She disengaged" is two things: she left the room, or she stayed out of the exchange long enough
            // that the body reads the fight as over and comes back down (D44: leaving is a legitimate end).
            bool outOfTheExchange = DistanceToTarget > Profile.attackExitDistance;
            if (outOfReach && outOfTheExchange) _fleeWait += dt;
            else _fleeWait = 0f;

            bool disengaged = DistanceToTarget > Profile.disengageDistance
                              || TimeSinceSeen > Profile.loseSightSeconds
                              || _fleeWait > Profile.fleeHoldSeconds;

            _fleeLogTimer += dt;
            if (logStates && _fleeLogTimer > 1f)
            {
                _fleeLogTimer = 0f;
                Debug.Log("[PursuerBrain] flee tick: surface='" + (body.CurrentSurface != null ? body.CurrentSurface.Label : "none") +
                          "' distance=" + DistanceToTarget.ToString("0.00") + " unseen=" + TimeSinceSeen.ToString("0.00") +
                          " outOfReach=" + outOfReach + " disengaged=" + disengaged +
                          " playerAt=" + (target != null ? target.position.ToString("0.0") : "none"));
            }

            if (outOfReach && disengaged)
            {
                if (logStates) Debug.Log("[PursuerBrain] disengaged (distance=" + DistanceToTarget.ToString("0.0") +
                                         " unseen=" + TimeSinceSeen.ToString("0.0") + ") — leaving '" + body.CurrentSurface.Label + "'");
                WalkableSurface home = surfaceSet != null ? surfaceSet.ClosestFloor(body.CoreCenter) : null;
                if (home != null) body.BeginTravel(home);
                return;
            }

            if (!outOfReach && _fleeing && TimeSinceSeen > loseSightSeconds)
            {
                Transition(BrainState.Return);
                return;
            }

            body.StopMoving();
        }

        protected override void TickReturn(float dt)
        {
            if (body == null || !body.IsAlive) return;

            if (surfaceSet != null && body.CurrentSurface != null && !body.CurrentSurface.IsFloorLike && !body.IsTransitioning)
            {
                WalkableSurface home = surfaceSet.ClosestFloor(body.CoreCenter);
                if (home != null) body.BeginTravel(home);
                return;
            }

            Vector3 toPost = Vector3.ProjectOnPlane(postPosition - body.CoreCenter, body.SurfaceUp);
            if (toPost.magnitude > 1f)
            {
                body.MoveTowards(postPosition, 0.55f);
                return;
            }

            Transition(BrainState.Search);
        }

        /// <summary>Wiring entry point for the arena builder (AddComponent never fills references).</summary>
        public void Configure(PursuerBody pursuerBody, MeleeSlashAttack slash, WalkableSurfaceSet surfaces, Vector3 post)
        {
            body = pursuerBody;
            attack = slash;
            surfaceSet = surfaces;
            postPosition = post;
        }
    }
}
