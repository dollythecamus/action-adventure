var sb = new System.Text.StringBuilder();
var flags = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
var asm = System.Reflection.Assembly.Load("Assembly-CSharp-Editor");
var repT = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerReport", true);
var eval = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerSectionService", true).GetMethod("Evaluate", flags);
var diagF = repT.GetField("diagnostics");
var okP = repT.GetProperty("ok");
var alertSvc = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerAlertService", true);
var validateScene = alertSvc.GetMethod("ValidateScene", flags);
var isEmissive = alertSvc.GetMethod("IsEmissive", flags);
var checkOwn = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerSceneBuild", true).GetMethod("CheckOwnership", flags);
string[] scenes = new string[] {
    "Assets/_Project/TowerAuthoring/ValidationSection.unity",
    "Assets/_Project/TowerAuthoring/ServiceBend.unity",
    "Assets/_Project/TowerAuthoring/EntryBlockout.unity" };
int i;
int j;
for (i = 0; i < scenes.Length; i++)
{
    if (UnityEditor.EditorApplication.isPlaying) { sb.AppendLine("ABORT playing"); return sb.ToString(); }
    var current = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
    if (i == 0 && current.IsValid() && current.isDirty) { sb.AppendLine("ABORT active scene dirty before audit: " + current.path); return sb.ToString(); }
    var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenes[i], UnityEditor.SceneManagement.OpenSceneMode.Single);
    var roots = scene.GetRootGameObjects();
    ActionAdventure.TowerAuthoring.TowerAlertController controller = null;
    for (j = 0; j < roots.Length; j++)
    {
        controller = roots[j].GetComponentInChildren<ActionAdventure.TowerAuthoring.TowerAlertController>(true);
        if (controller != null) break;
    }
    if (controller == null) { sb.AppendLine("SCENE " + scenes[i] + " NO CONTROLLER"); continue; }
    var p = controller.profile;
    if (p == null) { sb.AppendLine("SCENE " + scenes[i] + " NO PROFILE"); continue; }
    controller.Capture();
    controller.ApplyPreview(ActionAdventure.TowerAuthoring.TowerAlertState.Calm, 0f);
    UnityEngine.Light[] lights = controller.GetComponentsInChildren<UnityEngine.Light>(true);
    UnityEngine.Color[] calmColors = new UnityEngine.Color[lights.Length];
    float[] calmIntensity = new float[lights.Length];
    for (j = 0; j < lights.Length; j++) { calmColors[j] = lights[j].color; calmIntensity[j] = lights[j].intensity; }
    float peak = p.transitionSeconds + 0.25f / p.blinkHz;
    controller.ApplyPreview(ActionAdventure.TowerAuthoring.TowerAlertState.Pursuit, peak);
    int warm = 0;
    int red = 0;
    float worst = 0f;
    for (j = 0; j < lights.Length; j++)
    {
        var c = lights[j].color;
        float dr = UnityEngine.Mathf.Abs(c.r - p.alertColor.r);
        float dg = UnityEngine.Mathf.Abs(c.g - p.alertColor.g);
        float db = UnityEngine.Mathf.Abs(c.b - p.alertColor.b);
        float d = UnityEngine.Mathf.Max(dr, UnityEngine.Mathf.Max(dg, db));
        if (d > worst) worst = d;
        if (d > 0.02f) warm++; else red++;
    }
    UnityEngine.Renderer[] renderers = controller.GetComponentsInChildren<UnityEngine.Renderer>(true);
    var block = new UnityEngine.MaterialPropertyBlock();
    int emissive = 0;
    int emissiveRed = 0;
    int emissiveNotRed = 0;
    for (j = 0; j < renderers.Length; j++)
    {
        if (!(bool)isEmissive.Invoke(null, new object[] { renderers[j] })) continue;
        emissive++;
        if (!renderers[j].HasPropertyBlock()) { emissiveNotRed++; continue; }
        renderers[j].GetPropertyBlock(block);
        var ec = block.GetColor("_EmissionColor");
        if (ec.r > ec.g + 0.01f && ec.r > ec.b + 0.01f && ec.r > 0.001f) emissiveRed++; else emissiveNotRed++;
    }
    var rep = System.Activator.CreateInstance(repT);
    validateScene.Invoke(null, new object[] { controller.gameObject, rep });
    var codes = new System.Text.StringBuilder();
    System.Collections.IEnumerable ds = (System.Collections.IEnumerable)diagF.GetValue(rep);
    foreach (object d in ds) { var t = d.GetType(); codes.Append(t.GetProperty("code").GetValue(d, null)).Append("[").Append(t.GetProperty("id").GetValue(d, null)).Append("] "); }
    int fixtures = controller.FixtureCount;
    int markers = controller.GetComponentsInChildren<ActionAdventure.TowerAuthoring.TowerSectionMarker>(true).Length;
    int cables = controller.GetComponentsInChildren<ActionAdventure.TowerAuthoring.TowerCableRun>(true).Length;
    int placements = controller.GetComponentsInChildren<ActionAdventure.TowerAuthoring.TowerPlacement>(true).Length;
    int mantles = controller.GetComponentsInChildren<ActionAdventure.Traversal.MantlePoint>(true).Length;
    controller.ApplyPreview(ActionAdventure.TowerAuthoring.TowerAlertState.Calm, 0f);
    float restore = 0f;
    for (j = 0; j < lights.Length; j++)
    {
        float dr = UnityEngine.Mathf.Abs(lights[j].color.r - calmColors[j].r);
        float dg = UnityEngine.Mathf.Abs(lights[j].color.g - calmColors[j].g);
        float db = UnityEngine.Mathf.Abs(lights[j].color.b - calmColors[j].b);
        float di = UnityEngine.Mathf.Abs(lights[j].intensity - calmIntensity[j]);
        float d = UnityEngine.Mathf.Max(dr, UnityEngine.Mathf.Max(dg, UnityEngine.Mathf.Max(db, di)));
        if (d > restore) restore = d;
    }
    sb.AppendLine("SCENE " + scenes[i] + " fixtures=" + fixtures + " lights=" + lights.Length + " red=" + red + " warm=" + warm +
                  " worstColorDelta=" + worst.ToString("0.0000") + " emissive=" + emissive + " emissiveRed=" + emissiveRed +
                  " emissiveNotRed=" + emissiveNotRed + " valid=" + okP.GetValue(rep, null) + " codes=" + codes +
                  " markers=" + markers + " cables=" + cables + " placements=" + placements + " mantles=" + mantles +
                  " calmRestoreDelta=" + restore.ToString("0.0000"));
    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenes[i], UnityEditor.SceneManagement.OpenSceneMode.Single);
}
// negative fixture tests in a throwaway additive scene
var temp = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Additive);
try
{
    var unbound = new UnityEngine.GameObject("Unbound Light");
    unbound.AddComponent<UnityEngine.Light>();
    var rep1 = System.Activator.CreateInstance(repT);
    validateScene.Invoke(null, new object[] { unbound, rep1 });
    var c1 = new System.Text.StringBuilder();
    System.Collections.IEnumerable d1 = (System.Collections.IEnumerable)diagF.GetValue(rep1);
    foreach (object d in d1) { var t = d.GetType(); c1.Append(t.GetProperty("code").GetValue(d, null)).Append(" "); }
    sb.AppendLine("NEG unbound-light ok=" + okP.GetValue(rep1, null) + " codes=" + c1);
    UnityEngine.Object.DestroyImmediate(unbound);

    var shader = UnityEngine.Shader.Find("Universal Render Pipeline/Lit");
    var mat = new UnityEngine.Material(shader);
    mat.EnableKeyword("_EMISSION");
    mat.SetColor("_EmissionColor", UnityEngine.Color.red);
    var emissive = new UnityEngine.GameObject("Unbound Emissive");
    var mr = emissive.AddComponent<UnityEngine.MeshRenderer>();
    mr.sharedMaterial = mat;
    var rep2 = System.Activator.CreateInstance(repT);
    validateScene.Invoke(null, new object[] { emissive, rep2 });
    var c2 = new System.Text.StringBuilder();
    System.Collections.IEnumerable d2 = (System.Collections.IEnumerable)diagF.GetValue(rep2);
    foreach (object d in d2) { var t = d.GetType(); c2.Append(t.GetProperty("code").GetValue(d, null)).Append(" "); }
    sb.AppendLine("NEG unbound-emissive ok=" + okP.GetValue(rep2, null) + " codes=" + c2);
    UnityEngine.Object.DestroyImmediate(emissive);
    UnityEngine.Object.DestroyImmediate(mat);

    var baked = new UnityEngine.GameObject("Baked Lamp");
    var bl = baked.AddComponent<UnityEngine.Light>();
    bl.lightmapBakeType = UnityEngine.LightmapBakeType.Baked;
    var binding = baked.AddComponent<ActionAdventure.TowerAuthoring.TowerFixtureBinding>();
    binding.category = ActionAdventure.TowerAuthoring.TowerFixtureCategory.WorkLamp;
    binding.lights = new UnityEngine.Light[] { bl };
    var rep3 = System.Activator.CreateInstance(repT);
    validateScene.Invoke(null, new object[] { baked, rep3 });
    var c3 = new System.Text.StringBuilder();
    System.Collections.IEnumerable d3 = (System.Collections.IEnumerable)diagF.GetValue(rep3);
    foreach (object d in d3) { var t = d.GetType(); c3.Append(t.GetProperty("code").GetValue(d, null)).Append(" "); }
    sb.AppendLine("NEG baked-light ok=" + okP.GetValue(rep3, null) + " codes=" + c3);
    UnityEngine.Object.DestroyImmediate(baked);
}
finally
{
    UnityEditor.SceneManagement.EditorSceneManager.CloseScene(temp, true);
}
// ownership guard: orphan binding + direct reference into Generated
var ownTemp = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Additive);
try
{
    var gen = new UnityEngine.GameObject("Generated");
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(gen, ownTemp);
    var owner = gen.AddComponent<ActionAdventure.TowerAuthoring.TowerGeneratedSection>();
    owner.sectionId = "validation-section";
    var hand = new UnityEngine.GameObject("Hand Authored");
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(hand, ownTemp);
    var orphan = new UnityEngine.GameObject("Orphan Binding");
    orphan.transform.SetParent(hand.transform, false);
    var sbind = orphan.AddComponent<ActionAdventure.TowerAuthoring.TowerStableBinding>();
    sbind.placementId = "missing-module";
    sbind.socketId = "x";
    var refProbe = new UnityEngine.GameObject("Reference Probe");
    refProbe.transform.SetParent(hand.transform, false);
    var mp = refProbe.AddComponent<ActionAdventure.Traversal.MantlePoint>();
    var so = new UnityEditor.SerializedObject(mp);
    so.FindProperty("exit").objectReferenceValue = gen.transform;
    so.ApplyModifiedPropertiesWithoutUndo();
    var recipeJson = System.IO.File.ReadAllText("Assets/_Project/TowerAuthoring/Recipes/validation-section.json");
    var evalRep = System.Activator.CreateInstance(repT);
    var resolved = eval.Invoke(null, new object[] { recipeJson, evalRep, null });
    var ownRep = System.Activator.CreateInstance(repT);
    checkOwn.Invoke(null, new object[] { ownTemp, resolved, ownRep });
    var c4 = new System.Text.StringBuilder();
    System.Collections.IEnumerable d4 = (System.Collections.IEnumerable)diagF.GetValue(ownRep);
    foreach (object d in d4) { var t = d.GetType(); c4.Append(t.GetProperty("code").GetValue(d, null)).Append("[").Append(t.GetProperty("id").GetValue(d, null)).Append("] "); }
    sb.AppendLine("NEG ownership ok=" + okP.GetValue(ownRep, null) + " codes=" + c4);
}
catch (Exception ex) { sb.AppendLine("NEG ownership EXCEPTION " + ex.GetType().Name + ": " + ex.Message); }
finally
{
    UnityEditor.SceneManagement.EditorSceneManager.CloseScene(ownTemp, true);
}
UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenes[0], UnityEditor.SceneManagement.OpenSceneMode.Single);
sb.AppendLine("restored=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().path + " dirty=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty);
return sb.ToString();
