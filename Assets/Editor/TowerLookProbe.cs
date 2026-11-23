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
    /// T1 look harness, second pass: a corridor, not a room.
    ///
    /// Her corrections after the first render (2026-11-22):
    ///   - poles were the part of the description not to take literally: no free-standing poles; the cables
    ///     attach to walls and ceilings and span between adjacent walls;
    ///   - narrow, non-straight corridors with some maze to them, not an open pocket;
    ///   - denser floor panelling for visual interest;
    ///   - walls, floors and ceilings broken by alternates that hold hiding crevices and corners;
    ///   - props have to do something - a ladder that goes nowhere reads as clutter;
    ///   - surface A, darker still;
    ///   - the alert has to be seen as a TRANSITION: normal low light, then all red lights blinking.
    ///
    /// Renders stills of each state, then a 6-second frame sequence of the transition into Logs/look-frames/,
    /// which ffmpeg encodes into Assets/Screenshots/look/tower_alert_transition.mp4. Frames go outside
    /// Assets/ on purpose: 72 PNGs inside the project would all be imported.
    /// </summary>
    public static class TowerLookProbe
    {
        const string ScenePath = "Assets/_Project/Scenes/00_TowerLookTest.unity";
        const string ShotDir   = "Assets/Screenshots/look";
        const string FrameDir  = "Logs/look-frames";
        const string MatDir    = "Assets/_Project/Materials/LookTest";

        const int W = 1600;
        const int H = 900;
        const int ClipW = 1280;
        const int ClipH = 720;
        const int ClipFrames = 72;
        const float ClipSeconds = 6f;

        const float BandTop    = 4.0f;
        const float CorrHeight = 8.0f;
        const float LowHeight  = 6.6f;
        const float ChamberTop = 9.4f;

        const float CorrHalf = 1.2f;
        const float WallT    = 0.35f;
        const float AZ0 = -9.0f, AZ1 = 1.0f;
        const float BX1 = 7.4f;
        const float BZ0 = 1.0f, BZ1 = 3.4f;
        const float CX0 = 7.4f, CX1 = 13.4f, CZ0 = -2.2f, CZ1 = 6.2f;

        static int _objects;
        static readonly List<string> _shots = new List<string>();

        [MenuItem("Action Adventure/Tower Look/Build + Render (T1)")]
        public static void Run()
        {
            var active = EditorSceneManager.GetActiveScene();
            if (active.isDirty) { Debug.LogError("[LookProbe] active scene is dirty (" + active.path + ") - refusing."); return; }
            if (Application.isPlaying) { Debug.LogError("[LookProbe] stop play mode first."); return; }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            _objects = 0;
            _shots.Clear();
            Directory.CreateDirectory(ShotDir);
            if (Directory.Exists(FrameDir)) { foreach (var f in Directory.GetFiles(FrameDir, "*.png")) File.Delete(f); }
            Directory.CreateDirectory(FrameDir);

            RenderSettings.ambientMode  = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.045f, 0.048f, 0.058f);
            RenderSettings.fog          = true;
            RenderSettings.fogMode      = FogMode.ExponentialSquared;
            RenderSettings.fogDensity   = 0.021f;
            RenderSettings.fogColor     = new Color(0.016f, 0.018f, 0.024f);
            RenderSettings.skybox       = null;

            var cam = BuildCamera();
            BuildPostVolume();

            var island = BuildIsland();

            ApplyAlert(island, 0f, 0f);
            Capture(cam, Cam("corridor_fp"), "corridor_lowlight", W, H);

            ApplyAlert(island, 0.55f, 1.2f);
            Capture(cam, Cam("corridor_fp"), "corridor_rising", W, H);

            ApplyAlert(island, 1f, 2.9f);
            Capture(cam, Cam("corridor_fp"), "corridor_alert", W, H);
            Capture(cam, Cam("corridor_turn"), "turn_alert", W, H);
            Capture(cam, Cam("chamber"), "chamber_alert", W, H);
            Capture(cam, Cam("alcove"), "alcove_alert", W, H);

            for (int i = 0; i < ClipFrames; i++)
            {
                float t = ClipSeconds * i / (ClipFrames - 1);
                ApplyAlert(island, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 2.6f)), t);
                Capture(cam, Cam("corridor_fp"), "clip", ClipW, ClipH,
                        FrameDir + "/frame_" + i.ToString("000") + ".png");
            }

            ApplyAlert(island, 0f, 0f);
            AssetDatabase.SaveAssets();
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) Debug.LogError("[LookProbe] scene save failed.");
            AssetDatabase.Refresh();
            WriteSummary();
            Debug.Log("[LookProbe] done: " + _objects + " objects, " + _shots.Count + " stills + " + ClipFrames + " clip frames");
        }

        // ---------------------------------------------------------------- camera and post

        static Camera BuildCamera()
        {
            var go = new GameObject("Look Camera");
            var cam = go.AddComponent<Camera>();
            cam.clearFlags      = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.006f, 0.007f, 0.010f);
            cam.fieldOfView     = 66f;
            cam.nearClipPlane   = 0.04f;
            cam.farClipPlane    = 240f;
            cam.allowHDR        = true;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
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

            profile.Add<Tonemapping>(true).mode.Override(TonemappingMode.Neutral);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.25f);
            bloom.intensity.Override(0.65f);
            bloom.scatter.Override(0.70f);
            bloom.tint.Override(new Color(1f, 0.80f, 0.80f));

            var vig = profile.Add<Vignette>(true);
            vig.intensity.Override(0.42f);
            vig.smoothness.Override(0.5f);

            var col = profile.Add<ColorAdjustments>(true);
            col.contrast.Override(16f);
            col.saturation.Override(-4f);
            col.postExposure.Override(0.35f);

            volume.profile = profile;
        }

        // ---------------------------------------------------------------- the space

        class Island
        {
            public Material AlertStrip;
            public Material AlertStreak;
            public Material Practical;
            public List<Light> AlertLights = new List<Light>();
            public List<Light> PracticalLights = new List<Light>();
        }

        static Island BuildIsland()
        {
            var island = new Island();
            var root = new GameObject("Tower_Corridor_Wing").transform;

            // surface A, darker: structural mass with almost no colour of its own
            var body   = Lit("A_Body",   new Color(0.082f, 0.085f, 0.092f), 0.08f, 0.22f);
            var trim   = Lit("A_Trim",   new Color(0.058f, 0.060f, 0.066f), 0.10f, 0.26f);
            var dark   = Lit("A_Dark",   new Color(0.020f, 0.021f, 0.024f), 0.04f, 0.18f);
            var metal  = Lit("A_Metal",  new Color(0.150f, 0.155f, 0.165f), 0.70f, 0.40f);
            var plate  = Lit("A_Plate",  new Color(0.105f, 0.108f, 0.116f), 0.35f, 0.30f);
            var plateB = Lit("A_PlateB", new Color(0.068f, 0.070f, 0.076f), 0.28f, 0.24f);
            var accent = Lit("A_Rust",   new Color(0.185f, 0.115f, 0.052f), 0.12f, 0.28f);
            var cable  = Lit("A_Cable",  new Color(0.038f, 0.038f, 0.042f), 0.12f, 0.32f);

            island.AlertStrip  = Emissive("AlertStrip", new Color(1f, 0.07f, 0.045f));
            island.AlertStreak = Emissive("AlertStreak", new Color(1f, 0.10f, 0.06f));
            island.Practical   = Emissive("PracticalStrip", new Color(1f, 0.74f, 0.46f));

            // ---- floors: slab then a dense plate grid
            Box(root, "Slab_A", new Vector3(0f, BandTop - 0.3f, (AZ0 + AZ1) * 0.5f),
                new Vector3(CorrHalf * 2f + WallT * 2f, 0.6f, AZ1 - AZ0), body);
            Box(root, "Slab_B", new Vector3((BX1 - CorrHalf) * 0.5f, BandTop - 0.3f, (BZ0 + BZ1) * 0.5f),
                new Vector3(BX1 + CorrHalf, 0.6f, BZ1 - BZ0), body);
            Box(root, "Slab_C", new Vector3((CX0 + CX1) * 0.5f, BandTop - 0.3f, (CZ0 + CZ1) * 0.5f),
                new Vector3(CX1 - CX0, 0.6f, CZ1 - CZ0), body);

            Plates(root, -CorrHalf - 0.05f, CorrHalf + 0.05f, AZ0 + 0.05f, AZ1 - 0.05f, plate, plateB);
            Plates(root, -CorrHalf, BX1, BZ0 + 0.05f, BZ1 - 0.15f, plate, plateB);
            Plates(root, CX0 + 0.05f, CX1 - 0.05f, CZ0 + 0.05f, CZ1 - 0.05f, plate, plateB);

            // ---- corridor A walls, with a full-height hiding crevice in the west wall
            WallSeg(root, "A_West_1", -CorrHalf - WallT * 0.5f, AZ0, -4.7f, body);
            WallSeg(root, "A_West_2", -CorrHalf - WallT * 0.5f, -2.3f, AZ1, body);
            Box(root, "A_East", new Vector3(CorrHalf + WallT * 0.5f, BandTop + (CorrHeight - BandTop) * 0.5f, (AZ0 + AZ1) * 0.5f),
                new Vector3(WallT, CorrHeight - BandTop, AZ1 - AZ0), body);

            float cm = BandTop + (CorrHeight - BandTop) * 0.5f;
            Box(root, "Crevice_Back", new Vector3(-CorrHalf - WallT - 1.3f, cm, -3.5f),
                new Vector3(WallT, CorrHeight - BandTop, 2.4f), body);
            Box(root, "Crevice_N", new Vector3(-CorrHalf - WallT - 0.65f, cm, -2.3f),
                new Vector3(1.3f, CorrHeight - BandTop, WallT), body);
            Box(root, "Crevice_S", new Vector3(-CorrHalf - WallT - 0.65f, cm, -4.7f),
                new Vector3(1.3f, CorrHeight - BandTop, WallT), body);
            Box(root, "Crevice_Ceil", new Vector3(-CorrHalf - WallT - 0.65f, CorrHeight - 0.2f, -3.5f),
                new Vector3(1.3f + WallT, 0.4f, 2.4f + WallT), body);
            // jambs and a threshold so the opening reads as a cavity you can stand in, not a shadow
            Box(root, "Crevice_Jamb_N", new Vector3(-CorrHalf - 0.06f, cm, -2.34f), new Vector3(0.12f, CorrHeight - BandTop, 0.14f), metal);
            Box(root, "Crevice_Jamb_S", new Vector3(-CorrHalf - 0.06f, cm, -4.66f), new Vector3(0.12f, CorrHeight - BandTop, 0.14f), metal);
            Box(root, "Crevice_Head", new Vector3(-CorrHalf - 0.06f, CorrHeight - 0.28f, -3.5f), new Vector3(0.12f, 0.16f, 2.4f), metal);
            Box(root, "Crevice_Threshold", new Vector3(-CorrHalf - WallT * 0.5f - 0.65f, BandTop + 0.03f, -3.5f),
                new Vector3(1.3f, 0.06f, 2.4f), metal);
            Box(root, "Crevice_Conduit", new Vector3(-CorrHalf - WallT - 1.15f, BandTop + 1.9f, -3.5f),
                new Vector3(0.1f, 3.0f, 0.1f), metal);

            // ---- corridor A ceiling with a lowered section
            Box(root, "A_Ceil", new Vector3(0f, CorrHeight + 0.2f, (AZ0 + AZ1) * 0.5f),
                new Vector3(CorrHalf * 2f + WallT * 2f, 0.4f, AZ1 - AZ0), body);
            Box(root, "A_Ceil_Low", new Vector3(0f, LowHeight + 0.18f, -4.5f),
                new Vector3(CorrHalf * 2f + WallT * 2f, 0.36f, 3.0f), trim);
            Box(root, "A_Ceil_LowLip_N", new Vector3(0f, LowHeight + 0.06f, -2.98f),
                new Vector3(CorrHalf * 2f, 0.4f, 0.16f), dark);
            Box(root, "A_Ceil_LowLip_S", new Vector3(0f, LowHeight + 0.06f, -6.02f),
                new Vector3(CorrHalf * 2f, 0.4f, 0.16f), dark);

            // ---- corridor B
            Box(root, "B_North", new Vector3((BX1 - CorrHalf) * 0.5f, BandTop + (CorrHeight - BandTop) * 0.5f, BZ1 + WallT * 0.5f),
                new Vector3(BX1 + CorrHalf, CorrHeight - BandTop, WallT), body);
            Box(root, "B_South", new Vector3((CorrHalf + BX1) * 0.5f, BandTop + (CorrHeight - BandTop) * 0.5f, BZ0 - WallT * 0.5f),
                new Vector3(BX1 - CorrHalf, CorrHeight - BandTop, WallT), body);
            Box(root, "B_Ceil", new Vector3((BX1 - CorrHalf) * 0.5f, CorrHeight + 0.2f, (BZ0 + BZ1) * 0.5f),
                new Vector3(BX1 + CorrHalf, 0.4f, BZ1 - BZ0 + WallT), body);

            // ---- chamber
            Box(root, "C_North", new Vector3((CX0 + CX1) * 0.5f, BandTop + (ChamberTop - BandTop) * 0.5f, CZ1 + WallT * 0.5f),
                new Vector3(CX1 - CX0, ChamberTop - BandTop, WallT), body);
            Box(root, "C_South", new Vector3((CX0 + CX1) * 0.5f, BandTop + (ChamberTop - BandTop) * 0.5f, CZ0 - WallT * 0.5f),
                new Vector3(CX1 - CX0, ChamberTop - BandTop, WallT), body);
            Box(root, "C_West_N", new Vector3(CX0 - WallT * 0.5f, BandTop + (ChamberTop - BandTop) * 0.5f, (CZ1 + BZ1) * 0.5f),
                new Vector3(WallT, ChamberTop - BandTop, CZ1 - BZ1), body);
            Box(root, "C_West_S", new Vector3(CX0 - WallT * 0.5f, BandTop + (ChamberTop - BandTop) * 0.5f, (BZ0 + CZ0) * 0.5f),
                new Vector3(WallT, ChamberTop - BandTop, BZ0 - CZ0), body);
            Box(root, "C_West_Lintel", new Vector3(CX0 - WallT * 0.5f, BandTop + 3.2f, (BZ0 + BZ1) * 0.5f),
                new Vector3(WallT, 2.0f, BZ1 - BZ0), body);
            Box(root, "C_Ceil", new Vector3((CX0 + CX1) * 0.5f, ChamberTop + 0.2f, (CZ0 + CZ1) * 0.5f),
                new Vector3(CX1 - CX0, 0.4f, CZ1 - CZ0), body);
            Box(root, "C_Parapet", new Vector3(CX1 - 0.15f, BandTop + 0.52f, (CZ0 + CZ1) * 0.5f),
                new Vector3(0.3f, 1.05f, CZ1 - CZ0), trim);
            for (int i = 0; i < 4; i++)
            {
                Box(root, "C_Post_" + i, new Vector3(CX1 - 0.15f, BandTop + 0.58f, CZ0 + 1.0f + i * 2.2f),
                    new Vector3(0.44f, 1.2f, 0.16f), metal);
            }

            // ceiling hatch, so the ladder in corridor B leads somewhere
            Box(root, "Hatch_Frame", new Vector3(5.6f, CorrHeight - 0.03f, 2.9f), new Vector3(1.0f, 0.1f, 1.0f), metal);
            Box(root, "Hatch_Recess", new Vector3(5.6f, CorrHeight + 0.06f, 2.9f), new Vector3(0.8f, 0.14f, 0.8f), dark);

            // ---- the normal lighting: low, warm, working. This is what the alert changes.
            for (int i = 0; i < 5; i++)
            {
                float z = AZ0 + 1.2f + i * 2.2f;
                float side = (i % 2 == 0) ? 1f : -1f;
                Box(root, "Practical_" + i, new Vector3(side * (CorrHalf - 0.06f), 6.35f, z),
                    new Vector3(0.08f, 0.16f, 1.1f), island.Practical);
                var l = new GameObject("PracticalLight_" + i).AddComponent<Light>();
                l.transform.SetParent(root, false);
                l.transform.localPosition = new Vector3(side * (CorrHalf - 0.45f), 6.2f, z);
                l.type = LightType.Point;
                l.color = new Color(1f, 0.78f, 0.52f);
                l.range = 7.5f;
                l.intensity = 1.15f;
                l.shadows = LightShadows.Soft;
                island.PracticalLights.Add(l);
            }
            // corridor B needs its own working light or the turn reads as a dead end
            for (int i = 0; i < 2; i++)
            {
                float x = 2.2f + i * 2.8f;
                Box(root, "Practical_B_" + i, new Vector3(x, 6.35f, BZ1 - 0.08f), new Vector3(1.1f, 0.16f, 0.08f), island.Practical);
                var lb = new GameObject("PracticalLight_B" + i).AddComponent<Light>();
                lb.transform.SetParent(root, false);
                lb.transform.localPosition = new Vector3(x, 6.2f, BZ1 - 0.5f);
                lb.type = LightType.Point;
                lb.color = new Color(1f, 0.78f, 0.52f);
                lb.range = 8f;
                lb.intensity = 1.25f;
                lb.shadows = LightShadows.Soft;
                island.PracticalLights.Add(lb);
            }
            Box(root, "Practical_C", new Vector3(CX0 + 0.4f, 7.4f, CZ0 + 2.0f), new Vector3(0.1f, 0.18f, 1.4f), island.Practical);
            var lc = new GameObject("PracticalLight_C").AddComponent<Light>();
            lc.transform.SetParent(root, false);
            lc.transform.localPosition = new Vector3(CX0 + 0.9f, 7.2f, CZ0 + 2.0f);
            lc.type = LightType.Point;
            lc.color = new Color(1f, 0.78f, 0.52f);
            lc.range = 12f;
            lc.intensity = 1.6f;
            lc.shadows = LightShadows.Soft;
            island.PracticalLights.Add(lc);

            // ---- rule 2: the alert layer
            Box(root, "Strip_A_W1", new Vector3(-CorrHalf + 0.03f, BandTop + 0.05f, (AZ0 - 4.7f) * 0.5f),
                new Vector3(0.05f, 0.07f, -4.7f - AZ0), island.AlertStrip);
            Box(root, "Strip_A_W2", new Vector3(-CorrHalf + 0.03f, BandTop + 0.05f, (-2.3f + AZ1) * 0.5f),
                new Vector3(0.05f, 0.07f, AZ1 + 2.3f), island.AlertStrip);
            Box(root, "Strip_A_E", new Vector3(CorrHalf - 0.03f, BandTop + 0.05f, (AZ0 + AZ1) * 0.5f),
                new Vector3(0.05f, 0.07f, AZ1 - AZ0), island.AlertStrip);
            Box(root, "Strip_B_N", new Vector3((BX1 - CorrHalf) * 0.5f, BandTop + 0.05f, BZ1 - 0.03f),
                new Vector3(BX1 + CorrHalf, 0.07f, 0.05f), island.AlertStrip);
            Box(root, "Strip_B_S", new Vector3((CorrHalf + BX1) * 0.5f, BandTop + 0.05f, BZ0 + 0.03f),
                new Vector3(BX1 - CorrHalf, 0.07f, 0.05f), island.AlertStrip);
            Box(root, "Strip_C_N", new Vector3((CX0 + CX1) * 0.5f, BandTop + 0.05f, CZ1 - 0.03f),
                new Vector3(CX1 - CX0, 0.07f, 0.05f), island.AlertStrip);
            Box(root, "Strip_C_S", new Vector3((CX0 + CX1) * 0.5f, BandTop + 0.05f, CZ0 + 0.03f),
                new Vector3(CX1 - CX0, 0.07f, 0.05f), island.AlertStrip);
            Box(root, "Strip_C_E", new Vector3(CX1 - 0.03f, BandTop + 0.05f, (CZ0 + CZ1) * 0.5f),
                new Vector3(0.05f, 0.07f, CZ1 - CZ0), island.AlertStrip);

            for (int i = 0; i < 3; i++)
            {
                float y = BandTop + 1.15f + i * 1.15f;
                Box(root, "Streak_A_" + i, new Vector3(CorrHalf - 0.04f, y, (AZ0 + AZ1) * 0.5f),
                    new Vector3(0.05f, 0.045f, AZ1 - AZ0 - 0.3f), island.AlertStreak);
            }
            Box(root, "Streak_B", new Vector3((BX1 - CorrHalf) * 0.5f, BandTop + 2.4f, BZ1 - 0.04f),
                new Vector3(BX1 + CorrHalf, 0.045f, 0.05f), island.AlertStreak);
            Box(root, "Streak_C", new Vector3((CX0 + CX1) * 0.5f, BandTop + 3.0f, CZ1 - 0.04f),
                new Vector3(CX1 - CX0, 0.045f, 0.05f), island.AlertStreak);

            var alertPositions = new[]
            {
                new Vector3(0f, 5.2f, -8.0f), new Vector3(0f, 5.2f, -5.2f), new Vector3(0f, 5.2f, -2.4f),
                new Vector3(3.6f, 5.2f, 2.2f), new Vector3(CX0 + 2.4f, 5.6f, 2.0f), new Vector3(CX1 - 2.0f, 5.6f, 1.0f)
            };
            for (int i = 0; i < alertPositions.Length; i++)
            {
                var go = new GameObject("AlertLight_" + i);
                go.transform.SetParent(root, false);
                go.transform.localPosition = alertPositions[i];
                var l = go.AddComponent<Light>();
                l.type = LightType.Point;
                l.color = new Color(1f, 0.06f, 0.04f);
                l.range = 9f;
                l.intensity = 0f;
                l.shadows = LightShadows.None;
                island.AlertLights.Add(l);
                Box(root, "AlertHousing_" + i, alertPositions[i] + new Vector3(0f, 0.16f, 0f),
                    new Vector3(0.34f, 0.18f, 0.34f), dark);
            }

            // rule 1, corrected: cables hang from walls and ceilings, never from poles
            Cables(root, cable, metal, dark, accent);
            // props that do something
            Props(root, trim, dark, metal, accent, island.Practical);

            return island;
        }

        static void WallSeg(Transform root, string name, float x, float z0, float z1, Material mat)
        {
            Box(root, name, new Vector3(x, BandTop + (CorrHeight - BandTop) * 0.5f, (z0 + z1) * 0.5f),
                new Vector3(WallT, CorrHeight - BandTop, z1 - z0), mat);
        }

        static void Plates(Transform root, float x0, float x1, float z0, float z1, Material a, Material b)
        {
            const float step = 1.0f, gap = 0.055f;
            int nx = Mathf.Max(1, Mathf.FloorToInt((x1 - x0) / step));
            int nz = Mathf.Max(1, Mathf.FloorToInt((z1 - z0) / step));
            for (int i = 0; i < nx; i++)
            {
                for (int j = 0; j < nz; j++)
                {
                    float cx = x0 + (i + 0.5f) * (x1 - x0) / nx;
                    float cz = z0 + (j + 0.5f) * (z1 - z0) / nz;
                    Box(root, "Plate", new Vector3(cx, BandTop + 0.022f, cz),
                        new Vector3((x1 - x0) / nx - gap, 0.045f, (z1 - z0) / nz - gap),
                        ((i + j) % 2 == 0) ? a : b);
                }
            }
        }

        /// <summary>
        /// Cables on walls and ceilings: a tray on brackets, spans between adjacent walls, ceiling runs,
        /// drops to junction boxes, slack loops left hanging. Nothing stands on the floor.
        /// </summary>
        static void Cables(Transform root, Material cable, Material metal, Material dark, Material accent)
        {
            var rng = new System.Random(1122);

            Box(root, "Tray_A", new Vector3(CorrHalf - 0.16f, 7.15f, (AZ0 + AZ1) * 0.5f),
                new Vector3(0.1f, 0.12f, AZ1 - AZ0 - 0.4f), metal);
            for (int i = 0; i < 9; i++)
            {
                Box(root, "Tray_Bracket_" + i, new Vector3(CorrHalf - 0.09f, 7.15f, AZ0 + 0.6f + i * 1.1f),
                    new Vector3(0.22f, 0.06f, 0.06f), dark);
            }

            for (int i = 0; i < 3; i++)
            {
                float x = -0.62f + i * 0.62f;
                Box(root, "CeilRun_" + i, new Vector3(x, CorrHeight - 0.14f, (AZ0 + AZ1) * 0.5f),
                    new Vector3(0.06f, 0.06f, AZ1 - AZ0 - 0.2f), metal);
            }

            for (int i = 0; i < 7; i++)
            {
                float z = AZ0 + 0.7f + i * 1.25f;
                float yA = (z > -6.1f && z < -2.9f) ? LowHeight - 0.3f : CorrHeight - 0.5f;
                for (int k = 0; k < 3; k++)
                {
                    var a = new Vector3(CorrHalf - 0.12f, yA - k * 0.16f, z + (float)(rng.NextDouble() - 0.5) * 0.3f);
                    var b = new Vector3(-CorrHalf + 0.12f, yA - 0.22f - k * 0.14f, z + (float)(rng.NextDouble() - 0.5) * 0.3f);
                    Cable(root, "Span_" + i + "_" + k, a, b, 0.24f + (float)rng.NextDouble() * 0.22f, cable);
                }
            }

            for (int i = 0; i < 5; i++)
            {
                float z = AZ0 + 1.4f + i * 1.9f;
                float side = (i % 2 == 0) ? 1f : -1f;
                Box(root, "Junction_" + i, new Vector3(side * (CorrHalf - 0.12f), 6.05f, z),
                    new Vector3(0.22f, 0.34f, 0.28f), metal);
                Cable(root, "Drop_" + i, new Vector3(side * (CorrHalf - 0.5f), CorrHeight - 0.2f, z),
                    new Vector3(side * (CorrHalf - 0.14f), 6.24f, z), 0.12f, cable);
            }

            for (int i = 0; i < 5; i++)
            {
                float z = AZ0 + 1.1f + i * 1.9f;
                var top = new Vector3(-CorrHalf + 0.2f, CorrHeight - 0.45f, z);
                Cable(root, "Slack_" + i, top, top + new Vector3(0.22f, 0f, 0f), 0.85f, cable);
                Cable(root, "SlackB_" + i, top + new Vector3(0.22f, 0f, 0f), top + new Vector3(0.18f, -1.3f, 0.2f), 0.35f, cable);
            }

            for (int i = 0; i < 6; i++)
            {
                float z = AZ0 + 1.9f + i * 1.4f;
                var at = new Vector3((float)(rng.NextDouble() - 0.5) * 1.4f, CorrHeight - 0.95f, z);
                Box(root, "Hang_" + i, at, new Vector3(0.26f + (float)rng.NextDouble() * 0.22f,
                                                         0.22f + (float)rng.NextDouble() * 0.3f,
                                                         0.2f + (float)rng.NextDouble() * 0.2f), accent);
                Cable(root, "HangWire_" + i, at + new Vector3(0f, 0.12f, 0f), at + new Vector3(0.01f, 0.6f, 0.02f), 0f, cable);
            }
        }

        /// <summary>
        /// Props exist only where they do something: the ladder reaches a ceiling hatch, the crates sit under
        /// the service panel they were brought for, the spool feeds the tray above it, the drum sits on a drain.
        /// </summary>
        static void Props(Transform root, Material trim, Material dark, Material metal, Material accent, Material practical)
        {
            for (int i = 0; i < 2; i++)
            {
                Box(root, "Ladder_Rail_" + i, new Vector3(5.24f + i * 0.62f, 5.9f, 3.02f),
                    new Vector3(0.07f, 3.9f, 0.12f), metal);
            }
            for (int r = 0; r < 9; r++)
            {
                Box(root, "Ladder_Rung_" + r, new Vector3(5.55f, BandTop + 0.35f + r * 0.43f, 3.02f),
                    new Vector3(0.56f, 0.05f, 0.09f), metal);
            }

            Box(root, "ServicePanel", new Vector3(-CorrHalf + 0.05f, 5.6f, 0.2f), new Vector3(0.1f, 1.5f, 1.5f), trim);
            Box(root, "Crate_1", new Vector3(-0.72f, BandTop + 0.36f, 0.5f), new Vector3(0.78f, 0.72f, 0.78f), metal);
            Box(root, "Crate_2", new Vector3(-0.70f, BandTop + 1.05f, 0.46f), new Vector3(0.64f, 0.66f, 0.64f), dark);
            Box(root, "Toolbox", new Vector3(-0.70f, BandTop + 1.44f, 0.46f), new Vector3(0.44f, 0.16f, 0.3f), accent);

            var spool = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spool.name = "Spool";
            spool.transform.SetParent(root, false);
            spool.transform.localPosition = new Vector3(0.72f, BandTop + 0.58f, -7.2f);
            spool.transform.localScale = new Vector3(1.15f, 0.42f, 1.15f);
            spool.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            spool.GetComponent<MeshRenderer>().sharedMaterial = accent;
            _objects++;

            Box(root, "Drain", new Vector3(10.2f, BandTop + 0.01f, 4.6f), new Vector3(1.1f, 0.02f, 1.1f), dark);
            var drum = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            drum.name = "Drum";
            drum.transform.SetParent(root, false);
            drum.transform.localPosition = new Vector3(10.2f, BandTop + 0.48f, 4.6f);
            drum.transform.localScale = new Vector3(0.58f, 0.48f, 0.58f);
            drum.GetComponent<MeshRenderer>().sharedMaterial = metal;
            _objects++;

            Box(root, "Bench_Top", new Vector3(CX0 + 1.6f, BandTop + 0.92f, CZ0 + 1.1f), new Vector3(2.2f, 0.09f, 0.7f), metal);
            Box(root, "Bench_L1", new Vector3(CX0 + 0.6f, BandTop + 0.44f, CZ0 + 1.1f), new Vector3(0.09f, 0.88f, 0.64f), dark);
            Box(root, "Bench_R1", new Vector3(CX0 + 2.6f, BandTop + 0.44f, CZ0 + 1.1f), new Vector3(0.09f, 0.88f, 0.64f), dark);
            Box(root, "ToolBoard", new Vector3(CX0 + 1.6f, BandTop + 1.75f, CZ0 + 0.08f), new Vector3(1.9f, 0.85f, 0.08f), trim);
            Box(root, "ToolBoard_Lamp", new Vector3(CX0 + 1.6f, BandTop + 2.24f, CZ0 + 0.12f), new Vector3(1.5f, 0.06f, 0.1f), practical);
        }

        // ---------------------------------------------------------------- alert behaviour

        /// <summary>
        /// The transition she asked to see: normal low light, then the structure goes red. The wall base comes
        /// up first and stays solid, the streaks light and pulse, and every red light in the wing blinks on an
        /// alternating phase. level ramps the alert; t drives the blink, so a still is made by choosing both.
        /// </summary>
        static void ApplyAlert(Island island, float level, float t)
        {
            float blink = Mathf.Clamp01(Mathf.Sin(t * Mathf.PI * 2f * 1.45f) * 2.2f);
            float blinkPhase = Mathf.Clamp01(Mathf.Sin((t + 0.34f) * Mathf.PI * 2f * 1.45f) * 2.2f);

            SetEmission(island.Practical, new Color(1f, 0.74f, 0.46f), Mathf.Lerp(0.55f, 0.10f, level));
            for (int i = 0; i < island.PracticalLights.Count; i++)
            {
                island.PracticalLights[i].intensity = Mathf.Lerp(1.3f, 0.25f, level);
            }

            SetEmission(island.AlertStrip, Color.Lerp(new Color(0.05f, 0.004f, 0.003f), new Color(1f, 0.06f, 0.04f), level),
                        0.2f + level * 5.2f);
            SetEmission(island.AlertStreak, Color.Lerp(new Color(0.03f, 0.003f, 0.002f), new Color(1f, 0.10f, 0.055f), level),
                        0.15f + level * (1.2f + 3.4f * Mathf.Max(blink, blinkPhase)));

            for (int i = 0; i < island.AlertLights.Count; i++)
            {
                float phase = (i % 2 == 0) ? blink : blinkPhase;
                island.AlertLights[i].intensity = level * (0.6f + 4.6f * phase);
                island.AlertLights[i].range = 8f + level * 3f;
            }
        }

        static void SetEmission(Material m, Color color, float intensity)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * intensity);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }

        // ---------------------------------------------------------------- cameras

        static (Vector3 pos, Vector3 look) Cam(string name)
        {
            switch (name)
            {
                case "corridor_turn":
                    // stand back in the corridor so the T is revealed: the east branch comes into view
                    // past the corner of corridor A's east wall
                    return (new Vector3(0.0f, BandTop + 1.6f, -1.5f), new Vector3(1.8f, BandTop + 1.55f, 3.6f));
                case "chamber":
                    return (new Vector3(CX0 + 0.9f, BandTop + 1.6f, 0.6f), new Vector3(CX1, BandTop + 1.5f, 3.4f));
                case "alcove":
                    return (new Vector3(1.05f, BandTop + 1.6f, -3.5f), new Vector3(-2.9f, BandTop + 1.45f, -3.5f));
                default:
                    return (new Vector3(-0.1f, BandTop + 1.6f, AZ0 + 0.9f), new Vector3(0.2f, BandTop + 1.62f, AZ1 + 1.5f));
            }
        }

        static void Capture(Camera cam, (Vector3 pos, Vector3 look) shot, string name, int w, int h, string pathOverride = null)
        {
            cam.transform.position = shot.pos;
            cam.transform.rotation = Quaternion.LookRotation((shot.look - shot.pos).normalized, Vector3.up);

            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);

            var previous = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            cam.targetTexture = null;
            RenderTexture.active = previous;

            var path = pathOverride ?? (ShotDir + "/" + name + ".png");
            File.WriteAllBytes(path, tex.EncodeToPNG());
            if (pathOverride == null) _shots.Add(path);

            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }

        static void WriteSummary()
        {
            var sb = new StringBuilder();
            sb.Append("{\n  \"scene\": \"").Append(ScenePath).Append("\",\n");
            sb.Append("  \"objects\": ").Append(_objects).Append(",\n");
            sb.Append("  \"stills\": ").Append(_shots.Count).Append(",\n");
            sb.Append("  \"clip_frames\": ").Append(ClipFrames).Append(",\n");
            sb.Append("  \"clip_seconds\": ").Append(ClipSeconds).Append(",\n");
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
            var m = Lit(name, color * 0.25f, 0.0f, 0.35f);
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
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;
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
            line.widthMultiplier = 0.026f;
            line.numCapVertices = 2;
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
