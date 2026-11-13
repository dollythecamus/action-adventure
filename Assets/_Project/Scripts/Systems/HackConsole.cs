using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionAdventure.Systems
{
    /// <summary>
    /// The brain-interface interaction for the slice: stand at a console, hold Q, and the link
    /// resolves over a couple of seconds. A completed hack opens its door and disarms the sentries
    /// wired to it — one console, two visible consequences.
    /// No canvas: status is a world-space label so the read stays spatial.
    /// </summary>
    public sealed class HackConsole : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private Transform player;
        [SerializeField] private Transform view;
        [SerializeField] private SecurityDoor door;
        [SerializeField] private ActionAdventure.Enemies.SentryDrone[] wiredSentries;
        [SerializeField] private TextMesh statusLabel;
        [SerializeField] private Renderer ringRenderer;

        [Header("Feel")]
        [SerializeField] private float interactRange = 3.2f;
        [SerializeField] private float hackDuration = 1.6f;

        private float _progress;
        private MaterialPropertyBlock _block;

        public bool IsHacked { get; private set; }
        public float Progress => _progress;
        public bool PlayerInRange { get; private set; }

        private void Awake()
        {
            if (player == null)
            {
                var combat = Object.FindAnyObjectByType<ActionAdventure.Player.PlayerCombat>();
                if (combat != null) player = combat.transform;
            }
            if (view == null && Camera.main != null) view = Camera.main.transform;
            UpdateLabel();
        }

        private void Update()
        {
            if (!IsHacked && Keyboard.current != null)
            {
                PlayerInRange = PlayerIsInRange();
                if (PlayerInRange && Keyboard.current.qKey.isPressed) AdvanceHack(Time.deltaTime);
            }

            Tint(IsHacked ? new Color(0.25f, 0.95f, 0.55f) : Color.Lerp(new Color(0.2f, 0.55f, 0.85f), Color.white, _progress));
        }

        private bool PlayerIsInRange()
        {
            if (player == null) return false;
            Vector3 delta = player.position - transform.position;
            delta.y = 0f;
            return delta.magnitude <= interactRange;
        }

        /// <summary>Public so a probe can drive the hold without a real keyboard.</summary>
        public void AdvanceHack(float deltaTime)
        {
            if (IsHacked) return;

            _progress = Mathf.Clamp01(_progress + deltaTime / Mathf.Max(0.1f, hackDuration));
            UpdateLabel();
            if (_progress < 1f) return;

            IsHacked = true;
            Complete();
        }

        private void Complete()
        {
            if (door != null) door.Open();
            if (wiredSentries != null)
                foreach (var sentry in wiredSentries)
                    if (sentry != null) sentry.Disarm();

            UpdateLabel();
            Debug.Log("[HackConsole] " + name + " hacked — door opened, " +
                      (wiredSentries != null ? wiredSentries.Length : 0) + " sentries disarmed");
        }

        private void UpdateLabel()
        {
            if (statusLabel == null) return;
            if (IsHacked) statusLabel.text = "LINK ESTABLISHED\nvault open";
            else if (_progress > 0f) statusLabel.text = "HACKING " + Mathf.RoundToInt(_progress * 100f) + "%";
            else statusLabel.text = PlayerIsInRange() ? "HOLD Q — LINK" : "BRAIN INTERFACE\nconsole";
        }

        private void Tint(Color color)
        {
            if (ringRenderer == null) return;
            if (_block == null) _block = new MaterialPropertyBlock();
            ringRenderer.GetPropertyBlock(_block);
            _block.SetColor("_BaseColor", color);
            _block.SetColor("_Color", color);
            ringRenderer.SetPropertyBlock(_block);
        }
    }
}
