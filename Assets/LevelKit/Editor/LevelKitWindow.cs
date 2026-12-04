using System;
using System.Collections.Generic;
using System.Linq;
using ActionAdventure.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ActionAdventure.LevelKit.Editor
{
    internal sealed class LevelKitWindow : EditorWindow
    {
        enum CatalogAccess { Playable, SceneryOnly, Prototype }
        static readonly string[] Groups = { "All groups", "Shell", "Routes", "Props", "Gameplay" };
        static readonly string[] AccessLabels = { "All access", "Playable", "Scenery only", "Prototype" };
        static readonly int[] Widths = { 1, 2, 4, 6 };
        static readonly float[] Heights = { 2.5f, 3.5f, 5f };
        static readonly string[] WidthLabels = { "1 m", "2 m", "4 m", "6 m" };
        static readonly string[] HeightLabels = { "2.5 m", "3.5 m", "5 m" };
        static readonly string[] CatalogOrders = { "Kit order", "Name A–Z" };
        static readonly string[] WidthFilters = new[] { "All widths" }.Concat(WidthLabels).ToArray();
        static readonly string[] HeightFilters = new[] { "All heights" }.Concat(HeightLabels).ToArray();
        const float CatalogCardHeight = 186f;
        static readonly Color Ghost = new Color(.35f, .84f, 1f, .85f);
        static readonly Color Revised = new Color(1f, .55f, .2f, .9f);
        static readonly Color Aperture = new Color(.74f, .87f, 1f, .85f);

        GameObject[] catalog;
        readonly Dictionary<GameObject, string[]> prefabTags = new();
        string[] tagOptions;
        GUIStyle cardTitleStyle, cardDimensionsStyle, cardTagStyle;
        GameObject player;
        MovementProfile profile;
        readonly LevelKitClimbPaint climbPaint = new();
        [SerializeField] GameObject choice;
        [SerializeField] string query = "";
        [SerializeField] string tagFilter = "";
        [SerializeField] int catalogOrder;
        [SerializeField] int group, access, widthFilter, heightFilter, pivotIndex;
        [SerializeField] bool snapGrid, snapAngle, showOpenings = true, showClimb = true, showGrid, showColliders, showStances;
        [SerializeField] float workY, yaw, surfaceOffset;
        [SerializeField] float gridStep = LevelKitPiece.Pitch, angleStep = 15f;
        [SerializeField] GameObject revision;
        [SerializeField] LevelKitPiece revisionOwner;
        bool brush, updatingPreview;
        Vector2 scroll, entriesScroll;
        string status;

        [MenuItem("Window/Level Kit")]
        internal static void Open() => GetWindow<LevelKitWindow>("Level Kit");

        void OnEnable()
        {
            minSize = new Vector2(380, 400);
            RefreshCatalog();
            SceneView.duringSceneGui += OnSceneGui;
            Undo.undoRedoPerformed += RefreshView;
        }

        void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGui;
            Undo.undoRedoPerformed -= RefreshView;
            SceneView.RepaintAll();
        }

        void OnProjectChange() { RefreshCatalog(); RefreshView(); }
        void OnSelectionChange()
        {
            var selected = Selected(SceneManager.GetActiveScene());
            if (selected != revisionOwner) { revision = null; revisionOwner = selected; }
            RefreshView();
        }
        void OnHierarchyChange() => RefreshView();
        void OnInspectorUpdate() { if (updatingPreview) Repaint(); }
        void RefreshView() { Repaint(); SceneView.RepaintAll(); }

        void RefreshCatalog()
        {
            player = AssetDatabase.LoadAssetAtPath<GameObject>(LevelKitAssembly.PlayerPath);
            var motor = player != null ? player.GetComponent<PlayerMotor>() : null;
            profile = motor != null ? new SerializedObject(motor).FindProperty("profile")?.objectReferenceValue as MovementProfile : null;
            catalog = AssetDatabase.FindAssets("t:Prefab", new[] { LevelKitAssembly.Root + "/Pieces" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(asset => Piece(asset) != null || Prop(asset) != null)
                .OrderBy(asset => Access(asset)).ThenBy(asset => Piece(asset)?.Kind == LevelKitPiece.Shape.TallClimb ? -1 : (int?)Piece(asset)?.Kind ?? 100)
                .ThenBy(asset => Piece(asset)?.Width).ThenBy(asset => Piece(asset)?.Height).ThenBy(asset => asset.name)
                .Concat(player != null ? new[] { player } : Array.Empty<GameObject>()).ToArray();
            prefabTags.Clear();
            foreach (var asset in catalog)
                prefabTags[asset] = asset == player ? new[] { "Player Start" }
                    : AssetDatabase.GetLabels(asset).OrderBy(tag => tag, StringComparer.OrdinalIgnoreCase).ToArray();
            tagOptions = new[] { "All tags" }.Concat(prefabTags.Values.SelectMany(tags => tags)
                .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(tag => tag, StringComparer.OrdinalIgnoreCase)).ToArray();
            if (!tagOptions.Skip(1).Contains(tagFilter, StringComparer.OrdinalIgnoreCase)) tagFilter = "";
            if (choice == null || !catalog.Contains(choice)) choice = catalog.FirstOrDefault(a => a.name == "Corridor 4x3.5") ?? catalog.FirstOrDefault();
            if (revision != null && !catalog.Contains(revision)) revision = null;
        }

        static LevelKitPiece Piece(GameObject asset) => asset != null ? asset.GetComponent<LevelKitPiece>() : null;
        static LevelKitProp Prop(GameObject asset) => asset != null ? asset.GetComponent<LevelKitProp>() : null;
        static CatalogAccess Access(GameObject asset) => Prop(asset) is { Playable: false } || Piece(asset)?.SceneryOnly == true
            ? CatalogAccess.SceneryOnly : CatalogAccess.Playable;
        static string Group(GameObject asset) => Piece(asset)?.Group ?? (Prop(asset) is { Playable: false } ? "Props" : "Gameplay");
        static string Dimensions(LevelKitPiece p) => p.IsSlab ? $"{p.Width} × {p.Depth:0.##} m · {p.Height:0.##} m thick"
            : p.Kind == LevelKitPiece.Shape.Elevation ? $"{p.Width} m wide · {p.Height:0.##} m rise · {p.Depth:0.##} m run"
            : p.Width == 0 ? $"{p.Height:0.##} m high"
            : p.Uncovered && !p.HasShellPresets ? $"{p.Width} m wide"
            : $"{p.Width} m × {p.Height:0.##} m";
        static string CatalogName(GameObject asset) => Piece(asset)?.Title ?? (Prop(asset) != null ? asset.name : "Player Start");
        static string Title(GameObject asset) => Piece(asset) is LevelKitPiece p ? $"{p.Title} · {Dimensions(p)}"
            : Prop(asset) != null ? asset.name : "Player Start · Existing Motor";

        static string Detail(GameObject asset)
        {
            if (Prop(asset) is LevelKitProp prop) return string.IsNullOrEmpty(prop.Description)
                ? "Mounts on floor, wall or ceiling geometry. Decorative; no collision or gameplay dependencies."
                : prop.Description;
            if (Piece(asset) is not LevelKitPiece p) return "Existing player prefab, camera and movement profile. Places or moves the single player motor.";
            if (!string.IsNullOrEmpty(p.Description)) return p.Description;
            return p.Kind switch
            {
                LevelKitPiece.Shape.Corridor => "Enclosed, through both ends.",
                LevelKitPiece.Shape.Corner => "Enclosed, through both ends. Enter either end to turn right or left.",
                LevelKitPiece.Shape.Room => $"Through room with two alcoves: {p.Width + 2} m clear across the center; {p.Width} m clear at the ends.",
                LevelKitPiece.Shape.OpenTerrace => "Uncovered, solid left wall and guarded right sightline. The height preset describes the side wall, not a ceiling.",
                LevelKitPiece.Shape.Climb => "Two 0.25 m steps and a 1.5 m rise to a guarded landing. Uses the existing motor / mantle API.",
                LevelKitPiece.Shape.TallClimb => $"{(p.Openings.LastOrDefault()?.localPosition.y ?? 0):0.##} m rise to an elevated outlet. Walk to the center stripe, tap Space once and hold W. Uses the existing motor / mantle API.",
                _ => "Solid closure, not a doorway. Its thickness lies past the root pivot."
            };
        }

        bool Matches(GameObject asset)
        {
            var p = Piece(asset);
            if (group != 0 && Groups[group] != Group(asset)) return false;
            if (access != 0 && access - 1 != (int)Access(asset)) return false;
            if (widthFilter != 0 && (p == null || p.Width != Widths[widthFilter - 1])) return false;
            if (heightFilter != 0 && (p == null || p.Height != Heights[heightFilter - 1])) return false;
            var tags = prefabTags[asset];
            if (tagFilter.Length > 0 && !tags.Contains(tagFilter, StringComparer.OrdinalIgnoreCase)) return false;
            if (query.Length == 0) return true;
            string contents = $"{Title(asset)} {Detail(asset)} {Group(asset)} {AccessLabels[(int)Access(asset) + 1]} {asset.name} {string.Join(" ", tags)}";
            return query.Split(' ', StringSplitOptions.RemoveEmptyEntries).All(term => contents.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        static LevelKitPiece Selected(Scene scene)
        {
            var active = Selection.activeGameObject;
            return active != null && active.scene == scene ? active.GetComponentInParent<LevelKitPiece>() : null;
        }

        void OnGUI()
        {
            if (catalog == null) RefreshCatalog();
            if (Event.current.type == EventType.Repaint) updatingPreview = false;
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("Level Kit", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Complete Index", EditorStyles.toolbarButton)) OpenDocument("Complete Index.md");
                if (GUILayout.Button("Quick Start", EditorStyles.toolbarButton)) OpenDocument("Quick Start.md");
            }
            DrawSnaps();
            DrawPlacementToggle();
            if (climbPaint.DrawControls()) { brush = false; status = null; }
            using var page = new EditorGUILayout.ScrollViewScope(scroll);
            scroll = page.scrollPosition;
            DrawCatalog();
            if (choice != null) Entry(choice);
            DrawBrush();
            DrawPaintedDetails();
            DrawRevision();
            DrawOverlaySettings();
        }

        void DrawCatalog()
        {
            EditorGUI.BeginChangeCheck();
            query = EditorGUILayout.TextField("Search", query);
            using (new EditorGUILayout.HorizontalScope())
            {
                group = EditorGUILayout.Popup(group, Groups);
                access = EditorGUILayout.Popup(access, AccessLabels);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                widthFilter = EditorGUILayout.Popup(widthFilter, WidthFilters);
                heightFilter = EditorGUILayout.Popup(heightFilter, HeightFilters);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                int index = tagFilter.Length == 0 ? 0 : Array.FindIndex(tagOptions, tag =>
                    string.Equals(tag, tagFilter, StringComparison.OrdinalIgnoreCase));
                index = EditorGUILayout.Popup(Mathf.Max(0, index), tagOptions);
                tagFilter = index == 0 ? "" : tagOptions[index];
                catalogOrder = EditorGUILayout.Popup(catalogOrder, CatalogOrders);
            }
            if (EditorGUI.EndChangeCheck()) entriesScroll = Vector2.zero;

            var matches = catalog.Where(Matches);
            if (catalogOrder == 1) matches = matches.OrderBy(CatalogName, StringComparer.OrdinalIgnoreCase);
            var results = matches.ToArray();
            EditorGUILayout.LabelField($"{results.Length} of {catalog.Length} prefabs", EditorStyles.miniLabel);
            if (results.Length == 0) EditorGUILayout.HelpBox("No prefabs match the current filters.", MessageType.Info);
            else DrawCatalogGrid(results);
        }

        void DrawCatalogGrid(GameObject[] results)
        {
            const float minCardWidth = 152f, gap = 5f, scrollbarWidth = 16f;
            float rowHeight = CatalogCardHeight + gap;
            float preferredHeight = Mathf.Clamp(position.height * .48f, rowHeight, 520f);
            int estimatedColumns = Mathf.Max(1, Mathf.FloorToInt((position.width - 2 * scrollbarWidth) / (minCardWidth + gap)));
            int estimatedRows = (results.Length + estimatedColumns - 1) / estimatedColumns;
            var viewport = GUILayoutUtility.GetRect(0f, Mathf.Min(preferredHeight, estimatedRows * rowHeight), GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Layout || viewport.width <= scrollbarWidth) return;

            float width = viewport.width - scrollbarWidth;
            int columns = Mathf.Max(1, Mathf.FloorToInt((width + gap) / (minCardWidth + gap)));
            int rows = (results.Length + columns - 1) / columns;
            float contentHeight = rows * rowHeight - gap;
            float cardWidth = (width - (columns - 1) * gap) / columns;
            entriesScroll.y = Mathf.Clamp(entriesScroll.y, 0f, Mathf.Max(0f, contentHeight - viewport.height));
            entriesScroll = GUI.BeginScrollView(viewport, entriesScroll, new Rect(0f, 0f, width, contentHeight));
            int firstRow = Mathf.FloorToInt(entriesScroll.y / rowHeight);
            int lastRow = Mathf.Min(rows, Mathf.CeilToInt((entriesScroll.y + viewport.height) / rowHeight));
            for (int i = firstRow * columns; i < Mathf.Min(results.Length, lastRow * columns); i++)
                DrawCatalogCard(results[i], new Rect(i % columns * (cardWidth + gap), i / columns * rowHeight, cardWidth, CatalogCardHeight));
            GUI.EndScrollView();
        }

        void DrawCatalogCard(GameObject asset, Rect rect)
        {
            cardTitleStyle ??= CatalogCardLabel(EditorStyles.boldLabel);
            cardDimensionsStyle ??= CatalogCardLabel(EditorStyles.miniLabel);
            cardTagStyle ??= CatalogCardLabel(EditorStyles.centeredGreyMiniLabel);
            var tags = prefabTags[asset];
            var tooltip = new GUIContent("", $"{Title(asset)}\n{Group(asset)} · {AccessLabels[(int)Access(asset) + 1]}\n{string.Join(", ", tags)}");
            if (GUI.Toggle(rect, choice == asset, tooltip, EditorStyles.miniButton) && choice != asset)
            {
                choice = asset;
                pivotIndex = 0;
                status = null;
                RefreshView();
            }
            if (Event.current.type != EventType.Repaint) return;
            var preview = Preview(asset);
            if (preview != null)
                GUI.DrawTexture(new Rect(rect.center.x - 47f, rect.y + 5f, 94f, 94f), preview, ScaleMode.ScaleToFit);
            float x = rect.x + 5f, width = rect.width - 10f;
            GUI.Label(new Rect(x, rect.y + 99f, width, 32f), CatalogName(asset), cardTitleStyle);
            string dimensions = Piece(asset) is LevelKitPiece piece ? Dimensions(piece) : Prop(asset)?.SizeLabel ?? "Existing Motor";
            GUI.Label(new Rect(x, rect.y + 131f, width, 26f), dimensions, cardDimensionsStyle);
            GUI.Label(new Rect(x, rect.y + 157f, width, 26f), string.Join(" · ", tags), cardTagStyle);
        }

        static GUIStyle CatalogCardLabel(GUIStyle style) => new GUIStyle(style)
        {
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            clipping = TextClipping.Clip
        };

        Texture2D Preview(GameObject asset)
        {
            if (Event.current.type != EventType.Repaint) return null;
            var preview = AssetPreview.GetAssetPreview(asset);
            if (preview != null) return preview;
            updatingPreview |= AssetPreview.IsLoadingAssetPreview(asset.GetEntityId());
            return AssetPreview.GetMiniThumbnail(asset);
        }

        static void OpenDocument(string filename)
        {
            var doc = AssetDatabase.LoadMainAssetAtPath(LevelKitAssembly.Root + "/" + filename);
            if (doc != null) AssetDatabase.OpenAsset(doc);
        }

        void DrawSnaps()
        {
            EditorGUI.BeginChangeCheck();
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                bool ontoMesh = Prop(choice) != null;
                using (new EditorGUILayout.HorizontalScope())
                {
                    using (new EditorGUI.DisabledScope(ontoMesh))
                    {
                        snapGrid = EditorGUILayout.ToggleLeft(new GUIContent("Grid (G)", "Snap the placement pivot in world X/Z. Mesh props use the exact hit instead."), snapGrid, GUILayout.Width(69));
                        gridStep = Mathf.Max(.01f, EditorGUILayout.DelayedFloatField(gridStep, GUILayout.Width(48)));
                        GUILayout.Label("m", GUILayout.Width(18));
                    }
                    snapAngle = EditorGUILayout.ToggleLeft(new GUIContent("Angle (T)", "Snap yaw or surface twist; does not change position."), snapAngle, GUILayout.Width(78));
                    angleStep = Mathf.Clamp(EditorGUILayout.DelayedFloatField(angleStep, GUILayout.Width(48)), 1f, 180f);
                    GUILayout.Label("°");
                    GUILayout.FlexibleSpace();
                }
                if (!ontoMesh)
                {
                    using var row = new EditorGUILayout.HorizontalScope();
                    workY = EditorGUILayout.FloatField("Work plane Y (m)", workY);
                    GUILayout.Label(new GUIContent("Q down / E up", $"While placing, lower or raise the plane by {gridStep:0.##} m, even with Grid off."), EditorStyles.miniLabel);
                }
            }
            if (EditorGUI.EndChangeCheck()) SceneView.RepaintAll();
        }

        void Entry(GameObject asset)
        {
            var p = Piece(asset);
            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                GUILayout.Label(Preview(asset), GUILayout.Width(78), GUILayout.Height(78));
                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField(Title(asset), EditorStyles.boldLabel);
                    EditorGUILayout.LabelField(AccessLabels[(int)Access(asset) + 1] + "  /  " + Group(asset));
                    if (prefabTags[asset].Length > 0)
                        EditorGUILayout.LabelField("Tags: " + string.Join(" · ", prefabTags[asset]), EditorStyles.wordWrappedMiniLabel);
                    if (p != null)
                    {
                        string physics = !string.IsNullOrEmpty(p.CollisionSummary) ? p.CollisionSummary
                            : p.Kind == LevelKitPiece.Shape.EndWall ? "solid wall collider" : "solid surfaces";
                        string span = p.Depth > 0f ? $"{p.Depth:0.##} m along local Z · " : "";
                        EditorGUILayout.LabelField($"{span}unit scale · {physics}", EditorStyles.wordWrappedLabel);
                    }
                    else if (Prop(asset) is LevelKitProp prop)
                        EditorGUILayout.LabelField(prop.SizeLabel, EditorStyles.wordWrappedLabel);
                    EditorGUILayout.LabelField(Detail(asset), EditorStyles.wordWrappedLabel);
                    if (GUILayout.Button("Ping prefab", EditorStyles.miniButton)) EditorGUIUtility.PingObject(asset);
                }
            }
        }

        void DrawPlacementToggle()
        {
            using var guard = new EditorGUI.DisabledScope(!LevelKitAssembly.EditingScene || choice == null);
            if (!GUILayout.Button(brush ? "Stop Placement (Esc)" : "Place in Scene View")) return;
            brush = !brush;
            if (brush) climbPaint.Stop();
            if (brush && SceneView.lastActiveSceneView is SceneView view)
            {
                view.wantsMouseMove = true;
                view.Focus();
            }
            RefreshView();
        }

        void DrawBrush()
        {
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("Place", EditorStyles.boldLabel);
            using var guard = new EditorGUI.DisabledScope(!LevelKitAssembly.EditingScene || choice == null);
            bool ontoMesh = Prop(choice) != null;
            EditorGUI.BeginChangeCheck();
            if (ontoMesh)
            {
                EditorGUILayout.LabelField("Contact pivot", "Prefab origin on visible mesh");
                surfaceOffset = EditorGUILayout.FloatField("Normal offset (m)", surfaceOffset);
            }
            else
            {
                var pivots = Piece(choice)?.Openings.ToArray() ?? Array.Empty<Transform>();
                pivotIndex = Mathf.Clamp(pivotIndex, 0, pivots.Length);
                var kind = Piece(choice)?.Kind;
                if (pivots.Length > 1)
                    pivotIndex = EditorGUILayout.Popup("Placement pivot", pivotIndex, new[]{ "Prefab origin" }
                        .Concat(pivots.Select(t => t.name + (kind == LevelKitPiece.Shape.Elevation ? " landing" : " opening"))).ToArray());
                else EditorGUILayout.LabelField("Placement pivot", kind switch
                {
                    LevelKitPiece.Shape.FloorSlab => "Finished top edge",
                    LevelKitPiece.Shape.CeilingSlab => "Finished underside edge",
                    LevelKitPiece.Shape.WallPanel => "Interior face at base",
                    _ => choice == player ? "Feet" : "Prefab origin"
                });
            }
            yaw = Mathf.Repeat(EditorGUILayout.FloatField(ontoMesh ? "Twist (°)" : "Yaw (°)", yaw), 360f);
            if (EditorGUI.EndChangeCheck()) SceneView.RepaintAll();

            if (brush) EditorGUILayout.HelpBox("Click to place · Shift+click to keep placing · Esc to stop. R / Shift+R rotates; G / T toggles grid / angle snap.", MessageType.Info);
            if (!string.IsNullOrEmpty(status)) EditorGUILayout.HelpBox(status, MessageType.Info);
        }

        static LevelKitClimb SelectedPainted(Scene scene)
        {
            var go = Selection.activeGameObject;
            if (go == null || go.scene != scene) return null;
            var mark = go.GetComponentInParent<LevelKitClimb>();
            return mark != null && mark.IsPainted ? mark : null;
        }

        void DrawPaintedDetails()
        {
            var scene = SceneManager.GetActiveScene();
            var mark = SelectedPainted(scene);
            if (mark == null) return;
            EditorGUILayout.LabelField("Painted Climb", EditorStyles.boldLabel);
            if (mark.PaintedSurface == null)
                EditorGUILayout.HelpBox("The painted surface is missing. Erase this marker or paint the new face.", MessageType.Warning);
            else EditorGUILayout.LabelField("Face", mark.PaintedSurface.name);
            EditorGUILayout.LabelField("Edit the Box Collider for region size, or move the Approach and Mantle Exit handles.", EditorStyles.wordWrappedLabel);
            foreach (string problem in LevelKitGuides.Clearance(new LevelKitGuides.ClimbGuide(mark), profile, scene))
                EditorGUILayout.HelpBox(problem, MessageType.Warning);
            if (GUILayout.Button("Erase Selected Region")) LevelKitClimbPaint.Erase(mark);
        }

        void DrawRevision()
        {
            EditorGUILayout.Space(7);
            EditorGUILayout.LabelField("Revise Selected Piece", EditorStyles.boldLabel);
            var scene = SceneManager.GetActiveScene();
            var placed = Selected(scene);
            if (placed == null || !LevelKitAssembly.EditingScene)
            {
                EditorGUILayout.LabelField("Select a placed structural or route piece, or one of its children.", EditorStyles.wordWrappedLabel);
                return;
            }
            EditorGUILayout.LabelField(placed.name, Dimensions(placed));
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Reset Preview", EditorStyles.miniButton)) { revision = null; SceneView.RepaintAll(); }
                using (new EditorGUI.DisabledScope(Piece(choice) == null))
                    if (GUILayout.Button("Use Catalog Choice", EditorStyles.miniButton)) { revision = choice; SceneView.RepaintAll(); }
            }
            var target = Piece(revision != null ? revision : PrefabUtility.GetCorrespondingObjectFromSource(placed.gameObject));
            if (target != null && target.HasShellPresets)
            {
                int w = Array.IndexOf(Widths, target.Width), h = Array.IndexOf(Heights, target.Height);
                EditorGUI.BeginChangeCheck();
                w = EditorGUILayout.Popup("Clear width", Mathf.Max(w, 0), WidthLabels);
                h = EditorGUILayout.Popup("Height preset", Mathf.Max(h, 0), HeightLabels);
                if (EditorGUI.EndChangeCheck())
                {
                    revision = catalog.FirstOrDefault(a => Piece(a) is LevelKitPiece p && p.Kind == target.Kind && p.Width == Widths[w] && p.Height == Heights[h]);
                    if (revision != null) target = Piece(revision);
                    SceneView.RepaintAll();
                }
            }
            if (SelectedPainted(scene) == null)
                foreach (var climb in LevelKitGuides.FindClimbs(placed.gameObject))
                    foreach (string problem in LevelKitGuides.Clearance(climb, profile, scene)) EditorGUILayout.HelpBox(problem, MessageType.Warning);
            bool replace = target != null && LevelKitAssembly.CanReplace(placed.gameObject, target.gameObject);
            if (replace)
            {
                var preview = new LevelKitRevisionPreview(placed, target);
                EditorGUILayout.HelpBox($"Preview: {Title(target.gameObject)}. Orange shows the new geometry at the same root pivot. Neighbors stay put. Unmatched overrides may be lost; use Undo if needed.", MessageType.Info);
                if (preview.IsPartial) EditorGUILayout.HelpBox("Partial preview: structural, renamed or catalog-data overrides are not predicted.", MessageType.Warning);
            }
            using (new EditorGUI.DisabledScope(!replace))
                if (GUILayout.Button("Apply Swap / Resize"))
                {
                    bool done = LevelKitAssembly.Replace(placed.gameObject, target.gameObject);
                    status = done ? "Revised only the selected piece. Use Unity Undo to revert." : "Could not revise this instance.";
                    if (done) { Selection.activeGameObject = placed.gameObject; revision = null; }
                    RefreshView();
                }
        }

        void DrawOverlaySettings()
        {
            EditorGUILayout.Space(7);
            EditorGUILayout.LabelField("Scene Guides", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            showOpenings = EditorGUILayout.ToggleLeft("Openings (selected or placing)", showOpenings);
            showGrid = EditorGUILayout.ToggleLeft("Floor panel seams (selected)", showGrid);
            showColliders = EditorGUILayout.ToggleLeft("Colliders (selected)", showColliders);
            showClimb = EditorGUILayout.ToggleLeft("Route guides: climb, curve tangents and movement markers", showClimb);
            showStances = EditorGUILayout.ToggleLeft("Player stances / eye height at start and route markers", showStances);
            if (profile != null && showStances)
            {
                var controller = player.GetComponent<CharacterController>();
                EditorGUILayout.LabelField($"Stand / crouch / prone: {profile.standHeight:0.00} / {profile.crouchHeight:0.00} / {profile.proneHeight:0.00} m · eye: {profile.eyeStand:0.00} m", EditorStyles.wordWrappedLabel);
                EditorGUILayout.LabelField($"Step offset: {controller.stepOffset:0.00} m · configured jump rise: {profile.jumpHeight:0.00} m. Gap reach depends on approach speed; play it.", EditorStyles.wordWrappedLabel);
            }
            if (EditorGUI.EndChangeCheck()) SceneView.RepaintAll();
        }

        float EffectiveYaw => snapAngle ? LevelKitAssembly.Snap(yaw, angleStep) : yaw;
        Transform Anchor() => pivotIndex == 0 ? null : Piece(choice)?.Openings.ElementAtOrDefault(pivotIndex - 1);

        bool TryGetBrushPose(Ray ray, int visibleLayers, out Pose pose, out Vector3 cursor)
        {
            pose = default;
            cursor = default;
            var prop = Prop(choice);
            if (prop != null)
            {
                if (!LevelKitSurface.TryHit(ray, visibleLayers, out cursor, out var normal)) return false;
                pose = LevelKitSurface.Mount(prop, cursor, normal, EffectiveYaw, surfaceOffset);
                return true;
            }
            if (!new Plane(Vector3.up, workY * Vector3.up).Raycast(ray, out float distance)) return false;
            cursor = ray.GetPoint(distance);
            if (snapGrid) cursor = LevelKitAssembly.Grid(cursor, gridStep);
            pose = LevelKitAssembly.AtPivot(choice.transform, Anchor(), cursor, Quaternion.Euler(0f, EffectiveYaw, 0f));
            return true;
        }

        void Place(Pose pose, bool keepPlacing)
        {
            if (!LevelKitAssembly.EditingScene || choice == null) return;
            var scene = SceneManager.GetActiveScene();
            bool isPlayer = choice == player;
            if (isPlayer) pose.position += Vector3.up * .03f;
            var made = isPlayer ? LevelKitAssembly.PlaceOrMovePlayer(choice, scene, pose) : LevelKitAssembly.Place(choice, scene, pose);
            if (made == null) status = isPlayer ? "More than one player motor in the active scene. Move the intended start in the Inspector." : "Could not place this prefab.";
            else
            {
                Selection.activeGameObject = made;
                status = null;
                brush = keepPlacing;
            }
            RefreshView();
        }

        void OnSceneGui(SceneView view)
        {
            if (!LevelKitAssembly.EditingScene) return;
            var e = Event.current;
            var scene = SceneManager.GetActiveScene();
            if (e.type == EventType.Repaint) DrawSelected(scene);
            if (climbPaint.Active) { climbPaint.SceneGui(view, scene, profile, this); return; }
            if (!brush && view == SceneView.lastActiveSceneView && SelectedPainted(scene) is LevelKitClimb mark)
                LevelKitClimbPaint.DrawEditableMarkers(mark);
            if (!brush || choice == null || view != SceneView.lastActiveSceneView) return;
            if (e.type == EventType.MouseMove || e.type == EventType.MouseLeaveWindow) view.Repaint();
            if (e.alt || e.control || e.command) return;
            if (e.type == EventType.KeyDown)
            {
                switch (e.keyCode)
                {
                    case KeyCode.Escape: brush = false; break;
                    case KeyCode.G when Prop(choice) == null: snapGrid = !snapGrid; break;
                    case KeyCode.T: snapAngle = !snapAngle; break;
                    case KeyCode.R: yaw = Mathf.Repeat(EffectiveYaw + (e.shift ? -1 : 1) * (snapAngle ? angleStep : 15f), 360f); break;
                    case KeyCode.Q or KeyCode.E when Prop(choice) == null && !Tools.viewToolActive:
                        workY += e.keyCode == KeyCode.E ? gridStep : -gridStep;
                        break;
                    default: return;
                }
                e.Use(); RefreshView(); return;
            }
            int control = GUIUtility.GetControlID(FocusType.Passive);
            if (e.type == EventType.Layout) HandleUtility.AddDefaultControl(control);
            bool clicking = e.type == EventType.MouseDown && e.button == 0 && HandleUtility.nearestControl == control;
            if (!(e.type == EventType.Repaint || clicking) || !new Rect(Vector2.zero, view.position.size).Contains(e.mousePosition)) return;
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            if (!TryGetBrushPose(ray, view.camera != null ? view.camera.cullingMask : -1, out var pose, out var cursor))
            {
                if (e.type == EventType.Repaint && Prop(choice) != null) DrawHint(view, "Surface prop · point at a visible mesh to place");
                if (clicking) e.Use();
                return;
            }
            if (clicking) { Place(pose, e.shift); e.Use(); return; }
            DrawGhost(choice, pose);
            using (new Handles.DrawingScope(Ghost))
                Handles.DrawWireDisc(cursor, pose.rotation * Vector3.up, HandleUtility.GetHandleSize(cursor) * .065f, 2f);
            string gridHint = Prop(choice) != null ? "Mesh contact"
                : $"Y {workY:0.##} m (Q/E) · {(snapGrid ? $"Grid {gridStep:0.##} m" : "Free position")}";
            DrawHint(view, $"{gridHint} · {Mathf.Repeat(EffectiveYaw, 360f):0.#}°{(snapAngle ? " snapped" : " free")}");
        }

        static void DrawHint(SceneView view, string text)
        {
            Handles.BeginGUI();
            GUI.Label(new Rect(12f, view.position.height - 74f, 275f, 21f), text, EditorStyles.helpBox);
            Handles.EndGUI();
        }

        void DrawSelected(Scene scene)
        {
            var selected = Selected(scene);
            if (selected != null)
            {
                if (showGrid) LevelKitGuides.PanelGrid(selected);
                if (showColliders) LevelKitGuides.Colliders(selected.gameObject, Matrix4x4.identity, Ghost, true);
                DrawOpenings(selected, Matrix4x4.identity, Quaternion.identity, Aperture);
                DrawRouteGuides(selected, Matrix4x4.identity);
                var target = Piece(revision);
                if (!brush && !climbPaint.Active && target != null && LevelKitAssembly.CanReplace(selected.gameObject, target.gameObject))
                {
                    var preview = new LevelKitRevisionPreview(selected, target);
                    preview.DrawWireframe(Revised);
                    if (showOpenings && !preview.IsPartial && target.Kind != LevelKitPiece.Shape.EndWall)
                        foreach (var opening in target.Openings)
                            LevelKitGuides.Opening(target, opening, preview.PoseFor(opening), preview.ScaleFor(opening), Revised, "Preview " + opening.name);
                }
            }
            else if ((showClimb || showStances) && Selection.activeGameObject is GameObject active && active.scene == scene)
            {
                var marked = SelectedPainted(scene);
                foreach (var climb in LevelKitGuides.FindClimbs(marked != null ? marked.gameObject : active))
                    LevelKitGuides.Climb(climb, profile, showClimb, showStances, Matrix4x4.identity);
            }
            if (showStances && profile != null)
                foreach (var motor in UnityEngine.Object.FindObjectsByType<PlayerMotor>().Where(m => m.gameObject.scene == scene))
                    LevelKitGuides.Stances(motor.transform.position, motor.transform.forward, profile);
        }

        void DrawGhost(GameObject prefab, Pose pose)
        {
            if (prefab == player && profile != null)
            {
                LevelKitGuides.Stances(pose.position + Vector3.up * .03f, pose.rotation * Vector3.forward, profile);
                using (new Handles.DrawingScope(Ghost))
                    Handles.ArrowHandleCap(0, pose.position + Vector3.up * .10f, pose.rotation, .5f, EventType.Repaint);
                return;
            }
            var map = Matrix4x4.TRS(pose.position, pose.rotation, Vector3.one) * prefab.transform.worldToLocalMatrix;
            if (Prop(prefab) != null)
            {
                foreach (var mesh in prefab.GetComponentsInChildren<MeshFilter>())
                    if (mesh.sharedMesh != null)
                        using (new Handles.DrawingScope(Ghost, map * mesh.transform.localToWorldMatrix))
                            Handles.DrawWireCube(mesh.sharedMesh.bounds.center, mesh.sharedMesh.bounds.size);
                return;
            }
            LevelKitGuides.Colliders(prefab, map, Ghost, false);
            if (Piece(prefab) is LevelKitPiece p)
            {
                DrawOpenings(p, map, pose.rotation * Quaternion.Inverse(prefab.transform.rotation), Aperture);
                DrawRouteGuides(p, map);
            }
        }

        void DrawOpenings(LevelKitPiece piece, Matrix4x4 map, Quaternion rotate, Color color)
        {
            if (!showOpenings || piece.Kind == LevelKitPiece.Shape.EndWall) return;
            foreach (var t in piece.Openings)
                LevelKitGuides.Opening(piece, t, new Pose(map.MultiplyPoint3x4(t.position), rotate * t.rotation), t.lossyScale, color, t.name);
        }

        void DrawRouteGuides(LevelKitPiece piece, Matrix4x4 map)
        {
            if (!showClimb && !showStances) return;
            LevelKitGuides.RouteMarkers(piece, map, profile, showClimb, showStances);
            foreach (var climb in LevelKitGuides.FindClimbs(piece.gameObject))
                LevelKitGuides.Climb(climb, profile, showClimb, showStances, map);
        }
    }
}
