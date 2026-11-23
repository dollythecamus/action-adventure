var sb = new System.Text.StringBuilder();
var flags = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
var asm = System.Reflection.Assembly.Load("Assembly-CSharp-Editor");
var repT = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerReport", true);
var eval = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerSectionService", true).GetMethod("Evaluate", flags);
var checkOwn = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerSceneBuild", true).GetMethod("CheckOwnership", flags);
var diagF = repT.GetField("diagnostics");
var okP = repT.GetProperty("ok");
var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/TowerAuthoring/ValidationSection.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
UnityEngine.GameObject generated = null;
UnityEngine.GameObject hand = null;
foreach (var root in scene.GetRootGameObjects())
{
    if (root.GetComponent<ActionAdventure.TowerAuthoring.TowerGeneratedSection>() != null) generated = root;
    if (root.name == "Hand Authored") hand = root;
}
sb.AppendLine("generated=" + (generated == null ? "none" : generated.name) + " hand=" + (hand == null ? "none" : hand.name));
var probe = new UnityEngine.GameObject("Binding Probe");
probe.transform.SetParent(hand.transform, false);
var binding = probe.AddComponent<ActionAdventure.TowerAuthoring.TowerStableBinding>();
binding.placementId = "run-a";
binding.socketId = "wall-bracket";
var resolvedTarget = binding.Resolve();
sb.AppendLine("resolver=" + (resolvedTarget == null ? "NULL" : resolvedTarget.name) + " path=" + (resolvedTarget == null ? "-" : resolvedTarget.parent.name + "/" + resolvedTarget.name));
UnityEngine.Object.DestroyImmediate(probe);
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/TowerAuthoring/ValidationSection.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
// positive ownership control: a valid stable binding must pass
var temp = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Additive);
try
{
    var gen = new UnityEngine.GameObject("Generated");
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(gen, temp);
    gen.AddComponent<ActionAdventure.TowerAuthoring.TowerGeneratedSection>().sectionId = "validation-section";
    var handRoot = new UnityEngine.GameObject("Hand Authored");
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(handRoot, temp);
    var good = new UnityEngine.GameObject("Good Binding");
    good.transform.SetParent(handRoot.transform, false);
    var b = good.AddComponent<ActionAdventure.TowerAuthoring.TowerStableBinding>();
    b.placementId = "run-a";
    b.socketId = "wall-bracket";
    var recipeJson = System.IO.File.ReadAllText("Assets/_Project/TowerAuthoring/Recipes/validation-section.json");
    var evalRep = System.Activator.CreateInstance(repT);
    var resolved = eval.Invoke(null, new object[] { recipeJson, evalRep, null });
    var ownRep = System.Activator.CreateInstance(repT);
    checkOwn.Invoke(null, new object[] { temp, resolved, ownRep });
    var codes = new System.Text.StringBuilder();
    System.Collections.IEnumerable ds = (System.Collections.IEnumerable)diagF.GetValue(ownRep);
    foreach (object d in ds) { var t = d.GetType(); codes.Append(t.GetProperty("code").GetValue(d, null)).Append(" "); }
    sb.AppendLine("POS ownership ok=" + okP.GetValue(ownRep, null) + " codes=" + codes);
}
catch (Exception ex) { sb.AppendLine("POS ownership EXCEPTION " + ex.GetType().Name + ": " + ex.Message); }
finally { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(temp, true); }
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/TowerAuthoring/ValidationSection.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
sb.AppendLine("restoredDirty=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty);
return sb.ToString();
