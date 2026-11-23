var sb = new System.Text.StringBuilder();
sb.AppendLine("playing=" + UnityEditor.EditorApplication.isPlaying);
sb.AppendLine("mantleCount=" + ActionAdventure.Traversal.MantlePoint.Count);
foreach (ActionAdventure.Traversal.MantlePoint mp in ActionAdventure.Traversal.MantlePoint.All)
{
    sb.AppendLine("mantle=" + mp.name + " normal=" + mp.EntryNormal.x.ToString("0.000") + "," + mp.EntryNormal.y.ToString("0.000") + "," + mp.EntryNormal.z.ToString("0.000") +
                  " exit=" + (mp.HasExit ? mp.Exit.position.ToString("0.00") : "none"));
}
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
sb.AppendLine("scene=" + scene.path);
ActionAdventure.TowerAuthoring.TowerAlertController controller = null;
foreach (var root in scene.GetRootGameObjects())
{
    controller = root.GetComponentInChildren<ActionAdventure.TowerAuthoring.TowerAlertController>(true);
    if (controller != null) break;
}
sb.AppendLine("controller=" + (controller == null ? "none" : controller.FixtureCount + " fixtures state=" + controller.state));
return sb.ToString();
