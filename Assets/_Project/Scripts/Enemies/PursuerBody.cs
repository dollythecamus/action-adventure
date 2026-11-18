using System;
using UnityEngine;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// The radial five-leg pursuer's body (DESIGN §5.1). It owns the rig, the gait, the stance solve and the
    /// telegraph; it makes no decisions — <see cref="PursuerBrain"/> does that and <see cref="MeleeSlashAttack"/>
    /// holds the attack numbers.
    ///
    /// The rule the whole body holds to: **the legs drive the body, never the reverse.** Every foot is an IK target
    /// on an authored <see cref="WalkableSurface"/>; the core's position and orientation are solved from the feet
    /// that are down, and the rear-up is the legs pushing the core up rather than a pose played over it. One rule
    /// therefore holds on a floor, a wall and a ceiling.
    ///
    /// The rig is built from primitives at runtime on purpose: this pass is behaviour, not art (her call,
    /// 2026-11-17 — block-body primitives plus one emissive core eye, zero asset risk).
    /// </summary>
    public sealed class PursuerBody : MonoBehaviour, IDamageable
    {
        public enum StrikePhase
        {
            None,
            WindUp,
            Swing,
            Recover
        }

        [Header("Authored surfaces")]
        [Tooltip("The level's authored walkable faces. Nothing here raycasts for a surface to walk on.")]
        [SerializeField] private WalkableSurfaceSet surfaceSet;

        [Header("Tuning")]
        [Tooltip("Every number the body uses — stance, gait, reach, telegraph. Change the asset, not this script.")]
        [SerializeField] private PursuerProfile profile;

        [Header("Probe / debug")]
        [SerializeField] private bool logEvents = true;

        private PursuerProfile _fallbackProfile;
        private float _heightFloor;
        private PursuerLeg[] _legs = new PursuerLeg[0];
        private Transform _eye;
        private Renderer _eyeRenderer;
        private Light _coreLight;
        private SphereCollider _hitVolume;
        private MaterialPropertyBlock _block;
        private Color _glow = Color.cyan;

        private WalkableSurface _surface;
        private Vector3 _up = Vector3.up;
        private Vector3 _forward = Vector3.forward;
        private Vector3 _center;
        private Quaternion _coreRotation = Quaternion.identity;
        private float _height = 0.8f;

        private float _raise;
        private float _raiseTarget;
        private int _alert;
        private float _pulse;

        private Vector3 _travel;
        private Vector3 _faceTarget;
        private float _speedScale;
        private float _staggerLeft;

        private int _strikeLimb = -1;
        private StrikePhase _strikePhase = StrikePhase.None;
        private float _strikeProgress;

        private bool _transitioning;
        private float _transitionT;
        private WalkableSurface _transitionTo;
        private Vector3 _transitionStartCenter;
        private Vector3 _transitionEndCenter;
        private Vector3 _transitionStartUp;
        private Vector3 _transitionEndForward;
        private Vector3[] _transitionStartFeet = new Vector3[0];
        private Vector3[] _transitionEndFeet = new Vector3[0];

        private int _stepCount;
        private int _stepsInFlight;
        private int _maxSimultaneousSteps;
        private float _deadTimer;

        public event Action<WalkableSurface> SurfaceArrived;

        /// <summary>The tuning asset, or a runtime default when nothing is wired (the builder always wires one).</summary>
        public PursuerProfile Profile
        {
            get
            {
                if (profile == null)
                {
                    if (_fallbackProfile == null) _fallbackProfile = PursuerProfile.CreateDefault();
                    profile = _fallbackProfile;
                }
                return profile;
            }
        }

        public bool IsAlive { get; private set; } = true;
        public float Health { get; private set; }
        public float MaxHealth { get { return Profile.maxHealth; } }
        public float HealthFraction { get { return MaxHealth <= 0f ? 0f : Health / MaxHealth; } }

        public WalkableSurface CurrentSurface { get { return _surface; } }

        /// <summary>The face the body is travelling to, or null when it is not travelling.</summary>
        public WalkableSurface TravelTarget { get { return _transitioning ? _transitionTo : null; } }

        /// <summary>Feet off the surface for a gait step, this frame.</summary>
        public int SteppingCount
        {
            get
            {
                int stepping = 0;
                for (int i = 0; i < _legs.Length; i++)
                    if (_legs[i].Stepping) stepping++;
                return stepping;
            }
        }
        public Vector3 SurfaceUp { get { return _up; } }
        public Vector3 CoreCenter { get { return _center; } }
        public Quaternion CoreRotation { get { return _coreRotation; } }

        /// <summary>Core-centre height above the surface it stands on: 0.8 standing, 1.5 reared.</summary>
        public float Height { get { return _height; } }

        /// <summary>Height of the body's shell top above the surface — the number DESIGN §5.1 quotes.</summary>
        public float StandingHeight { get { return _height + Profile.coreSize * 0.5f; } }

        public float Raise { get { return _raise; } }
        public int AlertLevel { get { return _alert; } }
        public bool IsTransitioning { get { return _transitioning; } }
        public int StepCount { get { return _stepCount; } }
        public int MaxSimultaneousSteps { get { return _maxSimultaneousSteps; } }
        public int PlantedCount
        {
            get
            {
                int planted = 0;
                for (int i = 0; i < _legs.Length; i++)
                    if (!_legs[i].Stepping && !_legs[i].Lifted) planted++;
                return planted;
            }
        }

        public PursuerLeg[] Legs { get { return _legs; } }
        public PursueStrikeDebug Strike
        {
            get { return new PursueStrikeDebug(_strikePhase, _strikeLimb, _strikeProgress); }
        }

        /// <summary>Read-only snapshot of the strike animation, for probes and the debug HUD.</summary>
        public struct PursueStrikeDebug
        {
            public readonly StrikePhase Phase;
            public readonly int Limb;
            public readonly float Progress;

            public PursueStrikeDebug(StrikePhase phase, int limb, float progress)
            {
                Phase = phase;
                Limb = limb;
                Progress = progress;
            }
        }

        private void Awake()
        {
            PursuerProfile p = Profile;
            Health = p.maxHealth;
            _heightFloor = p.standHeight * 0.9f;
            BuildRig();
            AttachToNearestSurface();
        }

        // ---------------------------------------------------------------- rig

        private void BuildRig()
        {
            Material shell = MakeMaterial("Pursuer Shell", new Color(0.32f, 0.34f, 0.38f), 0f);
            Material limb = MakeMaterial("Pursuer Limb", new Color(0.24f, 0.26f, 0.3f), 0f);
            Material claw = MakeMaterial("Pursuer Claw", new Color(0.55f, 0.18f, 0.16f), 0f);
            Material eyeMaterial = MakeMaterial("Pursuer Core Eye", Profile.idleGlow, 2.4f);

            GameObject core = GameObject.CreatePrimitive(PrimitiveType.Cube);
            core.name = "Core";
            core.transform.SetParent(transform, false);
            core.transform.localScale = Vector3.one * Profile.coreSize;
            core.GetComponent<Renderer>().sharedMaterial = shell;
            DestroyCollider(core);

            GameObject eyeObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            eyeObject.name = "Core Eye";
            eyeObject.transform.SetParent(transform, false);
            eyeObject.transform.localPosition = new Vector3(0f, 0f, Profile.coreSize * 0.55f);
            eyeObject.transform.localScale = Vector3.one * (Profile.coreSize * 0.42f);
            _eyeRenderer = eyeObject.GetComponent<Renderer>();
            _eyeRenderer.sharedMaterial = eyeMaterial;
            DestroyCollider(eyeObject);
            _eye = eyeObject.transform;

            GameObject lightObject = new GameObject("Core Light");
            lightObject.transform.SetParent(transform, false);
            _coreLight = lightObject.AddComponent<Light>();
            _coreLight.type = LightType.Point;
            _coreLight.range = 7f;
            _coreLight.intensity = Profile.idleLightIntensity;
            _coreLight.color = Profile.idleGlow;
            _coreLight.shadows = LightShadows.None;

            _hitVolume = gameObject.AddComponent<SphereCollider>();
            _hitVolume.radius = 0.45f;
            _hitVolume.isTrigger = false;

            _legs = new PursuerLeg[Profile.legCount];
            for (int i = 0; i < Profile.legCount; i++)
            {
                float angle = (Mathf.PI * 2f) * i / Profile.legCount;
                Vector3 hipLocal = new Vector3(Mathf.Cos(angle) * Profile.hipRadius, 0f, Mathf.Sin(angle) * Profile.hipRadius);
                bool armed = i % 2 == 0; // three of five, spread around the body: there is no safe side

                Transform thigh = Segment("Leg " + i + " Thigh", limb, Profile.legThickness);
                Transform shin = Segment("Leg " + i + " Shin", limb, Profile.legThickness * 0.85f);
                Transform clawSegment = Segment("Leg " + i + " Claw", armed ? claw : limb, Profile.legThickness * 1.15f);
                Transform knee = Marker("Leg " + i + " Knee", 0.045f, limb);
                Transform foot = Marker("Leg " + i + " Foot", 0.06f, armed ? claw : limb);

                _legs[i] = new PursuerLeg(i, angle, hipLocal, armed, thigh, shin, clawSegment, knee, foot);
            }

            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        private Transform Segment(string name, Material material, float thickness)
        {
            GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
            segment.name = name;
            segment.transform.SetParent(transform, false);
            segment.transform.localScale = new Vector3(thickness, 0.4f, thickness);
            segment.GetComponent<Renderer>().sharedMaterial = material;
            DestroyCollider(segment);
            return segment.transform;
        }

        private Transform Marker(string name, float size, Material material)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = name;
            marker.transform.SetParent(transform, false);
            marker.transform.localScale = Vector3.one * size;
            marker.GetComponent<Renderer>().sharedMaterial = material;
            DestroyCollider(marker);
            return marker.transform;
        }

        private static void DestroyCollider(GameObject target)
        {
            Collider collider = target.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        private static Material MakeMaterial(string name, Color color, float emission)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.name = name;
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (emission > 0f && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * emission);
            }
            return material;
        }

        private void AttachToNearestSurface()
        {
            if (surfaceSet == null)
            {
                Debug.LogError("[PursuerBody] " + name + " has no WalkableSurfaceSet — it cannot stand anywhere.");
                enabled = false;
                return;
            }

            _surface = surfaceSet.Closest(transform.position);
            if (_surface == null)
            {
                Debug.LogError("[PursuerBody] " + name + " found no authored surface to stand on.");
                enabled = false;
                return;
            }

            _up = _surface.Normal;
            _center = _surface.ClosestPoint(transform.position) + _up * Profile.standHeight;
            _height = Profile.standHeight;
            _forward = Vector3.ProjectOnPlane(_surface.TangentA, _up).normalized;
            _coreRotation = Quaternion.LookRotation(_forward, _up);
            transform.SetPositionAndRotation(_center, _coreRotation);

            for (int i = 0; i < _legs.Length; i++)
            {
                _legs[i].FootTarget = RestPosition(_legs[i]);
                _legs[i].StepDuration = Profile.stepDuration;
                _legs[i].StepLift = Profile.stepLift;
                _legs[i].CooldownLeft = 0f;
            }

            if (logEvents) Debug.Log("[PursuerBody] standing on '" + _surface.Label + "' at " + _center);
        }

        // ---------------------------------------------------------------- loop

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            if (!IsAlive)
            {
                TickDeath(dt);
                return;
            }

            _pulse = Mathf.Max(0f, _pulse - dt * 2.5f);
            if (_staggerLeft > 0f) _staggerLeft -= dt;

            if (_transitioning)
            {
                TickTransition(dt);
            }
            else
            {
                TickStance(dt);
                TickGait(dt);
                TickStrikeLimb(dt);
            }

            SolveLegs();
            TickTelegraph(dt);
        }

        private void TickStance(float dt)
        {
            _raise = Mathf.MoveTowards(_raise, _raiseTarget, dt * 2.4f);

            Vector3 planeCenter = _center - _up * _height;
            float desiredHeight = Mathf.Lerp(Profile.standHeight, Profile.rearHeight, _raise);

            // The legs cap the **rear** — that is what "the legs drive the body" was always about. Walking does not
            // cap the height: a lagging foot is pulled in instead (FitFeetToReach), because a body that crawls while
            // walking is a bug, not a stance. (her eyes, 2026-11-18)
            if (_raise > 0.02f) desiredHeight = Mathf.Min(desiredHeight, ReachCeiling(planeCenter));
            desiredHeight = Mathf.Max(desiredHeight, _heightFloor);

            FitFeetToReach(planeCenter, desiredHeight);
            _height = Mathf.Lerp(_height, desiredHeight, 1f - Mathf.Exp(-dt * Profile.stanceSmoothing));

            if (_travel.sqrMagnitude > 0.0001f)
            {
                float speed = Profile.moveSpeed * _speedScale * (_staggerLeft > 0f ? 0.35f : 1f);
                planeCenter = _surface.ClosestPoint(planeCenter + _travel * (speed * dt));
            }

            _center = planeCenter + _up * _height;

            Vector3 faceTo = _faceTarget;
            Vector3 flatFace = Vector3.ProjectOnPlane(faceTo - _center, _up);
            if (flatFace.sqrMagnitude > 0.0025f)
            {
                _forward = Vector3.Slerp(_forward, flatFace.normalized, 1f - Mathf.Exp(-dt * Profile.turnRate)).normalized;
            }

            Quaternion target = Quaternion.LookRotation(_forward, _up);
            _coreRotation = Quaternion.Slerp(_coreRotation, target, 1f - Mathf.Exp(-dt * 9f));
            transform.SetPositionAndRotation(_center, _coreRotation);
        }

        /// <summary>
        /// The highest core the planted feet can hold — used for the rear-up only. This is the legs refusing to lift
        /// the body past their reach, which is the design's own rule.
        /// </summary>
        private float ReachCeiling(Vector3 planeCenter)
        {
            float reach = Profile.Reach * 0.985f;
            float allowed = Profile.rearHeight;

            for (int pass = 0; pass < 3; pass++)
            {
                Vector3 candidate = planeCenter + _up * allowed;
                for (int i = 0; i < _legs.Length; i++)
                {
                    PursuerLeg leg = _legs[i];
                    if (!leg.Planted) continue;

                    Vector3 horizontal = Vector3.ProjectOnPlane(leg.FootTarget - candidate, _up);
                    float horizontalDistance = horizontal.magnitude;
                    if (horizontalDistance >= reach) continue;

                    float maxVertical = Mathf.Sqrt(Mathf.Max(0.01f, reach * reach - horizontalDistance * horizontalDistance));
                    allowed = Mathf.Min(allowed, maxVertical - leg.HipLocal.y);
                }
            }

            return Mathf.Max(_heightFloor, allowed);
        }

        /// <summary>
        /// A planted foot that could not reach its hip at this height is pulled toward the body until it can. The
        /// alternative — lowering the whole body to meet it — is what made the walk read as a crawl.
        /// </summary>
        private void FitFeetToReach(Vector3 planeCenter, float height)
        {
            float reach = Profile.Reach * 0.985f;
            Quaternion rotation = Quaternion.LookRotation(_forward, _up);
            Vector3 candidate = planeCenter + _up * height;

            for (int i = 0; i < _legs.Length; i++)
            {
                PursuerLeg leg = _legs[i];
                if (leg.Stepping || leg.Lifted) continue;

                Vector3 hip = candidate + rotation * leg.HipLocal;
                if ((leg.FootTarget - hip).magnitude <= reach) continue;

                Vector3 horizontal = Vector3.ProjectOnPlane(leg.FootTarget - hip, _up);
                float vertical = height - leg.HipLocal.y;
                float allowedHorizontal = Mathf.Sqrt(Mathf.Max(0.01f, reach * reach - vertical * vertical));
                if (horizontal.magnitude <= allowedHorizontal) continue;

                Vector3 pulled = hip - _up * vertical + horizontal.normalized * allowedHorizontal;
                leg.FootTarget = _surface.ClosestPoint(pulled);
            }
        }

        private void TickGait(float dt)
        {
            _stepsInFlight = 0;
            for (int i = 0; i < _legs.Length; i++)
            {
                PursuerLeg leg = _legs[i];
                if (leg.CooldownLeft > 0f) leg.CooldownLeft -= dt;
                if (leg.Stepping)
                {
                    TickStep(leg, dt);
                    _stepsInFlight++;
                }
                else
                {
                    leg.RestError = Vector3.Distance(leg.FootTarget, RestPosition(leg));
                }
            }

            if (_stepsInFlight > _maxSimultaneousSteps) _maxSimultaneousSteps = _stepsInFlight;

            // While a limb is folded back or sweeping it is off the surface, so no other foot leaves the ground:
            // the strike stance is one limb up on a settled four, never a limb up on a walking body.
            if (_strikePhase != StrikePhase.None) return;

            // One leg at a time: four stay planted (DESIGN §5.1). A stepping limb is re-seated off the one whose
            // rest target has drifted furthest, which is what makes the gait follow travel instead of a clock.
            if (_stepsInFlight > 0) return;
            if (_strikePhase == StrikePhase.WindUp || _strikePhase == StrikePhase.Swing) return;

            PursuerLeg next = null;
            float worst = Profile.stepStride;
            for (int i = 0; i < _legs.Length; i++)
            {
                PursuerLeg leg = _legs[i];
                if (leg.CooldownLeft > 0f || leg.RestError <= worst) continue;
                if (leg.Lifted) continue;
                worst = leg.RestError;
                next = leg;
            }

            if (next != null) BeginStep(next, RestPosition(next));
        }

        private void BeginStep(PursuerLeg leg, Vector3 target)
        {
            leg.Stepping = true;
            leg.Lifted = true;
            leg.StepFrom = leg.FootTarget;
            leg.StepTo = target;
            leg.StepTimer = 0f;
            leg.StepDuration = Profile.stepDuration;
            leg.StepLift = Profile.stepLift;
            _stepCount++;
        }

        private void TickStep(PursuerLeg leg, float dt)
        {
            leg.StepTimer += dt;
            float t = Mathf.Clamp01(leg.StepTimer / Mathf.Max(0.02f, leg.StepDuration));
            Vector3 flat = Vector3.Lerp(leg.StepFrom, leg.StepTo, Mathf.SmoothStep(0f, 1f, t));
            leg.FootTarget = flat + _up * (Mathf.Sin(t * Mathf.PI) * leg.StepLift);

            if (t < 1f) return;
            leg.Stepping = false;
            leg.Lifted = false;
            leg.FootTarget = leg.StepTo;
            leg.CooldownLeft = Profile.stepCooldown;
        }

        private Vector3 RestPosition(PursuerLeg leg)
        {
            if (_surface == null) return _center;

            float radius = Mathf.Lerp(Profile.footCircleRadius, Profile.rearFootCircleRadius, _raise);
            Vector3 planeCenter = _center - _up * _height;
            Vector3 radial = Vector3.ProjectOnPlane(_coreRotation * new Vector3(Mathf.Cos(leg.Angle), 0f, Mathf.Sin(leg.Angle)), _up);
            if (radial.sqrMagnitude < 1e-4f) radial = Vector3.ProjectOnPlane(_forward, _up);
            radial = radial.normalized;

            return _surface.ClosestPoint(planeCenter + radial * radius);
        }

        private void SolveLegs()
        {
            for (int i = 0; i < _legs.Length; i++)
            {
                PursuerLeg leg = _legs[i];
                Vector3 hip = _center + _coreRotation * leg.HipLocal;
                Vector3 outward = Vector3.ProjectOnPlane(leg.FootTarget - _center, _up);
                if (outward.sqrMagnitude < 1e-4f) outward = Vector3.ProjectOnPlane(_forward, _up);
                leg.Solve(hip, leg.FootTarget, _up, outward.normalized, Profile.thighLength, Profile.shinLength, Profile.clawLength, Profile.legThickness);
            }
        }

        // ---------------------------------------------------------------- strike animation

        /// <summary>
        /// Drives the striking limb from the attack strategy's phase. The body owns the motion; the strategy owns
        /// the numbers and the hit test.
        /// </summary>
        public void SetStrike(StrikePhase phase, int limbIndex, float progress)
        {
            if (limbIndex < 0 || limbIndex >= _legs.Length) limbIndex = 0;

            if (phase == StrikePhase.WindUp) _raiseTarget = 1f;
            else if (phase == StrikePhase.Recover) _raiseTarget = 0f;

            _strikePhase = phase;
            _strikeLimb = limbIndex;
            _strikeProgress = Mathf.Clamp01(progress);
        }

        public void ClearStrike()
        {
            if (_strikePhase != StrikePhase.None)
            {
                PursuerLeg leg = _strikeLimb >= 0 && _strikeLimb < _legs.Length ? _legs[_strikeLimb] : null;
                if (leg != null) leg.Lifted = false;
            }
            _strikePhase = StrikePhase.None;
            _strikeLimb = -1;
            _raiseTarget = 0f;
        }

        private void TickStrikeLimb(float dt)
        {
            if (_strikePhase == StrikePhase.None || _strikeLimb < 0) return;

            PursuerLeg leg = _legs[_strikeLimb];
            Vector3 planeCenter = _center - _up * _height;
            Vector3 radial = Vector3.ProjectOnPlane(_coreRotation * new Vector3(Mathf.Cos(leg.Angle), 0f, Mathf.Sin(leg.Angle)), _up);
            if (radial.sqrMagnitude < 1e-4f) radial = Vector3.ProjectOnPlane(_forward, _up);
            radial = radial.normalized;
            Vector3 side = Vector3.Cross(_up, radial).normalized;

            if (_strikePhase == StrikePhase.WindUp)
            {
                // The limb folds back and up while the core rears: the second layer of the telegraph.
                Vector3 folded = planeCenter + radial * 0.26f + _up * (_height * 0.8f);
                leg.FootTarget = Vector3.Lerp(leg.FootTarget, folded, 1f - Mathf.Exp(-dt * 14f));
                leg.Lifted = true;
            }
            else if (_strikePhase == StrikePhase.Swing)
            {
                float angle = Mathf.Lerp(-78f, 78f, _strikeProgress) * Mathf.Deg2Rad;
                Vector3 sweep = radial * Mathf.Cos(angle) + side * Mathf.Sin(angle);
                Vector3 target = planeCenter + sweep * 1.15f + _up * (_height * 0.32f);
                leg.FootTarget = Vector3.Lerp(leg.FootTarget, target, 1f - Mathf.Exp(-dt * 30f));
                leg.Lifted = true;
            }
            else
            {
                // Recover: an evaded slash carries on into nothing before the limb returns to its rest.
                leg.Lifted = _strikeProgress < 0.7f;
                leg.FootTarget = Vector3.Lerp(leg.FootTarget, RestPosition(leg), 1f - Mathf.Exp(-dt * 9f));
            }
        }

        // ---------------------------------------------------------------- travel between surfaces

        /// <summary>
        /// Walks the body onto another authored surface (floor → wall → ceiling). Refuses surfaces that are not
        /// reachable by an adjacency chain, because the body goes only where its feet can hold.
        /// </summary>
        public bool BeginTravel(WalkableSurface target)
        {
            if (target == null || target == _surface || _transitioning || !IsAlive) return false;
            if (surfaceSet == null || !surfaceSet.IsReachable(_surface, target, 3))
            {
                if (logEvents) Debug.LogWarning("[PursuerBody] travel refused: '" + (target != null ? target.Label : "null") +
                                                 "' is not reachable from '" + (_surface != null ? _surface.Label : "none") + "'");
                return false;
            }

            _transitioning = true;
            _transitionT = 0f;
            _transitionTo = target;
            _transitionStartCenter = _center;
            _transitionEndCenter = target.ClosestPoint(_center) + target.Normal * Profile.standHeight;
            _transitionStartUp = _up;
            _transitionEndForward = Vector3.ProjectOnPlane(_forward, target.Normal);
            if (_transitionEndForward.sqrMagnitude < 0.01f)
                _transitionEndForward = Vector3.ProjectOnPlane(target.TangentA, target.Normal);
            _transitionEndForward = _transitionEndForward.normalized;

            Quaternion endRotation = Quaternion.LookRotation(_transitionEndForward, target.Normal);
            Vector3 endPlane = _transitionEndCenter - target.Normal * Profile.standHeight;

            if (_transitionStartFeet.Length != _legs.Length)
            {
                _transitionStartFeet = new Vector3[_legs.Length];
                _transitionEndFeet = new Vector3[_legs.Length];
            }

            for (int i = 0; i < _legs.Length; i++)
            {
                PursuerLeg leg = _legs[i];
                _transitionStartFeet[i] = leg.FootTarget;

                Vector3 radial = Vector3.ProjectOnPlane(endRotation * new Vector3(Mathf.Cos(leg.Angle), 0f, Mathf.Sin(leg.Angle)), target.Normal);
                if (radial.sqrMagnitude < 1e-4f) radial = _transitionEndForward;
                _transitionEndFeet[i] = target.ClosestPoint(endPlane + radial.normalized * Profile.footCircleRadius);

                leg.Stepping = false;
                leg.Lifted = false;
            }

            _raiseTarget = 0f;
            _strikePhase = StrikePhase.None;
            _strikeLimb = -1;
            _travel = Vector3.zero;
            _speedScale = 0f;

            if (logEvents) Debug.Log("[PursuerBody] travelling '" + _surface.Label + "' → '" + target.Label + "'");
            return true;
        }

        private void TickTransition(float dt)
        {
            _transitionT += dt / Mathf.Max(0.05f, Profile.travelDuration);
            float t = Mathf.Clamp01(_transitionT);
            float smooth = Mathf.SmoothStep(0f, 1f, t);

            Vector3 mid = (_transitionStartCenter + _transitionEndCenter) * 0.5f + _transitionStartUp * Profile.travelArcHeight;
            Vector3 a = Vector3.Lerp(_transitionStartCenter, mid, smooth);
            Vector3 b = Vector3.Lerp(mid, _transitionEndCenter, smooth);
            _center = Vector3.Lerp(a, b, smooth);

            _up = Vector3.Slerp(_transitionStartUp, _transitionTo.Normal, smooth).normalized;
            _height = Profile.standHeight;

            Quaternion startRotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(_forward, _transitionStartUp).normalized, _transitionStartUp);
            Quaternion endRotation = Quaternion.LookRotation(_transitionEndForward, _transitionTo.Normal);
            _coreRotation = Quaternion.Slerp(startRotation, endRotation, smooth);
            transform.SetPositionAndRotation(_center, _coreRotation);

            for (int i = 0; i < _legs.Length; i++)
            {
                PursuerLeg leg = _legs[i];
                float legT = Mathf.Clamp01((t - i * 0.05f) / 0.55f);
                float eased = Mathf.SmoothStep(0f, 1f, legT);
                leg.FootTarget = Vector3.Lerp(_transitionStartFeet[i], _transitionEndFeet[i], eased)
                                 + _up * (Mathf.Sin(legT * Mathf.PI) * 0.22f);
                leg.Lifted = legT > 0.02f && legT < 0.98f;
            }

            if (t < 1f) return;

            _surface = _transitionTo;
            _up = _surface.Normal;
            _height = Profile.standHeight;
            _center = _transitionEndCenter;
            _forward = _transitionEndForward;
            _coreRotation = Quaternion.LookRotation(_forward, _up);
            transform.SetPositionAndRotation(_center, _coreRotation);

            for (int i = 0; i < _legs.Length; i++)
            {
                _legs[i].FootTarget = _transitionEndFeet[i];
                _legs[i].Lifted = false;
                _legs[i].CooldownLeft = Profile.stepCooldown;
            }

            _transitioning = false;
            _pulse = 1f;

            if (logEvents) Debug.Log("[PursuerBody] arrived on '" + _surface.Label + "' — feet announce the arrival");
            if (SurfaceArrived != null) SurfaceArrived(_surface);
        }

        // ---------------------------------------------------------------- telegraph

        private void TickTelegraph(float dt)
        {
            Color target = _alert >= 2 ? Profile.commitGlow : (_alert >= 1 ? Profile.alertGlow : Profile.idleGlow);
            _glow = Color.Lerp(_glow, target, 1f - Mathf.Exp(-dt * 11f));

            if (_coreLight != null)
            {
                _coreLight.color = _glow;
                float baseIntensity = _alert >= 2 ? Profile.commitLightIntensity : (_alert >= 1 ? Profile.alertLightIntensity : Profile.idleLightIntensity);
                _coreLight.intensity = baseIntensity * (1f + _pulse * 1.6f);
            }

            if (_eyeRenderer == null) return;
            if (_block == null) _block = new MaterialPropertyBlock();
            _eyeRenderer.GetPropertyBlock(_block);
            _block.SetColor("_BaseColor", _glow);
            _block.SetColor("_Color", _glow);
            _block.SetColor("_EmissionColor", _glow * (2.4f + _pulse * 4f));
            _eyeRenderer.SetPropertyBlock(_block);
        }

        // ---------------------------------------------------------------- controls

        /// <summary>Walks toward a world point, staying on the surface it currently holds.</summary>
        public void MoveTowards(Vector3 worldPoint, float speedScale)
        {
            Vector3 flat = Vector3.ProjectOnPlane(worldPoint - _center, _up);
            _travel = flat.sqrMagnitude > 0.01f ? flat.normalized : Vector3.zero;
            _speedScale = Mathf.Clamp01(speedScale);
            _faceTarget = worldPoint;
        }

        public void StopMoving()
        {
            _travel = Vector3.zero;
            _speedScale = 0f;
        }

        /// <summary>Faces a world point without travelling (the strike telegraph turns the core light onto her).</summary>
        public void FaceTowards(Vector3 worldPoint)
        {
            _faceTarget = worldPoint;
        }

        /// <summary>0 idle, 1 has noticed her, 2 has committed. Three layers of telegraph, one owner.</summary>
        public void SetAlert(int level)
        {
            _alert = Mathf.Clamp(level, 0, 2);
        }

        public void SetRaise(float raise)
        {
            _raiseTarget = Mathf.Clamp01(raise);
        }

        public float DistanceTo(Vector3 worldPoint)
        {
            return Vector3.Distance(_center, worldPoint);
        }

        /// <summary>Every foot within <paramref name="tolerance"/> of the current surface — the stance invariant.</summary>
        public bool FeetOnSurface(float tolerance)
        {
            if (_surface == null) return false;
            for (int i = 0; i < _legs.Length; i++)
                if (_surface.DistanceTo(_legs[i].FootTarget) > tolerance) return false;
            return true;
        }

        // ---------------------------------------------------------------- damage

        public bool TakeDamage(float amount, out bool wasFinal)
        {
            wasFinal = false;
            if (!IsAlive || amount <= 0f) return IsAlive;

            Health -= amount;
            _staggerLeft = Profile.staggerSeconds;
            _pulse = 1f;

            if (Health > 0f)
            {
                if (logEvents) Debug.Log("[PursuerBody] took " + amount + " → " + Health);
                return true;
            }

            wasFinal = true;
            Health = 0f;
            IsAlive = false;
            _deadTimer = 0f;
            _strikePhase = StrikePhase.None;
            _strikeLimb = -1;
            _raiseTarget = 0f;
            _travel = Vector3.zero;
            _speedScale = 0f;
            if (_hitVolume != null) _hitVolume.enabled = false;
            Debug.Log("[PursuerBody] " + name + " destroyed");
            return false;
        }

        /// <summary>The console's answer: the body drops where it stands, without a killing blow.</summary>
        public void Shutdown()
        {
            if (!IsAlive) return;
            Health = 0f;
            IsAlive = false;
            _deadTimer = 0f;
            _strikePhase = StrikePhase.None;
            _strikeLimb = -1;
            _raiseTarget = 0f;
            _travel = Vector3.zero;
            _speedScale = 0f;
            if (_hitVolume != null) _hitVolume.enabled = false;
            Debug.Log("[PursuerBody] " + name + " shut down by the link");
        }

        private void TickDeath(float dt)
        {
            _deadTimer += dt;

            Vector3 planeCenter = _surface != null ? _center - _up * _height : _center;
            _height = Mathf.Lerp(_height, 0.18f, 1f - Mathf.Exp(-dt * 6f));
            _center = planeCenter + _up * _height;
            _raise = Mathf.Lerp(_raise, 0f, 1f - Mathf.Exp(-dt * 6f));
            transform.SetPositionAndRotation(_center, _coreRotation);

            for (int i = 0; i < _legs.Length; i++)
            {
                PursuerLeg leg = _legs[i];
                Vector3 collapsed = planeCenter + Vector3.ProjectOnPlane(
                    _coreRotation * new Vector3(Mathf.Cos(leg.Angle), 0f, Mathf.Sin(leg.Angle)), _up).normalized * 0.35f;
                leg.FootTarget = Vector3.Lerp(leg.FootTarget, collapsed, 1f - Mathf.Exp(-dt * 4f));
                leg.Lifted = false;
                leg.Stepping = false;
            }

            _glow = Color.Lerp(_glow, new Color(0.15f, 0.15f, 0.17f), 1f - Mathf.Exp(-dt * 3f));
            if (_coreLight != null)
            {
                _coreLight.color = _glow;
                _coreLight.intensity = Mathf.Lerp(_coreLight.intensity, 0f, 1f - Mathf.Exp(-dt * 3f));
            }

            SolveLegs();
        }
    }
}
