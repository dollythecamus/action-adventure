var sb = new System.Text.StringBuilder();
sb.AppendLine("unity=" + UnityEngine.Application.unityVersion);
sb.AppendLine("isPlaying=" + UnityEditor.EditorApplication.isPlaying);
sb.AppendLine("isPlayingOrWillChange=" + UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode);
sb.AppendLine("frame=" + UnityEngine.Time.frameCount);
var active = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
sb.AppendLine("active=" + active.path);
sb.AppendLine("activeValid=" + active.IsValid());
sb.AppendLine("activeDirty=" + active.isDirty);
sb.AppendLine("activeLoaded=" + active.isLoaded);
sb.AppendLine("sceneCount=" + UnityEngine.SceneManagement.SceneManager.sceneCount);
int i;
for (i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
{
    var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
    sb.AppendLine("scene[" + i + "]=" + s.path + " dirty=" + s.isDirty + " loaded=" + s.isLoaded);
}
sb.AppendLine("compiling=" + UnityEditor.EditorApplication.isCompiling);
sb.AppendLine("updating=" + UnityEditor.EditorApplication.isUpdating);
return sb.ToString();
