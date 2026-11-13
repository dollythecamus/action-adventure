using ActionAdventure.Enemies;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Prototype combat: a data-spike raycast attack (left mouse), health, and respawn at the
    /// spawn point. Numbers are provisional; no UI is built here on purpose — the brief asks for
    /// diegetic UI, and this slice only needs to be measurable.
    /// </summary>
    public sealed class PlayerCombat : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform view;
        [SerializeField] private SandboxMovementController movement;

        [Header("Health")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float respawnDelay = 1.2f;

        [Header("Data spike")]
        [SerializeField] private float attackRange = 16f;
        [SerializeField] private float attackDamage = 14f;
        [SerializeField] private float attackCooldown = 0.28f;

        [Header("Probe / debug")]
        [SerializeField] private bool logEvents = true;

        private float _attackCooldownLeft;
        private float _respawnLeft;
        private Vector3 _spawnPosition;
        private Quaternion _spawnRotation;

        public float Health { get; private set; }
        public float MaxHealth => maxHealth;
        public bool IsAlive { get; private set; } = true;
        public int ShotsFired { get; private set; }
        public int Kills { get; private set; }
        public string LastAttackResult { get; private set; } = "none";

        private void Awake()
        {
            Health = maxHealth;
            _spawnPosition = transform.position;
            _spawnRotation = transform.rotation;
            if (view == null && Camera.main != null) view = Camera.main.transform;
            if (movement == null) movement = GetComponent<SandboxMovementController>();
        }

        private void Update()
        {
            if (_attackCooldownLeft > 0f) _attackCooldownLeft -= Time.deltaTime;

            if (!IsAlive)
            {
                _respawnLeft -= Time.deltaTime;
                if (_respawnLeft <= 0f) Respawn();
                return;
            }

            if (Mouse.current == null) return;
            if (Mouse.current.leftButton.wasPressedThisFrame && _attackCooldownLeft <= 0f) FireDataSpike();
        }

        /// <summary>
        /// Fires the data spike along the view direction. Public so the intent can be driven
        /// without a device (probes) and so future abilities can trigger it.
        /// </summary>
        public string FireDataSpike()
        {
            _attackCooldownLeft = attackCooldown;
            ShotsFired++;

            Transform origin = view != null ? view : transform;
            if (!Physics.Raycast(origin.position, origin.forward, out RaycastHit hit, attackRange,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                LastAttackResult = "miss";
                return LastAttackResult;
            }

            SentryDrone drone = hit.collider.GetComponentInParent<SentryDrone>();
            if (drone == null)
            {
                LastAttackResult = "hit " + hit.collider.name + " (not a sentry)";
                return LastAttackResult;
            }

            bool stayedAlive = drone.TakeDamage(attackDamage, out bool wasFinal);
            LastAttackResult = wasFinal ? "killed " + drone.name : "hit " + drone.name;
            if (wasFinal) Kills++;
            else if (!stayedAlive) LastAttackResult = "ignored " + drone.name;
            if (logEvents) Debug.Log("[PlayerCombat] " + LastAttackResult);
            return LastAttackResult;
        }

        public void TakeDamage(float amount, Object source = null)
        {
            if (!IsAlive || amount <= 0f) return;

            Health -= amount;
            if (logEvents) Debug.Log("[PlayerCombat] took " + amount + " from " + (source != null ? source.name : "unknown") + " → " + Health);

            if (Health <= 0f)
            {
                Health = 0f;
                IsAlive = false;
                _respawnLeft = respawnDelay;
                if (movement != null)
                {
                    movement.ResetMotion();
                    movement.enabled = false;
                }
                Debug.Log("[PlayerCombat] died — respawning in " + respawnDelay + "s");
            }
        }

        public void Kill()
        {
            TakeDamage(Health <= 0f ? 0f : Health + 1f);
        }

        private void Respawn()
        {
            if (movement != null) movement.enabled = false;
            transform.position = _spawnPosition;
            transform.rotation = _spawnRotation;
            if (movement != null)
            {
                movement.enabled = true;
                movement.ResetMotion();
            }

            Health = maxHealth;
            IsAlive = true;
            Debug.Log("[PlayerCombat] respawned at " + _spawnPosition);
        }
    }
}
