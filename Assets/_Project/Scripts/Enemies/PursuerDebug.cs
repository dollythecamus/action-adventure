using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// Her tuning rig (2026-11-18). Screen overlay plus a click-to-walk command mode, so the gait can be watched and
    /// adjusted while the body is on a floor, a wall or the ceiling.
    ///
    /// Keys: **F1** overlay · **T** command mode (the brain stops, the cursor frees, a left click sends the body to
    /// the surface point under it) · **R** back to the brain. While command mode is on the body travels to the
    /// clicked face when it is a different one, and walks to the point when it is the same face.
    /// </summary>
    public sealed class PursuerDebug : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private PursuerBody body;
        [SerializeField] private PursuerBrain brain;
        [SerializeField] private WalkableSurfaceSet surfaceSet;
        [SerializeField] private Camera view;

        [Header("Overlay")]
        [SerializeField] private bool overlayVisible = true;
        [SerializeField] private bool commandMode;

        private bool _travelIssued;
        private Vector3 _commandPoint;
        private WalkableSurface _commandSurface;
        private Transform _marker;
        private Renderer _markerRenderer;
        private float _stepsPerSecond;
        private int _lastStepCount;
        private float _stepClock;
        private string _notice = string.Empty;
        private float _noticeLeft;

        public bool CommandMode { get { return commandMode; } }
        public bool HasCommand { get; private set; }

        private void Awake()
        {
            if (body == null) body = GetComponentInParent<PursuerBody>();
            if (brain == null) brain = GetComponentInParent<PursuerBrain>();
            if (view == null && Camera.main != null) view = Camera.main;
            if (surfaceSet == null && body != null && body.CurrentSurface != null)
                surfaceSet = body.CurrentSurface.GetComponentInParent<WalkableSurfaceSet>();

            CreateMarker();
        }

        private void CreateMarker()
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "Pursuer Debug Target";
            marker.transform.SetParent(transform, false);
            marker.transform.localScale = new Vector3(0.45f, 0.01f, 0.45f);
            Collider collider = marker.GetComponent<Collider>();
            if (collider != null) Destroy(collider);

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = new Color(0.3f, 1f, 0.6f);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", new Color(0.3f, 1f, 0.6f));
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", new Color(0.2f, 0.9f, 0.4f));
            }
            marker.GetComponent<Renderer>().sharedMaterial = material;

            _marker = marker.transform;
            _markerRenderer = marker.GetComponent<Renderer>();
            marker.SetActive(false);
        }

        private void Update()
        {
            if (Keyboard.current == null || body == null) return;

            if (Keyboard.current.f1Key.wasPressedThisFrame) overlayVisible = !overlayVisible;
            if (Keyboard.current.tKey.wasPressedThisFrame) SetCommandMode(!commandMode);
            if (Keyboard.current.rKey.wasPressedThisFrame && commandMode) SetCommandMode(false);

            if (_noticeLeft > 0f) _noticeLeft -= Time.deltaTime;

            if (!commandMode) TrackSteps(Time.deltaTime);
            else TickCommand();

            UpdateMarker();
        }

        private void TrackSteps(float dt)
        {
            _stepClock += dt;
            if (_stepClock < 1f) return;
            _stepsPerSecond = Mathf.Lerp(_stepsPerSecond, (body.StepCount - _lastStepCount) / _stepClock, 0.5f);
            _lastStepCount = body.StepCount;
            _stepClock = 0f;
        }

        private void SetCommandMode(bool on)
        {
            commandMode = on;
            if (brain != null) brain.enabled = !on;
            if (on)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                _lastStepCount = body.StepCount;
                _stepClock = 0f;
                Notice("command mode — left click a surface to send it there (R returns it to the brain)");
            }
            else
            {
                HasCommand = false;
                _travelIssued = false;
                body.StopMoving();
                Notice("brain back in control");
            }
        }

        private void TickCommand()
        {
            if (!HasCommand) return;

            if (body.IsTransitioning) return;

            if (_commandSurface != null && body.CurrentSurface != _commandSurface)
            {
                if (!_travelIssued)
                {
                    _travelIssued = body.BeginTravel(_commandSurface);
                    if (!_travelIssued) Notice("'" + _commandSurface.Label + "' is not reachable from here");
                }
                return;
            }

            _travelIssued = false;

            Vector3 flat = Vector3.ProjectOnPlane(_commandPoint - body.CoreCenter, body.SurfaceUp);
            if (flat.magnitude > 0.45f) body.MoveTowards(_commandPoint, 1f);
            else body.StopMoving();
        }

        private void IssueCommand()
        {
            if (view == null) return;

            Ray ray = view.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            WalkableSurface surface = null;
            Vector3 point = Vector3.zero;

            if (Physics.Raycast(ray, out hit, 400f, ~0, QueryTriggerInteraction.Ignore))
            {
                surface = hit.collider.GetComponentInParent<WalkableSurface>();
                point = hit.point;
            }

            if (surface == null)
            {
                point = ray.origin + ray.direction * 12f;
                if (surfaceSet != null) surface = surfaceSet.Closest(point);
                if (surface == null || surface.DistanceTo(point) > 4f)
                {
                    Notice("no authored surface under that click");
                    return;
                }
            }

            _commandSurface = surface;
            _commandPoint = surface.ClosestPoint(point);
            _travelIssued = false;
            HasCommand = true;
            Debug.Log("[PursuerDebug] command → '" + surface.Label + "' at " + _commandPoint);

            if (brain != null) brain.enabled = false;
        }

        private void UpdateMarker()
        {
            if (_marker == null) return;
            bool show = commandMode && HasCommand;
            if (_marker.gameObject.activeSelf != show) _marker.gameObject.SetActive(show);
            if (!show) return;

            Vector3 up = _commandSurface != null ? _commandSurface.Normal : Vector3.up;
            _marker.position = _commandPoint + up * 0.015f;
            _marker.rotation = Quaternion.FromToRotation(Vector3.up, up);
            if (_markerRenderer != null) _markerRenderer.enabled = true;

            Debug.DrawLine(body.CoreCenter, _commandPoint, new Color(0.3f, 1f, 0.6f));
        }

        private void Notice(string text)
        {
            _notice = text;
            _noticeLeft = 4f;
            Debug.Log("[PursuerDebug] " + text);
        }

        private void OnGUI()
        {
            if (body == null) return;

            if (commandMode && Mouse.current != null && Cursor.lockState != CursorLockMode.Locked &&
                Mouse.current.leftButton.wasPressedThisFrame && Event.current.type == EventType.MouseDown)
            {
                // OnGUI sees the click reliably inside the Game view even when a component's Update does not.
                IssueCommand();
            }

            if (!overlayVisible) return;

            float width = 430f;
            float height = 300f;
            GUI.color = new Color(0f, 0f, 0f, 0.62f);
            GUI.DrawTexture(new Rect(10f, 10f, width, height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 13;
            style.richText = false;
            style.wordWrap = false;

            string surfaceKind = "floor";
            Vector3 up = body.SurfaceUp;
            if (up.y < -0.6f) surfaceKind = "CEILING";
            else if (Mathf.Abs(up.y) < 0.4f) surfaceKind = "WALL";

            string state = brain != null ? (brain.enabled ? brain.StateName : "command") : "?";
            string attack = "—";
            MeleeSlashAttack slash = body.GetComponent<MeleeSlashAttack>();
            if (slash != null && slash.IsAttacking)
                attack = slash.CurrentPhase + " " + Mathf.RoundToInt(slash.PhaseProgress * 100f) + "%";
            else if (slash != null)
                attack = "idle (dan " + slash.DamageAmount.ToString("0") + ")";

            string[] lines =
            {
                "PURSUER — " + (commandMode ? "COMMAND" : "BRAIN " + state),
                "surface   " + (body.CurrentSurface != null ? body.CurrentSurface.Label : "none") +
                    "  [" + surfaceKind + "]  up=(" + up.x.ToString("0.00") + "," + up.y.ToString("0.00") + "," + up.z.ToString("0.00") + ")",
                "stance    core " + body.Height.ToString("0.00") + " m · shell " + body.StandingHeight.ToString("0.00") +
                    " m · raise " + Mathf.RoundToInt(body.Raise * 100f) + "%",
                "gait      planted " + body.PlantedCount + "/" + body.Legs.Length + " · stepping " + body.SteppingCount +
                    " · steps " + body.StepCount + " (" + _stepsPerSecond.ToString("0.0") + "/s)",
                "travel    " + (body.IsTransitioning && body.TravelTarget != null ? "→ " + body.TravelTarget.Label : "—"),
                "attack    " + attack + " · alert " + body.AlertLevel,
                "health    " + body.Health.ToString("0") + "/" + body.MaxHealth.ToString("0"),
                "command   " + (HasCommand && _commandSurface != null
                    ? "'" + _commandSurface.Label + "' at " + _commandPoint.ToString("0.0")
                    : "none"),
                "",
                "F1 overlay   T command mode   R brain",
                commandMode ? "LMB: click a face to send it there (ESC frees the cursor)" : "command mode off"
            };

            // profile values, so tuning happens with the numbers on screen
            PursuerProfile p = body.Profile;
            if (p != null)
            {
                lines[8] = "tune      stride " + p.stepStride.ToString("0.00") + " · step " + p.stepDuration.ToString("0.00") +
                           "s · lift " + p.stepLift.ToString("0.00") + " · stand " + p.standHeight.ToString("0.00") +
                           " · rear " + p.rearHeight.ToString("0.00");
            }

            float y = 18f;
            for (int i = 0; i < lines.Length; i++)
            {
                GUI.Label(new Rect(22f, y, width - 12f, 20f), lines[i], style);
                y += 19f;
            }

            if (_noticeLeft > 0f)
            {
                GUIStyle notice = new GUIStyle(style);
                notice.normal.textColor = new Color(1f, 0.85f, 0.35f);
                GUI.Label(new Rect(22f, y + 4f, width - 12f, 20f), _notice, notice);
            }
        }
    }
}
