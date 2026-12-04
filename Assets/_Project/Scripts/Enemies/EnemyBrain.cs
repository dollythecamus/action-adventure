using UnityEngine;

namespace ActionAdventure.Enemies
{
    public interface IEnemySightSource
    {
        bool Sees(Transform target);
    }

    /// <summary>
    /// One brain, several bodies (DESIGN §5). Search → Chase → Attack → Flee → Return, with perception and the
    /// state clock owned here so a new body only supplies what its own states do. The radial pursuer is the first
    /// subclass; the sentry prototype keeps its own simpler loop until a ranged body needs this one.
    /// </summary>
    public abstract class EnemyBrain : MonoBehaviour
    {
        public enum BrainState
        {
            Search,
            Chase,
            Attack,
            Flee,
            Return
        }

        [Header("Target")]
        [SerializeField] protected Transform target;

        [Header("Perception")]
        [SerializeField] protected float sightRange = 14f;
        [SerializeField] protected float loseSightSeconds = 3f;
        [SerializeField] private bool useLocalSight = true;
        [SerializeField, Tooltip("Optional scene component implementing IEnemySightSource.")]
        private MonoBehaviour externalSight;

        [Header("Probe / debug")]
        [SerializeField] protected bool logStates = true;

        private float _unseenTime;

        public BrainState State { get; private set; } = BrainState.Search;
        public string StateName { get { return State.ToString().ToLowerInvariant(); } }
        public float TimeInState { get; private set; }
        public bool CanSeeTarget { get; private set; }
        public float TimeSinceSeen { get { return _unseenTime; } }
        public float DistanceToTarget { get; protected set; }
        public int Transitions { get; private set; }
        public Transform Target { get { return target; } }

        /// <summary>Where this body perceives from — the core for the pursuer, the hull for a drone.</summary>
        protected abstract Vector3 EyePosition { get; }

        protected virtual void Awake()
        {
            if (target == null) AcquireTarget();
        }

        protected void AcquireTarget()
        {
            ActionAdventure.Player.PlayerCombat combat = Object.FindAnyObjectByType<ActionAdventure.Player.PlayerCombat>();
            if (combat != null) target = combat.transform;
        }

        protected virtual void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            TimeInState += dt;
            Perceive(dt);
            TickBeforeState(dt);

            switch (State)
            {
                case BrainState.Search:
                    TickSearch(dt);
                    break;
                case BrainState.Chase:
                    TickChase(dt);
                    break;
                case BrainState.Attack:
                    TickAttack(dt);
                    break;
                case BrainState.Flee:
                    TickFlee(dt);
                    break;
                default:
                    TickReturn(dt);
                    break;
            }
        }

        private void Perceive(float dt)
        {
            if (target == null)
            {
                AcquireTarget();
                CanSeeTarget = false;
                return;
            }

            Vector3 origin = EyePosition;
            Vector3 aimPoint = target.position + Vector3.up * 1.2f;
            DistanceToTarget = Vector3.Distance(origin, aimPoint);

            bool inRange = DistanceToTarget <= sightRange;
            bool clear = false;
            if (useLocalSight && inRange)
            {
                RaycastHit hit;
                // A line that reaches her is clear; our own hit volume and her body both count as "not blocking".
                clear = !Physics.Linecast(origin, aimPoint, out hit, ~0, QueryTriggerInteraction.Ignore)
                        || hit.collider == null
                        || hit.collider.GetComponentInParent<PursuerBody>() != null
                        || hit.collider.GetComponentInParent<ActionAdventure.Player.PlayerCombat>() != null;
            }

            CanSeeTarget = clear || (externalSight && externalSight.isActiveAndEnabled &&
                externalSight is IEnemySightSource source && source.Sees(target));
            _unseenTime = CanSeeTarget ? 0f : _unseenTime + dt;
        }

        /// <summary>Per-body check that runs every frame before the state (health, death, a forced flee).</summary>
        protected virtual void TickBeforeState(float dt)
        {
        }

        protected void Transition(BrainState next)
        {
            if (State == next) return;

            if (logStates) Debug.Log("[EnemyBrain] " + name + " " + State.ToString().ToLowerInvariant() + " → " + next.ToString().ToLowerInvariant());
            State = next;
            TimeInState = 0f;
            Transitions++;
            OnStateEntered(next);
        }

        protected virtual void OnStateEntered(BrainState state)
        {
        }

        protected abstract void TickSearch(float dt);
        protected abstract void TickChase(float dt);
        protected abstract void TickAttack(float dt);
        protected abstract void TickFlee(float dt);
        protected abstract void TickReturn(float dt);
    }
}
