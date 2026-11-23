using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using ActionAdventure.TowerAuthoring;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    public sealed class TowerAuthoringPalette : EditorWindow
    {
        [SerializeField] string sectionId = "validation-section";
        [SerializeField] string recipePath;
        [SerializeField] string draft;
        [SerializeField] string savedDraft;
        [SerializeField] string revision;
        [SerializeField] string selectedId;
        [SerializeField] string newId = "extra-run";
        [SerializeField] string partId = "corridor-straight";
        [SerializeField] string incomingPort = "in";
        [SerializeField] string peerPort = "run-a:in";
        [SerializeField] string newCableId = "span-10";
        [SerializeField] string cableProfile = "asymmetric-span";
        [SerializeField] string anchorA;
        [SerializeField] string anchorB;
        [SerializeField] string selectedCable;
        [SerializeField] bool showPreview = true;
        [SerializeField] bool moveHandle;
        [SerializeField] int alertPreviewSeconds = 2;
        Vector2 scroll;
        string reportText, message, evaluatedJson;
        TowerResolved layout;
        TowerReport evaluation;
        bool Dirty => draft != savedDraft;
        TowerSectionTarget Section => TowerRecipeIO.SectionById(sectionId);
        bool OnTarget => Section != null && SceneManager.GetActiveScene().path == Section.scene &&
            !SceneManager.GetActiveScene().isDirty && !EditorApplication.isPlayingOrWillChangePlaymode &&
            UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() == null;

        [MenuItem("Action Adventure/Tower Authoring/Open Palette")]
        public static void Open() => GetWindow<TowerAuthoringPalette>("Tower Authoring");

        void OnEnable()
        {
            saveChangesMessage = "This tower recipe has unsaved edits.";
            SceneView.duringSceneGui += SceneGUI;
            Undo.undoRedoPerformed += UndoChanged;
            EditorApplication.projectChanged += ProjectChanged;
            if (string.IsNullOrEmpty(recipePath) && Section != null) Perform(() => OpenRecipe(Section.recipe));
            UpdateDirty();
        }

        void OnDisable()
        {
            SceneView.duringSceneGui -= SceneGUI;
            Undo.undoRedoPerformed -= UndoChanged;
            EditorApplication.projectChanged -= ProjectChanged;
        }

        void UpdateDirty() => hasUnsavedChanges = Dirty;
        void UndoChanged() { UpdateDirty(); evaluatedJson = null; Repaint(); SceneView.RepaintAll(); }
        void ProjectChanged() { evaluatedJson = null; Repaint(); SceneView.RepaintAll(); }

        public override void SaveChanges() { SaveRecipe(); base.SaveChanges(); }
        public override void DiscardChanges() { draft = savedDraft; UpdateDirty(); base.DiscardChanges(); }

        void Perform(Action action)
        {
            try { message = null; action(); }
            catch (Exception ex) { message = ex.Message; }
            Repaint();
            SceneView.RepaintAll();
        }

        bool ConfirmSwitch()
        {
            if (!Dirty) return true;
            int answer = EditorUtility.DisplayDialogComplex("Unsaved tower recipe", "Save your changes before switching recipes or scenes?", "Save", "Cancel", "Discard");
            if (answer == 1) return false;
            if (answer == 0) SaveRecipe();
            return true;
        }

        void OpenRecipe(string path)
        {
            var section = TowerRecipeIO.SectionForRecipe(path);
            if (section == null) throw new InvalidOperationException("Only registered section recipes can be opened.");
            TowerRecipeIO.Scoped(path, TowerRecipeIO.RecipeDir, ".json");
            if (!ConfirmSwitch()) return;
            var loaded = TowerRecipeIO.Load(path);
            draft = savedDraft = TowerRecipeIO.Format(TowerRecipeIO.Parse(loaded.json));
            recipePath = path;
            sectionId = section.id;
            revision = loaded.revision;
            selectedId = null;
            selectedCable = null;
            anchorA = anchorB = null;
            moveHandle = false;
            reportText = null;
            Undo.ClearUndo(this);
            UndoChanged();
        }

        void SaveRecipe()
        {
            if (string.IsNullOrEmpty(recipePath)) throw new InvalidOperationException("No section recipe is open.");
            var report = new TowerReport { command = "validate working copy", revision = revision };
            TowerSectionService.Evaluate(draft, report);
            reportText = TowerRecipeIO.Format(report);
            if (!report.ok) throw new InvalidOperationException("Resolve the validation errors before saving.");
            revision = TowerRecipeIO.Save(recipePath, draft, revision);
            savedDraft = draft;
            UpdateDirty();
            AssetDatabase.ImportAsset(recipePath);
        }

        void RefreshLayout()
        {
            if (draft == evaluatedJson) return;
            evaluatedJson = draft;
            evaluation = new TowerReport { command = "preview working copy", revision = revision };
            try { layout = string.IsNullOrEmpty(draft) ? null : TowerSectionService.Evaluate(draft, evaluation); }
            catch (Exception ex) { layout = null; evaluation.Error("preview", null, null, ex.Message); }
        }

        void Edit(string label, Action<TowerRecipe> edit)
        {
            if (!OnTarget) throw new InvalidOperationException("Open the clean section scene before editing.");
            var data = TowerRecipeIO.Parse(draft);
            edit(data);
            var candidate = TowerRecipeIO.Format(data);
            var result = new TowerReport { command = label, revision = revision };
            TowerSectionService.Evaluate(candidate, result);
            reportText = TowerRecipeIO.Format(result);
            if (!result.ok) throw new InvalidOperationException("Edit refused. See validation diagnostics.");
            if (draft == candidate) return;
            Undo.RecordObject(this, label);
            draft = candidate;
            Undo.FlushUndoRecordObjects();
            UpdateDirty();
            evaluatedJson = null;
            Repaint();
            SceneView.RepaintAll();
        }

        void Connect(bool adding, string destination)
        {
            var targetId = adding ? newId : selectedId;
            Edit(adding ? "Place Tower Module by Port" : "Move Tower Module by Port", data =>
            {
                if (!data.boundaries.Remove(destination)) throw new InvalidOperationException("Choose a free declared boundary port.");
                if (destination.StartsWith(targetId + ":", StringComparison.Ordinal)) throw new InvalidOperationException("Choose a port on another module.");
                var caller = targetId + ":" + incomingPort;
                if (adding)
                {
                    data.modules.Add(new ModuleSpec { id = newId, part = partId, attach = new AttachSpec { port = incomingPort, to = destination } });
                    var part = TowerSectionService.LoadCatalog().parts.Single(p => p.id == partId);
                    foreach (var port in part.ports.Where(p => p.id != incomingPort && !p.internalOnly))
                        data.boundaries.Add(newId + ":" + port.id);
                }
                else
                {
                    var moving = data.modules.Single(m => m.id == selectedId);
                    if (moving.attach == null) throw new InvalidOperationException("Use the position handle for an absolute module.");
                    if (incomingPort != moving.attach.port) throw new InvalidOperationException("Reattach using the module's existing joining port.");
                    var former = moving.attach.to;
                    var oldEdge = data.routes.Single(e => e.from == caller && e.to == former || e.from == former && e.to == caller);
                    data.routes.Remove(oldEdge);
                    data.boundaries.Add(former);
                    moving.attach.to = destination;
                    data.routes.Add(new RouteSpec { from = destination, to = caller, role = oldEdge.role, verb = oldEdge.verb });
                    return;
                }
                data.routes.Add(new RouteSpec { from = destination, to = caller, role = "critical", verb = "walk" });
            });
            selectedId = targetId;
        }

        void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.LabelField("Tower section authoring", EditorStyles.boldLabel);
            var ids = TowerRecipeIO.Sections.Select(s => s.id).ToArray();
            int index = EditorGUILayout.Popup("Section", Mathf.Max(0, Array.IndexOf(ids, sectionId)), ids);
            if (ids[index] != sectionId && Section != null)
                Perform(() => OpenRecipe(TowerRecipeIO.SectionById(ids[index]).recipe));
            if (Section != null)
            {
                EditorGUILayout.LabelField("Scene target", Section.scene);
                EditorGUILayout.LabelField("Recipe", Section.recipe);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Load fixture recipe")) Perform(() => OpenRecipe(TowerRecipeIO.FixtureRecipe));
                if (GUILayout.Button("Open section scene")) Perform(() =>
                {
                    if (!ConfirmSwitch()) return;
                    TowerSceneBuild.OpenTarget(Section?.scene);
                    if (Dirty) DiscardChanges();
                });
            }
            if (!string.IsNullOrEmpty(draft)) DrawRecipe();
            if (!string.IsNullOrEmpty(message)) EditorGUILayout.HelpBox(message, MessageType.Error);
            if (!string.IsNullOrEmpty(reportText)) EditorGUILayout.SelectableLabel(reportText, EditorStyles.textArea,
                GUILayout.MinHeight(180), GUILayout.MaxHeight(450));
            EditorGUILayout.EndScrollView();
        }

        void DrawRecipe()
        {
            RefreshLayout();
            EditorGUILayout.LabelField(Dirty ? "Working copy — unsaved" : "Working copy — saved");
            EditorGUILayout.SelectableLabel(revision ?? "", GUILayout.Height(EditorGUIUtility.singleLineHeight));
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(!Dirty))
                    if (GUILayout.Button("Save Recipe")) Perform(SaveRecipe);
                if (GUILayout.Button("Reload")) Perform(() => OpenRecipe(recipePath));
                if (GUILayout.Button("Preview / validate draft")) Perform(() => { evaluatedJson = null; RefreshLayout(); reportText = TowerRecipeIO.Format(evaluation); });
            }
            using (new EditorGUI.DisabledScope(Dirty || !OnTarget))
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Build Saved Recipe")) Perform(() => RunSaved("build"));
                if (GUILayout.Button("Export Saved SVG")) Perform(() => RunSaved("export"));
                if (GUILayout.Button("Render Alert Proof")) Perform(() => RunSaved("proof"));
            }
            if (!OnTarget) EditorGUILayout.HelpBox("Activate the clean section scene to enable Scene View editing and publish.", MessageType.Info);
            EditorGUI.BeginChangeCheck();
            showPreview = EditorGUILayout.Toggle("Scene View wire preview", showPreview);
            moveHandle = EditorGUILayout.Toggle("Position handle (absolute root)", moveHandle);
            if (EditorGUI.EndChangeCheck()) SceneView.RepaintAll();
            if (layout?.recipe == null || layout.poses.Count == 0) return;
            var moduleIds = layout.recipe.modules.Select(m => m.id).ToArray();
            selectedId = Choose("Selected module", selectedId, moduleIds);
            partId = Choose("Catalog part", partId, layout.catalog.parts.Select(p => p.id).ToArray());
            newId = EditorGUILayout.TextField("New module ID", newId);
            incomingPort = EditorGUILayout.TextField("Joining port ID", incomingPort);
            peerPort = Choose("Free peer (or click in Scene View)", peerPort, layout.recipe.boundaries.ToArray());
            using (new EditorGUI.DisabledScope(!OnTarget))
            {
                using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(peerPort)))
                {
                    if (GUILayout.Button("Place at free port")) Perform(() => Connect(true, peerPort));
                    if (GUILayout.Button("Reattach selected at free port")) Perform(() => Connect(false, peerPort));
                }
                if (GUILayout.Button("Swap selected to catalog part")) Perform(() => Edit("Swap Tower Module", r => r.modules.Single(m => m.id == selectedId).part = partId));
                var locked = layout.recipe.locks.Where(x => x.target == selectedId || x.target.StartsWith(selectedId + ":", StringComparison.Ordinal)).ToArray();
                if (locked.Length > 0)
                {
                    EditorGUILayout.LabelField("Locked: " + string.Join(", ", locked.Select(x => x.target)));
                    if (GUILayout.Button("Unlock selected module/details")) Perform(() => Edit("Unlock Tower Module", r =>
                        r.locks.RemoveAll(x => locked.Any(k => k.target == x.target))));
                }
                else if (layout.poses.TryGetValue(selectedId, out var pose) && GUILayout.Button("Lock selected placement"))
                    Perform(() => Edit("Lock Tower Module", r => r.locks.Add(new LockSpec
                        { target = selectedId, part = pose.part.id, atM = TowerRecipeIO.Array(pose.position), yawDeg = pose.yaw })));
            }
            DrawCables();
            DrawAlert();
        }

        void DrawCables()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Cables", EditorStyles.boldLabel);
            var cables = layout.recipe.Cables;
            if (cables.Count > 0)
            {
                var cableIds = cables.Select(c => c.id).ToArray();
                selectedCable = Choose("Selected cable", selectedCable, cableIds);
                var selected = cables.FirstOrDefault(c => c.id == selectedCable);
                if (selected != null)
                {
                    EditorGUILayout.LabelField("Anchors", (selected.from ?? "auto") + " → " + (selected.to ?? "auto"));
                    EditorGUILayout.LabelField("Pinned", selected.pinned.ToString());
                }
            }
            cableProfile = Choose("Cable profile", cableProfile, (layout.catalog.cableProfiles ?? new TowerCableProfile[0]).Select(p => p.profileId).ToArray());
            newCableId = EditorGUILayout.TextField("New cable ID", newCableId);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("Anchor A", anchorA ?? "click a socket");
                if (GUILayout.Button("Clear", GUILayout.Width(50))) { anchorA = null; SceneView.RepaintAll(); }
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("Anchor B", anchorB ?? "click a socket");
                if (GUILayout.Button("Clear", GUILayout.Width(50))) { anchorB = null; SceneView.RepaintAll(); }
            }
            using (new EditorGUI.DisabledScope(!OnTarget))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Add auto run")) Perform(() => Edit("Add Cable Run", r => r.Cables.Add(new CableSpec
                        { id = newCableId, profile = cableProfile, auto = true, seed = Mathf.Abs(newCableId.GetHashCode()) % 1000 })));
                    using (new EditorGUI.DisabledScope(anchorA == null || anchorB == null))
                        if (GUILayout.Button("Add from anchors")) Perform(() => Edit("Add Cable From Anchors", r => r.Cables.Add(new CableSpec
                            { id = newCableId, profile = cableProfile, from = anchorA, to = anchorB, pinned = true, seed = 0 })));
                }
                if (selectedCable != null)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (GUILayout.Button("Pin run")) Perform(() => Edit("Pin Cable Run", r =>
                        {
                            var cable = r.Cables.First(c => c.id == selectedCable);
                            var plan = layout.cablePlans.FirstOrDefault(p => p.spec.id == selectedCable);
                            if (plan == null) throw new InvalidOperationException("Run does not resolve to anchors yet.");
                            cable.from = plan.from; cable.to = plan.to; cable.pinned = true;
                        }));
                        if (GUILayout.Button("Reseed run")) Perform(() => Edit("Reseed Cable Run", r =>
                        {
                            var cable = r.Cables.First(c => c.id == selectedCable);
                            cable.seed = (cable.seed ?? 0) + 1; cable.auto = true;
                        }));
                        if (GUILayout.Button("Remove run")) Perform(() => Edit("Remove Cable Run", r => r.Cables.RemoveAll(c => c.id == selectedCable)));
                    }
                }
            }
        }

        void DrawAlert()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Alert preview (edit mode, same evaluator)", EditorStyles.boldLabel);
            alertPreviewSeconds = EditorGUILayout.IntSlider("Seconds into state", alertPreviewSeconds, 0, 8);
            using (new EditorGUI.DisabledScope(!OnTarget))
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Calm")) Perform(() => Preview(TowerAlertState.Calm, 0f));
                if (GUILayout.Button("Search")) Perform(() => Preview(TowerAlertState.Search, alertPreviewSeconds));
                if (GUILayout.Button("Pursuit peak")) Perform(() => Preview(TowerAlertState.Pursuit, PeakSeconds()));
                if (GUILayout.Button("Pursuit trough")) Perform(() => Preview(TowerAlertState.Pursuit, TroughSeconds()));
            }
        }

        float PeakSeconds()
        {
            var profile = layout?.catalog?.alertProfile;
            if (profile == null || profile.blinkHz <= 0f) return 1f;
            return profile.transitionSeconds + 0.25f / profile.blinkHz;
        }

        float TroughSeconds()
        {
            var profile = layout?.catalog?.alertProfile;
            if (profile == null || profile.blinkHz <= 0f) return 1f;
            return profile.transitionSeconds + 0.75f / profile.blinkHz;
        }

        void Preview(TowerAlertState state, float seconds)
        {
            var controller = TowerAlertService.Find(SceneManager.GetActiveScene());
            if (controller == null) throw new InvalidOperationException("The active scene has no alert controller; build the section first.");
            controller.ApplyPreview(state, seconds);
            SceneView.RepaintAll();
            reportText = "preview " + state + " at " + seconds.ToString("0.00") + " s · " + controller.FixtureCount + " fixtures";
        }

        void RunSaved(string command)
        {
            if (!OnTarget || Dirty) throw new InvalidOperationException("A clean matching scene and saved recipe are required.");
            if (command == "proof")
            {
                reportText = TowerSectionProof.Render(Section);
                return;
            }
            var report = TowerSectionService.Run(command, recipePath, revision, Section.scene,
                command == "export" ? TowerRecipeIO.OutputDir + Section.id + ".svg" : null);
            reportText = TowerRecipeIO.Format(report);
        }

        static string Choose(string label, string selected, string[] items)
        {
            if (items.Length == 0) { EditorGUILayout.LabelField(label, "None"); return null; }
            int index = EditorGUILayout.Popup(label, Mathf.Max(0, Array.IndexOf(items, selected)), items);
            return items[index];
        }

        void SceneGUI(SceneView view)
        {
            if (!showPreview || !OnTarget || string.IsNullOrEmpty(draft)) return;
            RefreshLayout();
            if (layout == null) return;
            using (new Handles.DrawingScope(Color.cyan))
            {
                foreach (var pose in layout.poses.Values)
                {
                    Handles.color = pose.module.id == selectedId ? Color.yellow : Color.cyan;
                    using (new Handles.DrawingScope(Handles.color, Matrix4x4.TRS(pose.position, pose.Rotation, Vector3.one)))
                        Handles.DrawWireCube(pose.part.occupied.center, pose.part.occupied.size);
                    var p = pose.position + Vector3.up * .24f;
                    float size = HandleUtility.GetHandleSize(p) * .09f;
                    if (Handles.Button(p, Quaternion.identity, size, size, Handles.SphereHandleCap))
                    {
                        selectedId = pose.module.id;
                        Repaint();
                    }
                    Handles.Label(p + Vector3.up * .22f, pose.module.id);
                }
                Handles.color = Color.green;
                foreach (var lane in layout.paths) Handles.DrawAAPolyLine(3, lane.points.Select(p => p + Vector3.up * .08f).ToArray());
                foreach (var plan in layout.cablePlans)
                {
                    Handles.color = plan.spec.id == selectedCable ? new Color(1f, .7f, .1f) : new Color(.85f, .45f, .05f);
                    Handles.DrawAAPolyLine(4, plan.points);
                }
                foreach (var port in layout.ports)
                {
                    var p = port.Value.position + Vector3.up * .55f;
                    float size = HandleUtility.GetHandleSize(p) * .065f;
                    var facing = Quaternion.Euler(0, port.Value.yaw, 0);
                    Handles.color = port.Key == peerPort ? Color.yellow : Color.white;
                    Handles.DrawLine(p, p + facing * Vector3.forward * .27f);
                    if (layout.recipe.boundaries.Contains(port.Key) && Handles.Button(p, facing, size, size, Handles.ConeHandleCap))
                    {
                        peerPort = port.Key;
                        Repaint();
                    }
                    Handles.Label(p, port.Key);
                }
                foreach (var socket in layout.sockets)
                {
                    var p = socket.position;
                    float size = HandleUtility.GetHandleSize(p) * .05f;
                    Handles.color = socket.key == anchorA || socket.key == anchorB ? Color.magenta : new Color(.9f, .8f, .2f);
                    if (Handles.Button(p, Quaternion.identity, size, size, Handles.CubeHandleCap))
                    {
                        if (string.IsNullOrEmpty(anchorA) || !string.IsNullOrEmpty(anchorB)) { anchorA = socket.key; anchorB = null; }
                        else anchorB = socket.key;
                        Repaint();
                    }
                    Handles.Label(p + Vector3.up * .1f, socket.key);
                }
                if (moveHandle && selectedId != null && layout.poses.TryGetValue(selectedId, out var active) && active.module.attach == null)
                {
                    EditorGUI.BeginChangeCheck();
                    var moved = Handles.PositionHandle(active.position, Quaternion.identity);
                    if (EditorGUI.EndChangeCheck()) Perform(() => Edit("Move Tower Module", r =>
                    {
                        var inverse = Quaternion.Inverse(Quaternion.Euler(0, r.yawDeg, 0));
                        var local = inverse * (moved - TowerRecipeIO.Vector(r.originM));
                        r.modules.Single(m => m.id == selectedId).atM = TowerRecipeIO.Array(local);
                    }));
                }
            }
        }
    }
}
