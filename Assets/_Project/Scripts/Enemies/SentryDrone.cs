using UnityEngine;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// Placeholder robot enemy for the slice: patrols between two points, chases the player inside
    /// sight range, damages on contact, and can be destroyed or disarmed by a hacked console.
    /// Block-body art on purpose — the read a designer needs right now is behaviour, not looks.
    /// </summary>
    public sealed class SentryDrone : MonoBehaviour, IDamageable
    {
        [Header("Patrol")]
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private float patrolSpeed = 1.7f;
        [SerializeField] private float chaseSpeed = 2.9f;

        [Header("Senses and damage")]
        [SerializeField] private float sightRange = 14f;
        [SerializeField] private float contactRange = 1.5f;
        [SerializeField] private float contactDamage = 12f;
        [SerializeField] private float contactInterval = 0.9f;

        [Header("Health")]
        [SerializeField] private float maxHealth = 30f;

        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private Renderer bodyRenderer;

        private Vector3 _anchorA;
        private Vector3 _anchorB;
        private bool _hasPatrol;
        private bool _headingToB = true;
        private float _contactTimer;
        private MaterialPropertyBlock _block;
        private Color _baseColor = Color.white;

        public float Health { get; private set; }
        public bool IsAlive { get; private set; } = true;
        public bool IsDisarmed { get; private set; }
        public string State { get; private set; } = "idle";
        public int DamageEvents { get; private set; }

        private void Awake()
        {
            Health = maxHealth;
            if (pointA != null && pointB != null)
            {
                _anchorA = pointA.position;
                _anchorB = pointB.position;
                _hasPatrol = true;
            }
            if (bodyRenderer == null) bodyRenderer = GetComponentInChildren<Renderer>();
            if (bodyRenderer != null && bodyRenderer.sharedMaterial != null) _baseColor = bodyRenderer.sharedMaterial.color;
            if (target == null)
            {
                var combat = Object.FindAnyObjectByType<ActionAdventure.Player.PlayerCombat>();
                if (combat != null) target = combat.transform;
            }
        }

        private void Update()
        {
            if (!IsAlive || IsDisarmed) return;
            if (target == null) return;

            if (_contactTimer > 0f) _contactTimer -= Time.deltaTime;

            float distance = Vector3.Distance(transform.position, target.position);
            if (distance <= sightRange) Chase(distance);
            else Patrol();

            FaceTarget();
        }

        private void Chase(float distance)
        {
            State = "chase";
            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;

            // Stop closing at contact range: a drone that keeps walking into the player shoves the
            // CharacterController across the map instead of fighting them.
            if (toTarget.magnitude > contactRange && toTarget.sqrMagnitude > 0.01f)
                transform.position += toTarget.normalized * (chaseSpeed * Time.deltaTime);

            // Contact is a horizontal test: the body hovers at chest height, so a 3D check would
            // only ever fire when the player stood directly underneath it.
            if (toTarget.magnitude > contactRange || _contactTimer > 0f) return;

            var combat = target.GetComponent<ActionAdventure.Player.PlayerCombat>();
            if (combat == null) return;

            combat.TakeDamage(contactDamage, this);
            DamageEvents++;
            _contactTimer = contactInterval;
            Flash(Color.red);
        }

        private void Patrol()
        {
            State = "patrol";
            if (!_hasPatrol) return;

            Vector3 destination = _headingToB ? _anchorB : _anchorA;
            Vector3 flat = destination;
            flat.y = transform.position.y;
            transform.position = Vector3.MoveTowards(transform.position, flat, patrolSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, flat) < 0.05f) _headingToB = !_headingToB;
        }

        private void FaceTarget()
        {
            Vector3 look = target.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 6f * Time.deltaTime);
        }

        /// <summary>Returns whether the drone is still alive; <paramref name="wasFinal"/> marks the killing blow.</summary>
        public bool TakeDamage(float amount, out bool wasFinal)
        {
            wasFinal = false;
            if (!IsAlive || IsDisarmed || amount <= 0f) return IsAlive;

            Health -= amount;
            Flash(Color.white);

            if (Health > 0f) return true;

            wasFinal = true;
            Health = 0f;
            IsAlive = false;
            State = "dead";
            Debug.Log("[SentryDrone] " + name + " destroyed");
            Destroy(gameObject, 0.25f);
            return false;
        }

        /// <summary>A hacked console switches this sentry off: it drops, greys out and stops acting.</summary>
        public void Disarm()
        {
            if (!IsAlive || IsDisarmed) return;
            IsDisarmed = true;
            State = "disarmed";
            Vector3 dropped = transform.position;
            dropped.y -= 0.85f;
            transform.position = dropped;
            Flash(new Color(0.22f, 0.22f, 0.24f));
            Debug.Log("[SentryDrone] " + name + " disarmed");
        }

        private void Flash(Color color)
        {
            if (bodyRenderer == null) return;
            if (_block == null) _block = new MaterialPropertyBlock();
            bodyRenderer.GetPropertyBlock(_block);
            _block.SetColor("_BaseColor", color);
            _block.SetColor("_Color", color);
            bodyRenderer.SetPropertyBlock(_block);
        }
    }
}
