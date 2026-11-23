#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ActionAdventure.EditorTools
{
    /// <summary>
    /// T1 look harness for the tower's first pocket.
    ///
    /// Builds ONE terrace pocket (deck, walls, ceiling, parapet, portal) three times over three
    /// surface treatments, each carrying the two identity rules from DESIGN.md section 11:
    ///   rule 1 - unreadable infrastructure: energy poles, tangled cables, hanging attachments,
    ///            conduit and junction boxes, all of it out of the walking line;
    ///   rule 2 - the structure is the interface: an emissive strip along the base of every wall,
    ///            three streaks along the wall's length, and red pulse lights for the hunted state.
    ///
    /// Renders four captures per variant (first person calm / hunted, wide calm / hunted) into
    /// Assets/Screenshots/look/ and writes a summary to Logs/tower-look-probe.json.
    /// Nothing here is gameplay code: this is a look harness, regenerable, its own scene.
    /// </summary>
    public static class TowerLookProbe
    {
        const string ScenePath = "Assets/_Project/Scenes/00_TowerLookTest.unity";
        const string ShotDir   = "Assets/Screenshots/look";
        const int W = 1600;
        const int H = 900;

        // Pocket dimensions (metres). Deck walking surface sits at bandTop.
        const float BandTop   = 4.0f;
        const float DeckDepth = 11.0f;
        const float DeckWidth = 14.0f;
        const float WallTop   = 10.0f;

        static int _objects;
        static readonly List<string> _shots = new List<string>();

        [MenuItem("Action Adventure/Tower Look/Build + Render (T1)")]
        public static void Run()
        {
            var active = EditorSceneManager.GetActiveScene();
            if (active.isDirty)
            {
                Debug.LogError("[LookProbe] active scene is dirty (" + active.path + ") - refusing to discard it.");
                return;
            }
            if (Application.isPlaying)
            {
                Debug.LogError("[LookProbe] stop play mode first.");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            _objects = 0;
            _shots.Clear();
            Directory.CreateDirectory(ShotDir);

            RenderSettings.ambientMode  = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.085f, 0.095f, 0.115f);
            RenderSettings.fog          = true;
            RenderSettings.fogMode      = FogMode.ExponentialSquared;
            RenderSettings.fogDensity   = 0.012f;
            RenderSettings.fogColor     = new Color(0.030f, 0.034f, 0.045f);
            RenderSettings.skybox       = null;

            var cam = BuildCamera();
            BuildPostVolume();

            var islands = new List<Island>();
            islands.Add(BuildIsland("A_structural_mass",    0f,    SurfaceKind.StructuralMass));
            islands.Add(BuildIsland("B_maintained_machine", 60f,   SurfaceKind.MaintainedMachine));
            islands.Add(BuildIsland("C_bone_casing",        120f,  SurfaceKind.BoneCasing));

            foreach (var island in islands)
            {
                SetAlert(island, 0.0f);
                Capture(cam, FirstPerson(island), island.Name + "_fp_calm");
                Capture(cam, Wide(island),        island.Name + "_wide_calm");
                SetAlert(island, 1.0f);
                Capture(cam, FirstPerson(island), island.Name + "_fp_hunted");
                Capture(cam, Wide(island),        island.Name + "_wide_hunted");
            }

            SetAlert(islands[0], 0.0f); // leave the scene calm
            AssetDatabase.SaveAssets();
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError("[LookProbe] scene save failed: " + ScenePath);
            }
            AssetDatabase.Refresh();
            WriteSummary();
            Debug.Log("[LookProbe] done: " + _objects + " objects, " + _shots.Count + " captures in " + ShotDir);
        }

        // ---------------------------------------------------------------- scene furniture

        static Camera BuildCamera()
        {
            var go = new GameObject("Look Camera");
            var cam = go.AddComponent<Camera>();
            cam.clearFlags      = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.012f, 0.014f, 0.020f);
            cam.fieldOfView     = 62f;
            cam.nearClipPlane   = 0.05f;
            cam.farClipPlane    = 400f;
            cam.allowHDR        = true;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            go.AddComponent<AudioListener>();
            return cam;
        }

        static void BuildPostVolume()
        {
            var go = new GameObject("Post Volume");
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "Tower Look Profile";

            var tonemap = profile.Add<Tonemapping>(true);
            tonemap.mode.Override(TonemappingMode.Neutral);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.15f);
            bloom.intensity.Override(0.7f);
            bloom.scatter.Override(0.72f);
            bloom.tint.Override(new Color(1f, 0.86f, 0.86f));

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.32f);
            vignette.smoothness.Override(0.45f);

            var color = profile.Add<ColorAdjustments>(true);
            color.contrast.Override(12f);
            color.saturation.Override(-6f);
            color.postExposure.Override(0.55f);

            volume.profile = profile;
        }

        // ---------------------------------------------------------------- the pocket

        enum SurfaceKind { StructuralMass, MaintainedMachine, BoneCasing }

        class Island
        {
            public string Name;
            public Transform Root;
            public Material AlertStrip;    // rule 2: base of every wall
            public Material AlertStreak;   // rule 2: three streaks
            public Material AlertPulse;    // rule 2: hanging pulse markers
            public List<Light> AlertLights = new List<Light>();
            public float BaseY;
        }

        static Island BuildIsland(string name, float ox, SurfaceKind kind)
        {
            var root = new GameObject(name).transform;
            root.position = new Vector3(ox, 0f, 0f);

            var island = new Island();
            island.Name = name;
            island.Root = root;
            island.BaseY = BandTop;

            // ---- surface palette
            Material body, trim, dark, metal, hazard, worklight;
            Palette(kind, out body, out trim, out dark, out metal, out hazard, out worklight);

            island.AlertStrip  = Emissive("AlertStrip_"  + name, new Color(1f, 0.13f, 0.09f));
            island.AlertStreak = Emissive("AlertStreak_" + name, new Color(1f, 0.18f, 0.12f));
            island.AlertPulse  = Emissive("AlertPulse_"  + name, new Color(1f, 0.22f, 0.16f));

            // ---- structure
            Box(root, "Deck",   new Vector3(0f, BandTop - 0.4f, 0.5f),                 new Vector3(DeckWidth, 0.8f, DeckDepth), body);
            Box(root, "Wall_Back", new Vector3(0f, (BandTop + WallTop) * 0.5f, 6.4f),  new Vector3(DeckWidth, WallTop - BandTop, 0.8f), body);
            Box(root, "Wall_Left", new Vector3(-7.4f, (BandTop + WallTop) * 0.5f, 0.5f), new Vector3(0.8f, WallTop - BandTop, DeckDepth), body);
            Box(root, "Ceiling", new Vector3(0f, WallTop + 0.3f, 0.5f),                new Vector3(DeckWidth, 0.6f, DeckDepth), body);
            Box(root, "Deck_Skirt", new Vector3(0f, BandTop - 1.4f, 0.5f),             new Vector3(DeckWidth, 2.0f, DeckDepth + 0.4f), trim);

            // parapet on the open edge - the human-scale witness and the fall line
            Box(root, "Parapet", new Vector3(7.0f, BandTop + 0.52f, 0.5f), new Vector3(0.3f, 1.05f, DeckDepth), trim);
            for (int i = 0; i < 6; i++)
            {
                float z = -4.6f + i * 2.0f;
                Box(root, "Parapet_Post_" + i, new Vector3(7.0f, BandTop + 0.52f, z), new Vector3(0.42f, 1.15f, 0.16f), metal);
            }

            // portal: a recessed dark opening with a frame, reading as a way on
            Box(root, "Portal_Recess", new Vector3(2.2f, BandTop + 1.3f, 5.98f), new Vector3(1.7f, 2.6f, 0.12f), dark);
            Box(root, "Portal_Jamb_L", new Vector3(1.25f, BandTop + 1.35f, 5.86f), new Vector3(0.28f, 2.9f, 0.4f), metal);
            Box(root, "Portal_Jamb_R", new Vector3(3.15f, BandTop + 1.35f, 5.86f), new Vector3(0.28f, 2.9f, 0.4f), metal);
            Box(root, "Portal_Lintel", new Vector3(2.2f, BandTop + 2.72f, 5.86f), new Vector3(2.2f, 0.32f, 0.4f), metal);

            // ---- rule 2: the alert layer
            // base strip: runs along the bottom edge of every wall
            Box(root, "AlertStrip_Back",  new Vector3(0f, BandTop + 0.05f, 5.97f), new Vector3(DeckWidth, 0.07f, 0.05f), island.AlertStrip);
            Box(root, "AlertStrip_Left",  new Vector3(-6.97f, BandTop + 0.05f, 0.5f), new Vector3(0.05f, 0.07f, DeckDepth), island.AlertStrip);
            Box(root, "AlertStrip_Right", new Vector3(7.16f, BandTop + 0.05f, 0.5f), new Vector3(0.05f, 0.07f, DeckDepth), island.AlertStrip);

            // three streaks, running the wall's length
            for (int i = 0; i < 3; i++)
            {
                float y = BandTop + 1.9f + i * 1.35f;
                Box(root, "AlertStreak_" + i, new Vector3(0f, y, 5.96f), new Vector3(DeckWidth, 0.055f, 0.045f), island.AlertStreak);
            }

            // pulse lights: the structure's own red, low and wide
            for (int i = 0; i < 4; i++)
            {
                var go = new GameObject("AlertLight_" + i);
                go.transform.SetParent(root, false);
                go.transform.localPosition = new Vector3(-6.0f + i * 4.0f, BandTop + 1.1f, 5.4f);
                var light = go.AddComponent<Light>();
                light.type      = LightType.Point;
                light.color     = new Color(1f, 0.12f, 0.08f);
                light.range     = 11f;
                light.intensity = 0.4f;
                light.shadows   = LightShadows.None;
                island.AlertLights.Add(light);
            }

            // ---- ambient lighting per surface treatment
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.transform.SetParent(root, false);
            sun.type      = LightType.Directional;
            sun.color     = kind == SurfaceKind.BoneCasing ? new Color(0.62f, 0.66f, 0.72f) : new Color(0.55f, 0.62f, 0.78f);
            sun.intensity = kind == SurfaceKind.BoneCasing ? 1.65f : 1.25f;
            sun.transform.rotation = Quaternion.Euler(28f, -34f, 0f);
            sun.shadows = LightShadows.Soft;

            var bounce = new GameObject("Bounce").AddComponent<Light>();
            bounce.transform.SetParent(root, false);
            bounce.type      = LightType.Directional;
            bounce.color     = kind == SurfaceKind.BoneCasing ? new Color(0.86f, 0.78f, 0.66f) : new Color(0.62f, 0.70f, 0.86f);
            bounce.intensity = 0.45f;
            bounce.transform.rotation = Quaternion.Euler(-14f, 148f, 0f);
            bounce.shadows   = LightShadows.None;

            var fill = new GameObject("Fill_Work").AddComponent<Light>();
            fill.transform.SetParent(root, false);
            fill.transform.localPosition = new Vector3(0f, BandTop + 4.2f, 1.0f);
            fill.type      = LightType.Point;
            fill.color     = kind == SurfaceKind.MaintainedMachine ? new Color(0.45f, 0.85f, 0.95f) : new Color(0.95f, 0.90f, 0.78f);
            fill.range     = 22f;
            fill.intensity = kind == SurfaceKind.MaintainedMachine ? 14f : 9f;
            fill.shadows   = LightShadows.None;

            // ---- surface relief: the three treatments differ in construction, not only in shader
            SurfaceDetail(root, kind, trim, dark, metal, hazard);

            // ---- human scale: the pocket has to contain things a person sized
            HumanScale(root, trim, dark, metal, hazard, worklight, kind);

            // ---- rule 1: unreadable infrastructure
            Infrastructure(island, root, metal, dark, hazard, worklight, kind);

            return island;
        }

        /// <summary>
        /// The three treatments differ in construction, not only in shader: pilasters and beams for structural
        /// mass, a proud panel grid for the maintained machine, grooves and a chamfered beam for the bone casing.
        /// Without this the variants are the same box in three colours, which is what the first render showed.
        /// </summary>
        static void SurfaceDetail(Transform root, SurfaceKind kind, Material trim, Material dark, Material metal, Material hazard)
        {
            float mid = (BandTop + WallTop) * 0.5f;
            float h   = WallTop - BandTop;

            if (kind == SurfaceKind.StructuralMass)
            {
                for (int i = -1; i <= 1; i++)
                {
                    float x = i * 3.6f;
                    Box(root, "Pilaster_" + i, new Vector3(x, mid, 5.86f), new Vector3(0.55f, h, 0.28f), trim);
                    Box(root, "Pilaster_Cap_" + i, new Vector3(x, WallTop - 0.35f, 5.80f), new Vector3(0.72f, 0.28f, 0.4f), dark);
                }
                Box(root, "TopBeam", new Vector3(0f, WallTop - 0.7f, 5.82f), new Vector3(DeckWidth, 0.5f, 0.36f), trim);
                Box(root, "Plinth",  new Vector3(0f, BandTop + 0.3f, 5.88f), new Vector3(DeckWidth, 0.6f, 0.24f), dark);
                Box(root, "Left_Rib_1", new Vector3(-6.85f, mid, -1.4f), new Vector3(0.3f, h, 0.5f), trim);
                Box(root, "Left_Rib_2", new Vector3(-6.85f, mid,  2.6f), new Vector3(0.3f, h, 0.5f), trim);
            }
            else if (kind == SurfaceKind.MaintainedMachine)
            {
                for (int c = 0; c < 5; c++)
                {
                    for (int r = 0; r < 3; r++)
                    {
                        float x = -5.6f + c * 2.8f;
                        float y = BandTop + 1.5f + r * 1.55f;
                        Box(root, "Panel_" + c + "_" + r, new Vector3(x, y, 5.9f), new Vector3(2.5f, 1.3f, 0.12f), trim);
                        Box(root, "PanelBolt_" + c + "_" + r, new Vector3(x - 1.1f, y + 0.5f, 5.85f), new Vector3(0.1f, 0.1f, 0.08f), metal);
                        Box(root, "PanelBolt2_" + c + "_" + r, new Vector3(x + 1.1f, y - 0.5f, 5.85f), new Vector3(0.1f, 0.1f, 0.08f), metal);
                    }
                }
                for (int r = 0; r <= 3; r++)
                {
                    float y = BandTop + 0.85f + r * 1.55f;
                    Box(root, "Rail_" + r, new Vector3(0f, y, 5.86f), new Vector3(DeckWidth, 0.14f, 0.18f), metal);
                }
                Box(root, "HazardBand", new Vector3(4.9f, BandTop + 0.62f, 5.9f), new Vector3(3.0f, 0.3f, 0.12f), hazard);
                Box(root, "HazardBand_L", new Vector3(-6.2f, BandTop + 0.62f, 5.9f), new Vector3(1.2f, 0.3f, 0.12f), hazard);
            }
            else
            {
                for (int i = 0; i < 4; i++)
                {
                    float y = BandTop + 1.0f + i * 1.35f;
                    Box(root, "Groove_" + i, new Vector3(0f, y, 5.93f), new Vector3(DeckWidth, 0.05f, 0.06f), dark);
                }
                Box(root, "C_Beam",    new Vector3(0f, WallTop - 0.65f, 5.84f), new Vector3(DeckWidth, 0.42f, 0.34f), trim);
                Box(root, "C_Chamfer", new Vector3(0f, WallTop - 0.98f, 5.86f), new Vector3(DeckWidth, 0.16f, 0.26f), dark);
                Box(root, "C_Skirt",   new Vector3(0f, BandTop + 0.42f, 5.9f), new Vector3(DeckWidth, 0.84f, 0.2f), trim);
                Box(root, "C_Rib_1",   new Vector3(-6.86f, mid, -0.6f), new Vector3(0.26f, h, 0.42f), trim);
                Box(root, "C_Rib_2",   new Vector3(-6.86f, mid,  3.2f), new Vector3(0.26f, h, 0.42f), trim);
            }
        }

        /// <summary>
        /// Things on the deck at human size. Without these the pocket has no witness for scale and reads as
        /// a box with a texture; with them, a 4 m band and a 10 m wall have a size. Kept out of the walk line:
        /// against the walls and behind the parapet.
        /// </summary>
        static void HumanScale(Transform root, Material trim, Material dark, Material metal,
                               Material hazard, Material worklight, SurfaceKind kind)
        {
            // crates, stacked, against the left wall
            Box(root, "Crate_1", new Vector3(-5.6f, BandTop + 0.4f, -3.0f), new Vector3(0.85f, 0.8f, 0.85f), metal);
            Box(root, "Crate_2", new Vector3(-5.55f, BandTop + 1.2f, -3.05f), new Vector3(0.72f, 0.7f, 0.72f), dark);
            Box(root, "Crate_3", new Vector3(-4.7f, BandTop + 0.32f, -2.55f), new Vector3(0.64f, 0.64f, 0.64f), hazard);

            // drums
            Cyl(root, "Drum_1", new Vector3(-4.3f, BandTop + 0.48f, 3.6f), 0.56f, 0.96f, metal);
            Cyl(root, "Drum_2", new Vector3(-3.6f, BandTop + 0.48f, 4.1f), 0.56f, 0.96f, dark);

            // cable spools lying on their side
            var spool1 = Cyl(root, "Spool_1", new Vector3(5.3f, BandTop + 0.62f, -2.6f), 1.25f, 0.85f, hazard);
            spool1.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            var spool2 = Cyl(root, "Spool_2", new Vector3(4.4f, BandTop + 0.55f, -3.3f), 1.1f, 0.7f, dark);
            spool2.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            // workbench with a tool board
            Box(root, "Bench_Top", new Vector3(-0.4f, BandTop + 0.95f, 4.9f), new Vector3(2.1f, 0.1f, 0.72f), metal);
            Box(root, "Bench_L1", new Vector3(-1.35f, BandTop + 0.45f, 4.9f), new Vector3(0.1f, 0.9f, 0.66f), dark);
            Box(root, "Bench_L2", new Vector3(0.55f, BandTop + 0.45f, 4.9f), new Vector3(0.1f, 0.9f, 0.66f), dark);
            Box(root, "ToolBoard", new Vector3(-0.4f, BandTop + 1.85f, 5.82f), new Vector3(1.9f, 0.9f, 0.1f), trim);
            Box(root, "ToolBoard_Lamp", new Vector3(-0.4f, BandTop + 2.36f, 5.72f), new Vector3(1.5f, 0.07f, 0.12f), worklight);

            // a ladder against the back wall: the clearest scale cue in the pocket
            for (int i = 0; i < 2; i++)
            {
                float x = 3.9f + i * 0.62f;
                Box(root, "Ladder_Rail_" + i, new Vector3(x, BandTop + 1.75f, 5.7f), new Vector3(0.08f, 3.5f, 0.14f), metal);
            }
            for (int r = 0; r < 8; r++)
            {
                Box(root, "Ladder_Rung_" + r, new Vector3(4.21f, BandTop + 0.28f + r * 0.44f, 5.7f), new Vector3(0.56f, 0.06f, 0.1f), metal);
            }

            // a floor kerb along the wall base and two floor plates, to break the single plane
            Box(root, "Kerb", new Vector3(0f, BandTop + 0.06f, 5.55f), new Vector3(DeckWidth, 0.12f, 0.5f), trim);
            Box(root, "FloorPlate_1", new Vector3(-2.6f, BandTop + 0.015f, 0.2f), new Vector3(2.4f, 0.03f, 2.4f), dark);
            Box(root, "FloorPlate_2", new Vector3(2.8f, BandTop + 0.015f, -1.6f), new Vector3(3.0f, 0.03f, 2.0f), dark);

            // a practical work lamp with a real light under it
            var lamp = new GameObject("PracticalLamp").AddComponent<Light>();
            lamp.transform.SetParent(root, false);
            lamp.transform.localPosition = new Vector3(-0.4f, BandTop + 2.2f, 5.4f);
            lamp.type      = LightType.Point;
            lamp.color     = kind == SurfaceKind.MaintainedMachine ? new Color(0.55f, 0.88f, 1f) : new Color(1f, 0.80f, 0.55f);
            lamp.range     = 9f;
            lamp.intensity = 6f;
            lamp.shadows   = LightShadows.Soft;
        }

        static void Palette(SurfaceKind kind, out Material body, out Material trim, out Material dark,
                            out Material metal, out Material hazard, out Material worklight)
        {
            switch (kind)
            {
                case SurfaceKind.MaintainedMachine:
                    body      = Lit("B_Body",  new Color(0.30f, 0.32f, 0.35f), 0.65f, 0.55f);
                    trim      = Lit("B_Trim",  new Color(0.19f, 0.21f, 0.24f), 0.80f, 0.62f);
                    dark      = Lit("B_Dark",  new Color(0.05f, 0.055f, 0.065f), 0.35f, 0.30f);
                    metal     = Lit("B_Metal", new Color(0.42f, 0.45f, 0.50f), 0.85f, 0.70f);
                    hazard    = Lit("B_Hazard", new Color(0.62f, 0.42f, 0.06f), 0.35f, 0.45f);
                    worklight = Emissive("B_Work", new Color(0.30f, 0.80f, 1f));
                    break;
                case SurfaceKind.BoneCasing:
                    body      = Lit("C_Body",  new Color(0.72f, 0.71f, 0.67f), 0.18f, 0.38f);
                    trim      = Lit("C_Trim",  new Color(0.58f, 0.57f, 0.54f), 0.30f, 0.42f);
                    dark      = Lit("C_Dark",  new Color(0.07f, 0.065f, 0.06f), 0.20f, 0.25f);
                    metal     = Lit("C_Metal", new Color(0.55f, 0.52f, 0.47f), 0.70f, 0.50f);
                    hazard    = Lit("C_Rust",  new Color(0.34f, 0.16f, 0.08f), 0.15f, 0.30f);
                    worklight = Emissive("C_Work", new Color(0.95f, 0.86f, 0.70f));
                    break;
                default: // StructuralMass
                    body      = Lit("A_Body",  new Color(0.145f, 0.150f, 0.158f), 0.10f, 0.26f);
                    trim      = Lit("A_Trim",  new Color(0.105f, 0.110f, 0.118f), 0.12f, 0.30f);
                    dark      = Lit("A_Dark",  new Color(0.035f, 0.036f, 0.040f), 0.05f, 0.20f);
                    metal     = Lit("A_Metal", new Color(0.26f, 0.265f, 0.275f), 0.72f, 0.48f);
                    hazard    = Lit("A_Hazard", new Color(0.30f, 0.22f, 0.08f), 0.20f, 0.32f);
                    worklight = Emissive("A_Work", new Color(1f, 0.72f, 0.42f));
                    break;
            }
        }

        static void Infrastructure(Island island, Transform root, Material metal, Material dark,
                                   Material hazard, Material worklight, SurfaceKind kind)
        {
            var rng = new System.Random(1307 + island.Name.GetHashCode());

            // ---- energy poles, out of the walking line (near walls and back)
            var poleBases = new[]
            {
                new Vector3(-6.1f, BandTop, -1.2f),
                new Vector3(-2.2f, BandTop,  1.8f),
                new Vector3( 4.6f, BandTop,  1.4f)
            };
            var poleTops = new List<Vector3>();
            for (int i = 0; i < poleBases.Length; i++)
            {
                var b = poleBases[i];
                Cyl(root, "Pole_" + i, b + new Vector3(0f, 2.3f, 0f), 0.16f, 4.6f, metal);
                Cyl(root, "Pole_Base_" + i, b + new Vector3(0f, 0.12f, 0f), 0.34f, 0.24f, dark);
                // cross arms at two heights, plus insulators
                for (int arm = 0; arm < 2; arm++)
                {
                    float y = b.y + 3.3f + arm * 0.85f;
                    Box(root, "Pole_Arm_" + i + "_" + arm, new Vector3(b.x, y, b.z), new Vector3(1.9f, 0.09f, 0.09f), metal);
                    Box(root, "Pole_Arm2_" + i + "_" + arm, new Vector3(b.x, y, b.z), new Vector3(0.09f, 0.09f, 1.5f), metal);
                    for (int k = -1; k <= 1; k++)
                    {
                        Box(root, "Insulator_" + i + "_" + arm + "_" + k,
                            new Vector3(b.x + k * 0.75f, y + 0.14f, b.z), new Vector3(0.07f, 0.2f, 0.07f), hazard);
                    }
                }
                poleTops.Add(b + new Vector3(0f, 4.55f, 0f));
            }

            // ---- cables: tangled past the point of legibility
            var anchors = new List<Vector3>();
            for (int i = 0; i < 7; i++)
            {
                float x = -6.0f + i * 2.0f;
                float y = BandTop + 2.4f + (i % 3) * 1.1f;
                anchors.Add(new Vector3(x, y, 5.9f));
                Box(root, "WallAnchor_" + i, new Vector3(x, y, 5.92f), new Vector3(0.18f, 0.18f, 0.16f), metal);
            }

            var cableMat = Lit("Cable_" + island.Name, new Color(0.045f, 0.045f, 0.05f), 0.15f, 0.35f);
            int cableCount = 0;

            // Poles stand in a line down the pocket, so the power run is one legible spine that
            // sags between adjacent poles - dense, but not spaghetti. The tangle is added as
            // slack loops and dead-ends hanging off the spine, which is where "nobody knows where
            // the cables go" comes from, rather than from chaos in the main run.
            for (int i = 0; i < poleTops.Count - 1; i++)
            {
                for (int k = 0; k < 4; k++)
                {
                    float off = -0.55f + k * 0.36f;
                    var a = poleTops[i] + new Vector3(off, 0.9f - k * 0.22f, 0f);
                    var b = poleTops[i + 1] + new Vector3(off, 0.9f - k * 0.22f, 0f);
                    Cable(root, "Cable_Spine_" + (cableCount++), a, b, 0.75f, cableMat);
                }
            }

            // One drop per pole to the anchor directly behind it: it goes somewhere, and where is not explained.
            for (int i = 0; i < poleTops.Count; i++)
            {
                var from = poleTops[i] + new Vector3(0f, 0.55f, 0f);
                var best = anchors[0];
                float bestD = 999f;
                for (int a = 0; a < anchors.Count; a++)
                {
                    float d = Mathf.Abs(anchors[a].x - from.x);
                    if (d < bestD) { bestD = d; best = anchors[a]; }
                }
                for (int k = 0; k < 2; k++)
                {
                    Cable(root, "Cable_Drop_" + (cableCount++), from + new Vector3(k * 0.3f, k * 0.18f, 0f),
                          best + new Vector3(k * 0.12f, -k * 0.1f, 0f), 1.05f + k * 0.15f, cableMat);
                }
            }

            // Slack loops: cable bundled and left hanging, attached at both ends, serving nothing visible.
            for (int i = 0; i < 6; i++)
            {
                int pick = rng.Next(anchors.Count);
                var top = anchors[pick] + new Vector3((float)(rng.NextDouble() - 0.5) * 0.8f, 0.3f, 0f);
                var bottom = top + new Vector3((float)(rng.NextDouble() - 0.5) * 1.5f, -1.1f - (float)rng.NextDouble() * 0.9f, -0.4f);
                Cable(root, "Cable_Slack_" + (cableCount++), top, top + new Vector3(0.35f, 0f, 0f), 0.9f, cableMat);
                Cable(root, "Cable_Slack2_" + (cableCount++), top + new Vector3(0.35f, 0f, 0f), bottom, 0.5f, cableMat);
            }

            // Ceiling runs, parallel to the wall so they read as a service run rather than noise.
            for (int i = 0; i < 4; i++)
            {
                float y = WallTop - 0.25f - i * 0.12f;
                var a = new Vector3(-6.4f, y, -4.2f + i * 0.6f);
                var b = new Vector3(6.4f, y, -4.2f + i * 0.6f);
                Cable(root, "Cable_Ceiling_" + i, a, b, 0.45f + i * 0.05f, cableMat);
            }

            // ---- hanging attachments: boxes, clamps, canisters, no explanation
            for (int i = 0; i < 9; i++)
            {
                float x = -6.0f + (float)rng.NextDouble() * 12.0f;
                float y = BandTop + 3.2f + (float)rng.NextDouble() * 3.4f;
                float z = -3.5f + (float)rng.NextDouble() * 8.5f;
                var at = new Vector3(x, y, z);
                Box(root, "Hang_" + i, at, new Vector3(0.22f + (float)rng.NextDouble() * 0.3f,
                                                         0.20f + (float)rng.NextDouble() * 0.35f,
                                                         0.18f + (float)rng.NextDouble() * 0.28f), metal);
                Cable(root, "Hang_Wire_" + i, at + new Vector3(0f, 0.1f, 0f), at + new Vector3(0.02f, 0.55f, 0.03f), 0f, cableMat);
            }

            // ---- conduit and junction boxes along the back wall
            for (int i = 0; i < 4; i++)
            {
                float y = BandTop + 1.2f + i * 0.95f;
                Box(root, "Conduit_" + i, new Vector3(-1.2f, y, 5.9f), new Vector3(9.6f, 0.075f, 0.075f), metal);
                Box(root, "Clamp_" + i, new Vector3(-5.4f + i * 2.6f, y, 5.88f), new Vector3(0.16f, 0.16f, 0.1f), dark);
            }
            Box(root, "Junction_A", new Vector3(-4.9f, BandTop + 2.05f, 5.85f), new Vector3(0.62f, 0.78f, 0.3f), metal);
            Box(root, "Junction_B", new Vector3(5.6f, BandTop + 2.5f, 5.85f), new Vector3(0.48f, 0.6f, 0.26f), metal);
            Box(root, "Junction_Drop", new Vector3(5.6f, BandTop + 1.05f, 5.88f), new Vector3(0.08f, 2.2f, 0.08f), metal);

            // ---- a work lamp that says the place is maintained, not abandoned
            if (kind == SurfaceKind.MaintainedMachine)
            {
                Box(root, "WorkLamp_Housing", new Vector3(-4.0f, BandTop + 3.4f, 5.8f), new Vector3(0.7f, 0.16f, 0.28f), dark);
                Box(root, "WorkLamp_Tube", new Vector3(-4.0f, BandTop + 3.3f, 5.74f), new Vector3(0.6f, 0.06f, 0.06f), worklight);
            }
            // ---- rust bleed and vents for the pale casing
            if (kind == SurfaceKind.BoneCasing)
            {
                for (int i = 0; i < 5; i++)
                {
                    float x = -5.5f + i * 2.6f;
                    Box(root, "Vent_" + i, new Vector3(x, BandTop + 3.9f, 5.93f), new Vector3(0.9f, 0.5f, 0.1f), hazard);
                }
            }
        }

        // ---------------------------------------------------------------- alert states

        static void SetAlert(Island island, float level)
        {
            // rule 2: calm -> nothing but work light; hunted -> wall base red, streaks lit, pulses
            SetEmission(island.AlertStrip,  Color.Lerp(new Color(0.035f, 0.004f, 0.003f), new Color(1f, 0.09f, 0.06f), level), 0.25f + level * 4.5f);
            SetEmission(island.AlertStreak, Color.Lerp(new Color(0.03f, 0.003f, 0.003f), new Color(1f, 0.14f, 0.09f), level), 0.1f + level * 6.0f);
            SetEmission(island.AlertPulse,  new Color(1f, 0.16f, 0.10f), level * 3.5f);

            for (int i = 0; i < island.AlertLights.Count; i++)
            {
                island.AlertLights[i].intensity = 0.15f + level * (2.2f + (i % 2) * 0.9f);
                island.AlertLights[i].range     = 7f + level * 3f;
            }
        }

        static void SetEmission(Material m, Color color, float intensity)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * intensity);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }

        // ---------------------------------------------------------------- captures

        static (Vector3 pos, Vector3 look) FirstPerson(Island island)
        {
            var pos  = island.Root.position + new Vector3(0.4f, BandTop + 1.6f, -3.9f);
            var look = island.Root.position + new Vector3(0.2f, BandTop + 2.2f, 6.0f);
            return (pos, look);
        }

        static (Vector3 pos, Vector3 look) Wide(Island island)
        {
            var pos  = island.Root.position + new Vector3(-2.2f, BandTop + 3.1f, -8.6f);
            var look = island.Root.position + new Vector3(0.4f, BandTop + 2.4f, 5.4f);
            return (pos, look);
        }

        static void Capture(Camera cam, (Vector3 pos, Vector3 look) shot, string name)
        {
            cam.transform.position = shot.pos;
            cam.transform.rotation = Quaternion.LookRotation((shot.look - shot.pos).normalized, Vector3.up);

            var rt  = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);

            var previous = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            tex.Apply();
            cam.targetTexture = null;
            RenderTexture.active = previous;

            var path = ShotDir + "/" + name + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            _shots.Add(path);

            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }

        static void WriteSummary()
        {
            var sb = new StringBuilder();
            sb.Append("{\n  \"scene\": \"").Append(ScenePath).Append("\",\n");
            sb.Append("  \"resolution\": \"").Append(W).Append("x").Append(H).Append("\",\n");
            sb.Append("  \"objects\": ").Append(_objects).Append(",\n");
            sb.Append("  \"captures\": ").Append(_shots.Count).Append(",\n");
            sb.Append("  \"shots\": [\n");
            for (int i = 0; i < _shots.Count; i++)
            {
                sb.Append("    \"").Append(_shots[i]).Append("\"");
                sb.Append(i == _shots.Count - 1 ? "\n" : ",\n");
            }
            sb.Append("  ]\n}\n");
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/tower-look-probe.json", sb.ToString());
        }

        // ---------------------------------------------------------------- primitives

        const string MatDir = "Assets/_Project/Materials/LookTest";

        /// <summary>
        /// Materials are saved as assets, not created in memory: a scene saved against in-memory materials
        /// reopens with every surface magenta after the next domain reload.
        /// </summary>
        static Material Lit(string name, Color color, float metallic, float smoothness)
        {
            Directory.CreateDirectory(MatDir);
            var path = MatDir + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                m.name = name;
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Emissive(string name, Color color)
        {
            var m = Lit(name, color * 0.3f, 0.0f, 0.4f);
            SetEmission(m, color, 0.2f);
            return m;
        }

        static GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;
            go.transform.localScale = size;
            var mesh = go.GetComponent<MeshRenderer>();
            mesh.sharedMaterial = mat;
            mesh.shadowCastingMode = ShadowCastingMode.On;
            mesh.receiveShadows = true;
            _objects++;
            return go;
        }

        static GameObject Cyl(Transform parent, string name, Vector3 center, float diameter, float height, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;
            go.transform.localScale = new Vector3(diameter, height * 0.5f, diameter);
            var mesh = go.GetComponent<MeshRenderer>();
            mesh.sharedMaterial = mat;
            _objects++;
            return go;
        }

        static void Cable(Transform parent, string name, Vector3 a, Vector3 b, float sag, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.sharedMaterial = mat;
            line.widthMultiplier = 0.028f;
            line.numCapVertices = 2;
            line.textureMode = LineTextureMode.Stretch;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;

            const int segments = 14;
            line.positionCount = segments + 1;
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                var p = Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
                line.SetPosition(i, p);
            }
            _objects++;
        }
    }
}
#endif
