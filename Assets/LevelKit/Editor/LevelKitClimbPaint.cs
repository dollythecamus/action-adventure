using System.Linq;
using ActionAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ActionAdventure.LevelKit.Editor
{
    internal sealed class LevelKitClimbPaint
    {
        enum Mode { Off, Paint, Erase }
        const float FaceTolerance = .035f;
        const float TriggerDepth = .08f;
        const string PaintAction = "Paint climb region";
        const string EraseAction = "Erase climb region";
        static readonly Color PaintColor = new Color(1f, .68f, .22f, .9f);
        static readonly Color EraseColor = new Color(1f, .32f, .25f, .9f);
        Mode mode;
        Face? pending;
        float width = .48f;
        string status;

        internal bool Active => mode != Mode.Off;

        internal readonly struct Face
        {
            internal readonly MeshFilter Surface;
            internal readonly Vector3 Point, Outward;
            internal Face(MeshFilter surface, Vector3 point, Vector3 outward)
            { Surface = surface; Point = point; Outward = outward; }
            internal Vector3 Lateral => Vector3.Cross(Vector3.up, Outward);
        }

        internal readonly struct Draft
        {
            internal readonly Face Face;
            internal readonly Vector3 Approach, Exit;
            internal readonly float Width;
            internal Draft(Face face, Vector3 approach, Vector3 exit, float width)
            { Face = face; Approach = approach; Exit = exit; Width = width; }
        }

        internal void Stop() { mode = Mode.Off; pending = null; status = null; }

        internal bool DrawControls()
        {
            bool started = false;
            using (new EditorGUI.DisabledScope(!LevelKitAssembly.EditingScene))
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(mode == Mode.Paint ? "Stop paint (Esc)" : "Paint Climb")) started = Switch(Mode.Paint);
                if (GUILayout.Button(mode == Mode.Erase ? "Stop erase (Esc)" : "Erase Climb")) started = Switch(Mode.Erase);
            }
            if (mode == Mode.Paint)
                width = Mathf.Clamp(EditorGUILayout.FloatField("Region width (m)", width), .2f, 6f);
            if (Active)
                EditorGUILayout.HelpBox(status ?? Instruction, status == null ? MessageType.Info : MessageType.Warning);
            return started;
        }

        string Instruction => mode == Mode.Erase ? "Click a painted region on its marked side. Esc stops." : pending.HasValue
            ? "Click the solid landing beyond the face. Esc clears the face selection."
            : "Click a vertical wall face, then the landing beyond it. Esc stops.";

        bool Switch(Mode next)
        {
            if (mode == next) { Stop(); SceneView.RepaintAll(); return false; }
            mode = next;
            pending = null;
            status = null;
            if (SceneView.lastActiveSceneView is SceneView view)
            {
                view.wantsMouseMove = true;
                view.Focus();
            }
            SceneView.RepaintAll();
            return true;
        }

        internal void SceneGui(SceneView view, Scene scene, MovementProfile profile, EditorWindow owner)
        {
            if (view != SceneView.lastActiveSceneView) return;
            var e = Event.current;
            if (e.type == EventType.MouseMove || e.type == EventType.MouseLeaveWindow) view.Repaint();
            if (e.alt || e.control || e.command) return;
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
            {
                if (pending.HasValue) { pending = null; status = null; } else Stop();
                e.Use(); owner.Repaint(); view.Repaint(); return;
            }
            int control = GUIUtility.GetControlID(FocusType.Passive);
            if (e.type == EventType.Layout) HandleUtility.AddDefaultControl(control);
            bool click = e.type == EventType.MouseDown && e.button == 0 && HandleUtility.nearestControl == control;
            if (!(e.type == EventType.Repaint || click) || !new Rect(Vector2.zero, view.position.size).Contains(e.mousePosition)) return;
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            int layers = view.camera != null ? view.camera.cullingMask : -1;
            string hint = Instruction;
            if (mode == Mode.Paint && pending is Face face && face.Surface != null && face.Surface.gameObject.scene == scene)
            {
                Draft draft = default;
                bool valid = LevelKitSurface.TryHit(ray, layers, scene, out var exit, out var normal, out _) && normal.y > .9f &&
                    TryDraft(face, exit, width, profile, out draft, out hint);
                if (valid)
                {
                    if (click)
                    {
                        var made = Add(draft);
                        Selection.activeGameObject = made.gameObject;
                        pending = null;
                        status = null;
                    }
                    else DrawDraft(draft, profile);
                }
                else
                {
                    if (click) status = hint;
                    else DrawContact(face, width, PaintColor);
                }
            }
            else if (TryFace(ray, layers, scene, out var hit))
            {
                var marked = Find(hit);
                if (mode == Mode.Erase)
                {
                    hint = marked != null ? "Click to erase this climb region." : "No painted climb here.";
                    if (click && marked != null) { Erase(marked); status = null; }
                    else if (!click && marked != null)
                    {
                        using var scope = new Handles.DrawingScope(EraseColor, marked.transform.localToWorldMatrix);
                        Handles.DrawWireCube(marked.Volume.center, marked.Volume.size);
                    }
                }
                else if (click)
                {
                    if (marked != null) status = "Already painted here. Select its marker to edit, or erase it first.";
                    else { pending = hit; status = null; }
                }
                else DrawContact(hit, width, PaintColor);
            }
            else if (click) status = "Point at a visible vertical structure in the active scene.";

            if (click) { e.Use(); owner.Repaint(); view.Repaint(); }
            else
            {
                Handles.BeginGUI();
                GUI.Label(new Rect(12f, view.position.height - 74f, Mathf.Min(420f, view.position.width - 24f), 21f),
                    hint ?? "Click to paint this face and landing.", EditorStyles.helpBox);
                Handles.EndGUI();
            }
        }

        internal static bool TryFace(Ray ray, int layers, Scene scene, out Face face)
        {
            face = default;
            if (!LevelKitSurface.TryHit(ray, layers, scene, out var point, out var n, out var surface) || Mathf.Abs(n.y) > .1f ||
                surface.GetComponentInParent<LevelKitProp>() != null || surface.GetComponentInParent<PlayerMotor>() != null) return false;
            face = new Face(surface, point, Vector3.ProjectOnPlane(n, Vector3.up).normalized);
            return true;
        }

        internal static bool TryDraft(Face face, Vector3 exit, float width, MovementProfile profile, out Draft draft, out string reason)
        {
            draft = default;
            reason = null;
            var scene = face.Surface.gameObject.scene;
            var physics = scene.GetPhysicsScene();
            Physics.SyncTransforms();
            float radius = profile != null ? profile.bodyRadius : .32f;
            var fromFace = exit - face.Point;
            if (Vector3.Dot(fromFace, face.Outward) > -radius - .055f)
                reason = "Pick a landing at least one player radius beyond the painted face.";
            else if (Mathf.Abs(Vector3.Dot(fromFace, face.Lateral)) > width*.5f)
                reason = "Pick the landing in line with the painted region.";
            else if (!FindGround(physics, scene, exit + Vector3.up*.08f, .20f, out var land))
                reason = "No solid surface immediately under that landing.";
            else if (!FindGround(physics, scene, face.Point + face.Outward * Mathf.Max(radius + .22f, .6f) + Vector3.up*.07f, 8f, out var approach))
                reason = "No supported approach below this side of the wall.";
            else if (land.y - approach.y < .3f)
                reason = "The landing must be above the approach.";
            else if (profile != null && (LevelKitGuides.Blocked(physics, land, profile) || LevelKitGuides.Blocked(physics, approach, profile)))
                reason = "The standing capsule is blocked on the approach or landing.";
            else
            {
                draft = new Draft(face, approach, land, width);
                return true;
            }
            return false;
        }

        static bool FindGround(PhysicsScene physics, Scene scene, Vector3 from, float depth, out Vector3 point)
        {
            bool hit = physics.Raycast(from, Vector3.down, out var floor, depth, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            point = floor.point;
            return hit && floor.normal.y > .9f && floor.collider.gameObject.scene == scene &&
                floor.collider.GetComponentInParent<PlayerMotor>() == null;
        }

        internal static LevelKitClimb Find(Face hit) => Object.FindObjectsByType<LevelKitClimb>()
            .Where(p => p.IsPainted && p.PaintedSurface == hit.Surface &&
                Vector3.Dot(p.Outward, hit.Outward) > .98f && IsWithin(p, hit.Point))
            .OrderBy(p => (p.Volume.bounds.center - hit.Point).sqrMagnitude).FirstOrDefault();

        static bool IsWithin(LevelKitClimb route, Vector3 hit)
        {
            var box = route.Volume;
            var p = box.transform.InverseTransformPoint(hit) - box.center;
            var e = box.size*.5f;
            return Mathf.Abs(p.x) <= e.x && Mathf.Abs(p.y) <= e.y + FaceTolerance && Mathf.Abs(p.z) <= e.z + FaceTolerance;
        }

        internal static LevelKitClimb Add(Draft draft)
        {
            var face = draft.Face;
            var host = face.Surface.GetComponentInParent<LevelKitPiece>()?.transform ?? face.Surface.transform;
            var go = new GameObject("Painted Climb");
            SceneManager.MoveGameObjectToScene(go, host.gameObject.scene);
            go.transform.SetPositionAndRotation(face.Point, Quaternion.LookRotation(-face.Outward));
            go.transform.SetParent(host, true);
            var route = go.AddComponent<LevelKitClimb>();
            var volume = route.Volume;
            volume.isTrigger = true;
            var scale = go.transform.lossyScale;
            volume.center = go.transform.InverseTransformPoint(Center(draft));
            volume.size = new Vector3(draft.Width/Mathf.Abs(scale.x), (draft.Exit.y-draft.Approach.y)/Mathf.Abs(scale.y), TriggerDepth/Mathf.Abs(scale.z));
            using var data = new SerializedObject(route);
            data.FindProperty("approach").objectReferenceValue = Marker(go.transform, "Approach", draft.Approach);
            data.FindProperty("exit").objectReferenceValue = Marker(go.transform, "Mantle Exit", draft.Exit);
            data.FindProperty("heightBandLow").floatValue = .12f;
            data.FindProperty("heightBandHigh").floatValue = draft.Exit.y - draft.Approach.y + .15f;
            data.FindProperty("painted").boolValue = true;
            data.FindProperty("paintedSurface").objectReferenceValue = face.Surface;
            data.ApplyModifiedPropertiesWithoutUndo();
            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName(PaintAction);
            Undo.RegisterCreatedObjectUndo(go, PaintAction);
            EditorSceneManager.MarkSceneDirty(go.scene);
            return route;
        }

        static Transform Marker(Transform parent, string name, Vector3 world)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.position = world;
            return t;
        }

        internal static void Erase(LevelKitClimb route)
        {
            if (route == null || !route.IsPainted) return;
            var scene = route.gameObject.scene;
            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName(EraseAction);
            Undo.DestroyObjectImmediate(route.gameObject);
            EditorSceneManager.MarkSceneDirty(scene);
        }

        internal static void DrawEditableMarkers(LevelKitClimb route)
        {
            foreach (var marker in new[]{ route.Approach, route.Exit })
            {
                if (marker == null) continue;
                EditorGUI.BeginChangeCheck();
                Vector3 next = Handles.PositionHandle(marker.position, Quaternion.identity);
                if (!EditorGUI.EndChangeCheck()) continue;
                Undo.RecordObject(marker, "Move climb marker");
                marker.position = next;
                EditorSceneManager.MarkSceneDirty(route.gameObject.scene);
            }
        }

        static Vector3 Center(Draft d) => new Vector3(d.Face.Point.x, (d.Approach.y+d.Exit.y)*.5f, d.Face.Point.z);

        static void DrawContact(Face face, float width, Color color)
        {
            using var scope = new Handles.DrawingScope(color);
            var span = face.Lateral * (width*.5f);
            Handles.DrawAAPolyLine(3, face.Point-span, face.Point+span);
            Handles.ArrowHandleCap(0, face.Point, Quaternion.LookRotation(face.Outward), .5f, EventType.Repaint);
        }

        static void DrawDraft(Draft draft, MovementProfile profile)
        {
            DrawContact(draft.Face, draft.Width, PaintColor);
            using (new Handles.DrawingScope(PaintColor, Matrix4x4.TRS(Center(draft), Quaternion.LookRotation(-draft.Face.Outward), Vector3.one)))
                Handles.DrawWireCube(Vector3.zero, new Vector3(draft.Width, draft.Exit.y-draft.Approach.y, TriggerDepth));
            using (new Handles.DrawingScope(PaintColor))
            {
                Handles.DrawDottedLine(draft.Approach, draft.Exit, 4f);
                Handles.Label(draft.Approach, "Approach");
                Handles.Label(draft.Exit, "Mantle exit");
            }
            if (profile != null) LevelKitGuides.Stances(draft.Exit, draft.Face.Outward, profile);
        }
    }
}
