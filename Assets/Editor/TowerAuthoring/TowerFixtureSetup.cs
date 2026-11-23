using System;
using System.Collections.Generic;
using System.IO;
using ActionAdventure.Player;
using ActionAdventure.TowerAuthoring;
using ActionAdventure.Traversal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    /// <summary>
    /// Owns the disposable fixture catalog: corridor parts, their authored sockets, their alert
    /// fixtures, and the cable profiles the section builder composes. Regenerating this folder is a
    /// deliberate menu action; section recipes and scenes are rebuilt from it afterwards.
    /// </summary>
    public static class TowerFixtureSetup
    {
        const string Dir = TowerRecipeIO.Base + "/Fixtures";
        const string StylePath = Dir + "/ValidationStyle.asset";
        const string AlertPath = Dir + "/TowerAlertProfile.asset";
        const string ReferenceMaterials = "Assets/_Project/Materials/LookTest/";
        const string EmissivePath = ReferenceMaterials + "A_Emissive.mat";
        const string SpanProfilePath = Dir + "/CableSpan.asset";
        const string TrayProfilePath = Dir + "/CableTrayBend.asset";
        const string LoopProfilePath = Dir + "/CableReturnLoop.asset";
        const string HangingBoxPath = Dir + "/hanging-box.prefab";
        const float Width = 2.4f;
        const float Wall = .14f;
        const float Slab = .18f;
        const float StraightLength = 4f;
        const int CatalogRevision = 2;

        [MenuItem("Action Adventure/Tower Authoring/Create Validation Section")]
        public static void CreateValidationSection()
        {
            if (SceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Save or revert the active scene before creating the validation section.");
            EnsureAssets();
            var section = TowerRecipeIO.SectionById("validation-section");
            var loaded = TowerRecipeIO.Load(section.recipe);
            UpgradeRecipe(section.recipe, loaded.json);
            loaded = TowerRecipeIO.Load(section.recipe);
            if (File.Exists(section.scene))
            {
                BuildExisting(section, loaded.revision);
                return;
            }
            var build = TowerSectionService.Run("build", section.recipe, loaded.revision, section.scene, createOnly: true, openTarget: true);
            if (!build.ok) throw new InvalidOperationException(TowerRecipeIO.Format(build));
            Debug.Log(TowerRecipeIO.Format(build));
            var blueprint = TowerSectionService.Run("export", section.recipe, loaded.revision, svg: TowerRecipeIO.OutputDir + section.id + ".svg");
            if (blueprint.ok) Debug.Log(TowerRecipeIO.Format(blueprint));
            else Debug.LogError(TowerRecipeIO.Format(blueprint));
        }

        /// <summary>Regenerates the fixture catalog, upgrades every recipe, and rebuilds every registered scene.</summary>
        [MenuItem("Action Adventure/Tower Authoring/Rebuild Fixtures And Sections")]
        public static void RebuildEverything()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
            if (SceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Save or revert the active scene first.");
            EnsureAssets();
            foreach (var section in TowerRecipeIO.Sections)
            {
                if (!File.Exists(section.recipe)) continue;
                var loaded = TowerRecipeIO.Load(section.recipe);
                UpgradeRecipe(section.recipe, loaded.json);
                loaded = TowerRecipeIO.Load(section.recipe);
                BuildExisting(section, loaded.revision);
                var blueprint = TowerSectionService.Run("export", section.recipe, loaded.revision, svg: TowerRecipeIO.OutputDir + section.id + ".svg");
                if (!blueprint.ok) throw new InvalidOperationException(TowerRecipeIO.Format(blueprint));
            }
        }

        [MenuItem("Action Adventure/Tower Authoring/Rebuild Active Section")]
        static void RebuildActive()
        {
            var section = TowerRecipeIO.SectionForScene(SceneManager.GetActiveScene().path);
            if (section == null) throw new InvalidOperationException("Open a registered section scene first.");
            var loaded = TowerRecipeIO.Load(section.recipe);
            BuildExisting(section, loaded.revision);
        }

        static void BuildExisting(TowerSectionTarget section, string revision)
        {
            if (!File.Exists(section.scene))
            {
                Isolate(section);
                var created = TowerSectionService.Run("build", section.recipe, revision, section.scene, createOnly: true, openTarget: true);
                if (!created.ok) throw new InvalidOperationException(TowerRecipeIO.Format(created));
                return;
            }
            var scene = SceneManager.GetSceneByPath(section.scene);
            if (!scene.IsValid() || !scene.isLoaded) scene = EditorSceneManager.OpenScene(section.scene, OpenSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            Isolate(section);
            var build = TowerSectionService.Run("build", section.recipe, revision, section.scene, openTarget: true);
            if (!build.ok) throw new InvalidOperationException(TowerRecipeIO.Format(build));
            Debug.Log(TowerRecipeIO.Format(build));
        }

        static void Isolate(TowerSectionTarget keep)
        {
            if (SceneManager.sceneCount <= 1) return;
            foreach (var other in TowerRecipeIO.Sections)
            {
                if (other.id == keep.id) continue;
                var scene = SceneManager.GetSceneByPath(other.scene);
                if (scene.IsValid() && scene.isLoaded && !scene.isDirty && SceneManager.sceneCount > 1) EditorSceneManager.CloseScene(scene, true);
            }
        }

        static void UpgradeRecipe(string path, string json)
        {
            var recipe = TowerRecipeIO.Parse(json);
            if (recipe.schemaVersion == 2 && recipe.catalogRevision == CatalogRevision) return;
            recipe.schemaVersion = 2;
            recipe.catalogRevision = CatalogRevision;
            if (recipe.sectionId == "validation-section" && (recipe.cables == null || recipe.cables.Count == 0))
            {
                recipe.cables = new List<CableSpec>
                {
                    new CableSpec { id = "span-01", profile = "asymmetric-span", auto = true, seed = 11,
                        attachments = new List<CableAttachmentSpec> { new CableAttachmentSpec { id = "box-01", kind = "hanging-box", t = .48f } } },
                    new CableSpec { id = "span-02", profile = "asymmetric-span", auto = true, seed = 23 },
                    new CableSpec { id = "tray-01", profile = "tray-bend", auto = true, seed = 31 },
                    new CableSpec { id = "loop-01", profile = "return-loop", auto = true, seed = 41 }
                };
            }
            var loaded = TowerRecipeIO.Load(path);
            TowerRecipeIO.Save(path, TowerRecipeIO.Format(recipe), loaded.revision);
            AssetDatabase.ImportAsset(path);
        }

        static T Require<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path)
            ?? throw new IOException("Missing asset: " + path);

        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static Material LoadOrCreateEmissive()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(EmissivePath);
            if (material != null) return material;
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new IOException("URP Lit shader missing.");
            material = new Material(shader) { name = "A_Emissive" };
            material.SetColor("_BaseColor", new Color(.035f, .038f, .045f, 1f));
            material.SetColor("_EmissionColor", new Color(1f, .62f, .3f, 1f));
            material.SetFloat("_Metallic", .2f);
            material.SetFloat("_Smoothness", .3f);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            AssetDatabase.CreateAsset(material, EmissivePath);
            return material;
        }

        static void EnsureAssets()
        {
            TowerRecipeIO.CheckLinks(Dir);
            if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder(TowerRecipeIO.Base, "Fixtures");
            var movement = Require<MovementProfile>("Assets/_Project/Data/MovementProfile.asset");
            var body = Require<Material>(ReferenceMaterials + "A_Body.mat");
            var trim = Require<Material>(ReferenceMaterials + "A_Trim.mat");
            var panel = Require<Material>(ReferenceMaterials + "A_Plate.mat");
            var alternate = Require<Material>(ReferenceMaterials + "A_PlateB.mat");
            var metal = Require<Material>(ReferenceMaterials + "A_Metal.mat");
            var cable = Require<Material>(ReferenceMaterials + "Cable_A_structural_mass.mat");
            var emissive = LoadOrCreateEmissive();

            var style = LoadOrCreate<TowerSectionStyle>(StylePath);
            style.styleId = "tower-dark-structure";
            style.baselineWidth = Width;
            style.body = body; style.trim = trim; style.panel = panel; style.alternatePanel = alternate; style.metal = metal;
            EditorUtility.SetDirty(style);

            var alert = LoadOrCreate<TowerAlertProfile>(AlertPath);
            alert.profileId = "tower-alert";
            alert.alertColor = new Color(1f, .10f, .05f, 1f);
            alert.calmStrip = .30f; alert.calmStreak = .08f; alert.calmLampLens = .45f; alert.calmService = .18f;
            alert.alertStrip = 2.0f; alert.alertStreak = 3.2f; alert.alertLampLens = 1.5f; alert.alertService = 1.0f;
            alert.alertLightScale = 1.2f;
            alert.searchStrip = 1.4f; alert.searchSeconds = .9f; alert.transitionSeconds = .7f;
            alert.blinkHz = 1.45f; alert.pulseDepth = .5f; alert.alternatePhase = true;
            EditorUtility.SetDirty(alert);

            var span = LoadOrCreate<TowerCableProfile>(SpanProfilePath);
            span.profileId = "asymmetric-span"; span.family = TowerCableFamily.AsymmetricSpan; span.radius = .022f; span.sag = .55f;
            span.mountDropM = .16f; span.lateralJitterM = .08f; span.maxSpanM = 14f; span.budgetPerMetre = 1.2f;
            EditorUtility.SetDirty(span);
            var tray = LoadOrCreate<TowerCableProfile>(TrayProfilePath);
            tray.profileId = "tray-bend"; tray.family = TowerCableFamily.TrayBend; tray.radius = .03f; tray.sag = .10f;
            tray.mountDropM = .05f; tray.lateralJitterM = .04f; tray.maxSpanM = 10f; tray.budgetPerMetre = .9f;
            EditorUtility.SetDirty(tray);
            var loop = LoadOrCreate<TowerCableProfile>(LoopProfilePath);
            loop.profileId = "return-loop"; loop.family = TowerCableFamily.ReturnLoop; loop.radius = .02f; loop.sag = .42f;
            loop.mountDropM = .14f; loop.lateralJitterM = .05f; loop.maxSpanM = 9f; loop.budgetPerMetre = .9f;
            EditorUtility.SetDirty(loop);

            var hanging = BuildHangingBox(metal);
            var catalog = AssetDatabase.LoadAssetAtPath<TowerSectionCatalog>(TowerRecipeIO.Catalog);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<TowerSectionCatalog>();
                AssetDatabase.CreateAsset(catalog, TowerRecipeIO.Catalog);
            }
            catalog.catalogId = "tower-fixtures";
            catalog.revision = CatalogRevision;
            catalog.movement = movement;
            catalog.style = style;
            catalog.alertProfile = alert;
            catalog.cableProfiles = new[] { span, tray, loop };
            catalog.cableMaterial = cable;
            catalog.hangingBox = hanging;
            catalog.fixtureEmissive = emissive;

            var stage = EditorSceneManager.NewPreviewScene();
            try
            {
                var height = Mathf.Max(2.3f, movement.standHeight + .45f);
                catalog.parts = new[]
                {
                    BuildPart("corridor-straight", 0, stage, style, emissive, metal, height),
                    BuildPart("corridor-straight-ribbed", 0, stage, style, emissive, metal, height),
                    BuildPart("corridor-corner", 1, stage, style, emissive, metal, height),
                    BuildPart("room-recess", 2, stage, style, emissive, metal, height),
                    BuildPart("terrace-deck", 3, stage, style, emissive, metal, height),
                };
            }
            finally { EditorSceneManager.ClosePreviewScene(stage); }
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
        }

        static GameObject BuildHangingBox(Material metal)
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(HangingBoxPath);
            var stage = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = EditorUtility.CreateGameObjectWithHideFlags("hanging-box", HideFlags.None);
                SceneManager.MoveGameObjectToScene(root, stage);
                var connector = Child(root.transform, "Connector");
                connector.localPosition = new Vector3(0f, .21f, 0f);
                var shell = Box(root.transform, "Shell", new Vector3(0f, 0f, 0f), new Vector3(.32f, .40f, .26f), metal, true);
                shell.name = "Shell";
                var lens = Box(root.transform, "Lens", new Vector3(0f, -.06f, .14f), new Vector3(.18f, .06f, .02f), metal, false);
                lens.name = "Lens";
                var saved = PrefabUtility.SaveAsPrefabAsset(root, HangingBoxPath);
                Object.DestroyImmediate(root);
                if (saved == null) throw new IOException("Could not save hanging box prefab.");
                return saved ?? existing;
            }
            finally { EditorSceneManager.ClosePreviewScene(stage); }
        }

        static TowerPartDefinition BuildPart(string id, int shape, Scene stage, TowerSectionStyle style, Material emissive, Material metal, float height)
        {
            var path = $"{Dir}/{id}.prefab";
            var root = EditorUtility.CreateGameObjectWithHideFlags(id, HideFlags.None);
            SceneManager.MoveGameObjectToScene(root, stage);
            var structure = Child(root.transform, "Structure");
            var detail = Child(root.transform, "Detail");
            var fixtures = Child(root.transform, "Fixtures");
            var ports = Child(root.transform, "Ports");
            var mounts = Child(root.transform, "Mounts");
            var part = new TowerPartDefinition { id = id };
            var half = Width * .5f;
            if (shape == 3) height = 4.2f;
            if (shape == 0)
            {
                Deck(-half, half, 0, StraightLength);
                Side(-half, 0, StraightLength); Side(half, 0, StraightLength);
                part.ports = new[] { Port("in", 0, 0, 180), Port("out", 0, StraightLength, 0) };
                part.lanes = new[] { Lane("in", "out") };
                part.occupied = Occupied(-half - Wall, half + Wall, 0, StraightLength);
                part.mounts = new[]
                {
                    WallBracket("wall-bracket", -half, height - .31f, 2f), CeilingBracket("ceiling-bracket", 0, height - .14f, 2f),
                    WallMount("wall-left-low", -half, .95f, StraightLength * .35f), WallMount("wall-left-high", -half, 1.85f, StraightLength * .65f),
                    WallMount("wall-right-low", half, .95f, StraightLength * .65f), WallMount("wall-right-high", half, 1.85f, StraightLength * .35f),
                    CeilingMount("ceiling-front", 0, StraightLength * .2f, height), CeilingMount("ceiling-back", 0, StraightLength * .8f, height),
                    TrayMount("tray-left", -half + .24f, StraightLength * .5f, height)
                };
                Fixtures(0, fixtures, emissive, metal, height, half, StraightLength);
                if (id.EndsWith("ribbed", StringComparison.Ordinal))
                    Box(detail, "Header rib", new Vector3(0, height - .035f, 1.25f), new Vector3(Width, .07f, .18f), style.metal, false);
            }
            else if (shape == 1)
            {
                Deck(-half, half, 0, Width);
                Side(-half, 0, Width);
                Across(-half - Wall, half, Width);
                part.ports = new[] { Port("in", 0, 0, 180), Port("out", half, half, 90) };
                part.lanes = new[] { Lane("in", "out", new Vector3(0, 0, half)) };
                part.occupied = Occupied(-half - Wall, half, 0, Width + Wall);
                part.mounts = new[]
                {
                    WallMount("wall-left-low", -half, .95f, Width * .45f), WallMount("wall-left-high", -half, 1.85f, Width * .75f),
                    WallMount("wall-back-low", -half * .5f, .95f, Width), WallMount("wall-back-high", -half * .5f, 1.85f, Width),
                    CeilingMount("ceiling-front", 0, Width * .3f, height), CeilingMount("ceiling-back", 0, Width * .7f, height),
                    CeilingBracket("ceiling-bracket", 0, height - .14f, Width * .5f)
                };
                Fixtures(1, fixtures, emissive, metal, height, half, Width);
            }
            else if (shape == 2)
            {
                const float roomHalf = 1.7f, roomEnd = 5f, recessStart = 2f, recessEnd = 3.55f, recessSide = 3.25f;
                const float recessCenter = (recessStart + recessEnd) * .5f;
                Deck(-roomHalf, roomHalf, 0, roomEnd);
                Deck(roomHalf, recessSide, recessStart, recessEnd);
                Side(-roomHalf, 0, roomEnd);
                Side(roomHalf, 0, recessStart); Side(roomHalf, recessEnd, roomEnd);
                Side(recessSide, recessStart - Wall, recessEnd + Wall);
                Across(roomHalf, recessSide, recessStart, -1); Across(roomHalf, recessSide, recessEnd);
                Across(-roomHalf - Wall, roomHalf + Wall, roomEnd);
                Across(-roomHalf, -half, 0); Across(half, roomHalf, 0);
                Box(structure, "Service ledge", new Vector3(1.0f, .6f, 4.2f), new Vector3(1.2f, 1.2f, 1.2f), style.trim);
                part.mantles = new[]
                {
                    new TowerMantle
                    {
                        id = "ledge", volumeCenter = new Vector3(1.0f, .6f, 3.55f), volumeSize = new Vector3(1.2f, 1.2f, .12f),
                        exitPoint = new Vector3(1.0f, 1.2f, 4.2f), localNormal = new Vector3(0f, 0f, -1f),
                        reach = 1.9f, bandLow = -.2f, bandHigh = 1.2f, duration = .5f,
                        style = MantleStyle.PullUp, usableFrom = MantleSource.Any
                    }
                };
                part.ports = new[] { Port("in", 0, 0, 180), Port("hide", 2.8f, recessCenter, 90, true) };
                part.lanes = new[] { Lane("in", "hide", new Vector3(0, 0, recessCenter)) };
                part.occupied = Occupied(-roomHalf - Wall, recessSide + Wall, 0, roomEnd + Wall);
                part.mounts = new[]
                {
                    WallBracket("wall-bracket", -roomHalf, height - .31f, 3f), CeilingBracket("ceiling-bracket", 0, height - .14f, 1.6f),
                    WallMount("wall-left-low", -roomHalf, .95f, 1.4f), WallMount("wall-left-high", -roomHalf, 1.85f, 2.6f),
                    WallMount("wall-right-low", roomHalf, .95f, .8f), WallMount("wall-right-high", roomHalf, 1.85f, 1.8f),
                    CeilingMount("ceiling-front", 0, 1.2f, height), CeilingMount("ceiling-back", 0, 3.6f, height),
                    TrayMount("tray-left", -roomHalf + .24f, 2.2f, height)
                };
                Fixtures(2, fixtures, emissive, metal, height, roomHalf, roomEnd);
            }
            else
            {
                const float terraceHalf = 4f, terraceEnd = 8f;
                Deck(-terraceHalf, terraceHalf, 0, terraceEnd, false);
                Side(-terraceHalf, 0, terraceEnd);
                Across(-terraceHalf, -1.2f, terraceEnd);
                Across(1.2f, terraceHalf, terraceEnd);
                Box(structure, "Door lintel", new Vector3(0f, 3.25f, terraceEnd + Wall * .5f), new Vector3(2.4f, 1.9f, Wall), style.body);
                Box(structure, "Parapet", new Vector3(terraceHalf - .08f, .55f, terraceEnd * .5f), new Vector3(.16f, 1.1f, terraceEnd), style.trim);
                part.ports = new[] { Port("in", 0, 0, 180), Port("out", 0, terraceEnd, 0) };
                part.ports[0].height = 2.3f; part.ports[1].height = 2.3f;
                part.lanes = new[] { Lane("in", "out", new Vector3(0, 0, terraceEnd * .5f)) };
                part.occupied = Occupied(-terraceHalf - Wall, terraceHalf + Wall, 0, terraceEnd + Wall);
                part.mounts = new[]
                {
                    WallMount("wall-left-low", -terraceHalf, .95f, 2f), WallMount("wall-left-high", -terraceHalf, 1.85f, 5.5f),
                    WallMount("wall-back-low", -2.6f, .95f, terraceEnd), WallMount("wall-back-high", -2.6f, 1.85f, terraceEnd),
                    TrayMount("tray-left", -terraceHalf + .24f, 4f, height)
                };
                TerraceFixtures(fixtures, emissive, metal, terraceHalf, terraceEnd, height);
            }
            part.prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            if (part.prefab == null) throw new IOException("Could not save prefab " + path);
            part.dependencyHash = AssetDatabase.GetAssetDependencyHash(path).ToString();
            return part;

            Bounds Occupied(float x0, float x1, float z0, float z1)
            {
                var bounds = new Bounds();
                bounds.SetMinMax(new Vector3(x0, -Slab, z0), new Vector3(x1, height + Slab, z1));
                return bounds;
            }

            TowerPort Port(string key, float x, float z, float yaw, bool inside = false)
            {
                var pose = Child(ports, key);
                pose.localPosition = new Vector3(x, 0, z);
                pose.localRotation = Quaternion.Euler(0, yaw, 0);
                return new TowerPort { id = key, kind = "walk", width = inside ? 1.55f : Width, height = height, internalOnly = inside };
            }

            void Deck(float x0, float x1, float z0, float z1, bool withCeiling = true)
            {
                float x = (x0 + x1) * .5f, z = (z0 + z1) * .5f;
                Box(structure, "Deck slab", new Vector3(x, -Slab * .5f, z), new Vector3(x1 - x0, Slab, z1 - z0), style.body);
                if (withCeiling) Box(structure, "Ceiling slab", new Vector3(x, height + Slab * .5f, z), new Vector3(x1 - x0, Slab, z1 - z0), style.body);
                int nx = Mathf.CeilToInt((x1 - x0) / .8f), nz = Mathf.CeilToInt((z1 - z0) / .95f);
                float w = (x1 - x0) / nx, d = (z1 - z0) / nz;
                for (int ix = 0; ix < nx; ix++) for (int iz = 0; iz < nz; iz++)
                    Box(detail, $"Inset panel {ix}-{iz}", new Vector3(x0 + (ix + .5f) * w, 0, z0 + (iz + .5f) * d),
                        new Vector3(w - .025f, .012f, d - .025f), (ix + iz) % 2 == 0 ? style.panel : style.alternatePanel, false);
            }

            void Side(float x, float z0, float z1)
            {
                float side = x < 0 ? -1 : 1;
                var center = new Vector3(x + side * Wall * .5f, height * .5f, (z0 + z1) * .5f);
                Box(structure, "Wall web", center, new Vector3(Wall, height, z1 - z0), style.body);
                Box(detail, "Wall base", new Vector3(x - side * .014f, .075f, center.z), new Vector3(.028f, .15f, z1 - z0), style.trim, false);
            }

            void Across(float x0, float x1, float z, float side = 1)
            {
                var center = new Vector3((x0 + x1) * .5f, height * .5f, z + side * Wall * .5f);
                Box(structure, "Wall return", center, new Vector3(x1 - x0, height, Wall), style.body);
            }

            TowerMount WallBracket(string name, float x, float y, float z)
            {
                Box(structure, "Bolted wall mount", new Vector3(x + .055f, y, z), new Vector3(.11f, .22f, .28f), style.metal);
                return Mount(name, "wall", new Vector3(x + .11f, y, z), Quaternion.LookRotation(Vector3.right), new Vector2(.28f, .22f));
            }

            TowerMount CeilingBracket(string name, float x, float y, float z)
            {
                Box(structure, "Ceiling cleat", new Vector3(x, y + .07f, z), new Vector3(.34f, .14f, .24f), style.metal);
                return Mount(name, "ceiling", new Vector3(x, y, z), Quaternion.LookRotation(Vector3.down, Vector3.forward), new Vector2(.34f, .24f));
            }

            TowerMount WallMount(string name, float x, float y, float z)
            {
                var side = x < 0 ? 1f : -1f;
                Box(structure, "Wall anchor " + name, new Vector3(x + side * .06f, y, z), new Vector3(.10f, .10f, .10f), style.metal);
                return Mount(name, "wall", new Vector3(x + side * .11f, y, z), Quaternion.LookRotation(Vector3.right * side), new Vector2(.10f, .10f));
            }

            TowerMount CeilingMount(string name, float x, float z, float ceiling)
            {
                Box(structure, "Ceiling anchor " + name, new Vector3(x, ceiling - .05f, z), new Vector3(.16f, .10f, .16f), style.metal);
                return Mount(name, "ceiling", new Vector3(x, ceiling - .11f, z), Quaternion.LookRotation(Vector3.down, Vector3.forward), new Vector2(.16f, .16f));
            }

            TowerMount TrayMount(string name, float x, float z, float ceiling)
            {
                Box(structure, "Tray bracket " + name, new Vector3(x, ceiling - .34f, z), new Vector3(.10f, .06f, .34f), style.metal);
                return Mount(name, "tray", new Vector3(x, ceiling - .37f, z), Quaternion.LookRotation(Vector3.down, Vector3.forward), new Vector2(.10f, .34f));
            }

            TowerMount Mount(string name, string kind, Vector3 point, Quaternion rotation, Vector2 footprint)
            {
                var socket = Child(mounts, name);
                socket.localPosition = point;
                socket.localRotation = rotation;
                return new TowerMount { id = name, kind = kind, footprint = footprint };
            }

            void Fixtures(int shapeId, Transform parent, Material emissiveMaterial, Material metalMaterial, float ceiling, float halfWidth, float length)
            {
                var stripHeight = .16f;
                // Floor line: solid red during pursuit, every wall base.
                Fixture("Strip Left", TowerFixtureCategory.WallBaseStrip, parent, new Vector3(-halfWidth + .015f, stripHeight * .5f, length * .5f),
                    new Vector3(.03f, stripHeight, length - .12f), emissiveMaterial, -1);
                if (shapeId != 1)
                    Fixture("Strip Right", TowerFixtureCategory.WallBaseStrip, parent, new Vector3(halfWidth - .015f, stripHeight * .5f, length * .5f),
                        new Vector3(.03f, stripHeight, length - .12f), emissiveMaterial, -1);
                // Three streaks per wall run; alternating phase makes the structure ripple.
                for (int i = 0; i < 3; i++)
                    Fixture("Streak " + (i + 1), TowerFixtureCategory.Streak, parent,
                        new Vector3(-halfWidth + .02f, 1.05f + i * .26f, length * .5f + (i - 1) * .55f),
                        new Vector3(.022f, .045f, Mathf.Min(length * .55f, 2.2f)), emissiveMaterial, i);

                var lamp = new GameObject("Work Lamp Light");
                lamp.transform.SetParent(parent, false);
                lamp.transform.localPosition = new Vector3(0f, ceiling - .22f, length * .5f);
                var light = lamp.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 6.5f;
                light.intensity = 1.45f;
                light.color = new Color(1f, .72f, .46f);
                light.shadows = LightShadows.None;
                light.lightmapBakeType = LightmapBakeType.Realtime;

                var housing = Fixture("Work Lamp", TowerFixtureCategory.WorkLamp, parent,
                    new Vector3(0f, ceiling - .09f, length * .5f), new Vector3(.24f, .10f, .34f), metalMaterial, -1);
                var binding = housing.GetComponent<TowerFixtureBinding>();
                binding.lights = new[] { light };
                var lens = Fixture("Work Lamp Lens", TowerFixtureCategory.EmissiveLens, parent,
                    new Vector3(0f, ceiling - .155f, length * .5f), new Vector3(.18f, .025f, .26f), emissiveMaterial, -1);
                lens.GetComponent<TowerFixtureBinding>().lights = new[] { light };

                var serviceX = shapeId == 1 ? -halfWidth + .05f : halfWidth - .05f;
                var serviceZ = shapeId == 1 ? length * .75f : Mathf.Min(1.2f, length * .3f);
                Fixture("Service Indicator", TowerFixtureCategory.ServiceIndicator, parent,
                    new Vector3(serviceX, 1.48f, serviceZ), new Vector3(.035f, .09f, .14f), emissiveMaterial, 1);
            }

            void TerraceFixtures(Transform parent, Material emissiveMaterial, Material metalMaterial, float halfWidth, float length, float ceiling)
            {
                Fixture("Strip Left", TowerFixtureCategory.WallBaseStrip, parent, new Vector3(-halfWidth + .015f, .08f, length * .5f),
                    new Vector3(.03f, .16f, length - .12f), emissiveMaterial, -1);
                Fixture("Strip Back Left", TowerFixtureCategory.WallBaseStrip, parent, new Vector3(-2.6f, .08f, length - .015f),
                    new Vector3(2.8f, .16f, .03f), emissiveMaterial, -1);
                Fixture("Strip Back Right", TowerFixtureCategory.WallBaseStrip, parent, new Vector3(2.6f, .08f, length - .015f),
                    new Vector3(2.8f, .16f, .03f), emissiveMaterial, -1);
                for (int i = 0; i < 3; i++)
                    Fixture("Streak " + (i + 1), TowerFixtureCategory.Streak, parent,
                        new Vector3(-halfWidth + .02f, 1.15f + i * .30f, 2.2f + i * 2.0f),
                        new Vector3(.022f, .05f, 1.8f), emissiveMaterial, i);

                var lamp = new GameObject("Work Lamp Light");
                lamp.transform.SetParent(parent, false);
                lamp.transform.localPosition = new Vector3(-halfWidth + .55f, 2.55f, length * .5f);
                var light = lamp.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 9f;
                light.intensity = 1.8f;
                light.color = new Color(1f, .72f, .46f);
                light.shadows = LightShadows.None;
                light.lightmapBakeType = LightmapBakeType.Realtime;

                var housing = Fixture("Work Lamp", TowerFixtureCategory.WorkLamp, parent,
                    new Vector3(-halfWidth + .22f, 2.62f, length * .5f), new Vector3(.16f, .30f, .24f), metalMaterial, -1);
                housing.GetComponent<TowerFixtureBinding>().lights = new[] { light };
                var lens = Fixture("Work Lamp Lens", TowerFixtureCategory.EmissiveLens, parent,
                    new Vector3(-halfWidth + .31f, 2.52f, length * .5f), new Vector3(.025f, .16f, .20f), emissiveMaterial, -1);
                lens.GetComponent<TowerFixtureBinding>().lights = new[] { light };
                Fixture("Service Indicator", TowerFixtureCategory.ServiceIndicator, parent,
                    new Vector3(-halfWidth + .05f, 1.55f, length - .9f), new Vector3(.035f, .09f, .14f), emissiveMaterial, 1);
            }

            GameObject Fixture(string name, TowerFixtureCategory category, Transform parent, Vector3 center, Vector3 size, Material material, int streak)
            {
                var node = Box(parent, name, center, size, material, false);
                var binding = node.AddComponent<TowerFixtureBinding>();
                binding.category = category;
                binding.streakIndex = streak;
                binding.renderers = new[] { node.GetComponent<Renderer>() };
                binding.emissionSlots = new[] { 0 };
                binding.lights = new Light[0];
                return node;
            }
        }

        static TowerLane Lane(string from, string to, params Vector3[] via) => new TowerLane { from = from, to = to, via = via };

        static Transform Child(Transform parent, string name) => EditorUtility.CreateGameObjectWithHideFlags(name, HideFlags.None).transform.AttachTo(parent);

        static Transform AttachTo(this Transform child, Transform parent)
        {
            if (child.gameObject.scene != parent.gameObject.scene)
                SceneManager.MoveGameObjectToScene(child.gameObject, parent.gameObject.scene);
            child.SetParent(parent, false);
            return child;
        }

        static GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, Material material, bool solid = true)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.AttachTo(parent);
            box.transform.localPosition = center;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (!solid) Object.DestroyImmediate(box.GetComponent<BoxCollider>());
            return box;
        }
    }
}
