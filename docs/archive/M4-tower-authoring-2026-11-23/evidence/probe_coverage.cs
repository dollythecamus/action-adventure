var sb = new System.Text.StringBuilder();
var flags = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
var asm = System.Reflection.Assembly.Load("Assembly-CSharp-Editor");
var isEmissive = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerAlertService", true).GetMethod("IsEmissive", flags);
string[] scenes = new string[] {
    "Assets/_Project/TowerAuthoring/ValidationSection.unity",
    "Assets/_Project/TowerAuthoring/ServiceBend.unity",
    "Assets/_Project/TowerAuthoring/EntryBlockout.unity" };
int i;
int j;
for (i = 0; i < scenes.Length; i++)
{
    var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenes[i], UnityEditor.SceneManagement.OpenSceneMode.Single);
    var roots = scene.GetRootGameObjects();
    ActionAdventure.TowerAuthoring.TowerAlertController controller = null;
    for (j = 0; j < roots.Length; j++)
    {
        controller = roots[j].GetComponentInChildren<ActionAdventure.TowerAuthoring.TowerAlertController>(true);
        if (controller != null) break;
    }
    int allLights = 0, allEmissive = 0;
    for (j = 0; j < roots.Length; j++)
    {
        allLights += roots[j].GetComponentsInChildren<UnityEngine.Light>(true).Length;
        var rs = roots[j].GetComponentsInChildren<UnityEngine.Renderer>(true);
        for (int r = 0; r < rs.Length; r++) if ((bool)isEmissive.Invoke(null, new object[] { rs[r] })) allEmissive++;
    }
    int ctlLights = controller == null ? -1 : controller.GetComponentsInChildren<UnityEngine.Light>(true).Length;
    int ctlEmissive = 0;
    if (controller != null)
    {
        var rs = controller.GetComponentsInChildren<UnityEngine.Renderer>(true);
        for (int r = 0; r < rs.Length; r++) if ((bool)isEmissive.Invoke(null, new object[] { rs[r] })) ctlEmissive++;
    }
    sb.AppendLine("COVERAGE " + scenes[i] + " lights=" + allLights + " controllerLights=" + ctlLights + " outsideLights=" + (controller == null ? -1 : allLights - ctlLights) +
                  " emissive=" + allEmissive + " controllerEmissive=" + ctlEmissive + " outsideEmissive=" + (controller == null ? -1 : allEmissive - ctlEmissive));
    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenes[i], UnityEditor.SceneManagement.OpenSceneMode.Single);
}
UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenes[0], UnityEditor.SceneManagement.OpenSceneMode.Single);
sb.AppendLine("restoredDirty=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty);
return sb.ToString();
