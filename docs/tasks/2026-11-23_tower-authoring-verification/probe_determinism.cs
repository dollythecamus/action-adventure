var sb = new System.Text.StringBuilder();
var flags = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
var asm = System.Reflection.Assembly.Load("Assembly-CSharp-Editor");
var repT = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerReport", true);
var svc = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerSectionService", true);
var eval = svc.GetMethod("Evaluate", flags);
var io = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerRecipeIO", true);
var fmt = io.GetMethod("Format", flags);
var okP = repT.GetProperty("ok");
var placeF = repT.GetField("placements");
string[] ids = new string[] { "validation-section", "service-bend", "entry-blockout" };
int i;
for (i = 0; i < ids.Length; i++)
{
    var json = System.IO.File.ReadAllText("Assets/_Project/TowerAuthoring/Recipes/" + ids[i] + ".json");
    var r1 = System.Activator.CreateInstance(repT);
    var r2 = System.Activator.CreateInstance(repT);
    eval.Invoke(null, new object[] { json, r1, null });
    eval.Invoke(null, new object[] { json, r2, null });
    var a = (string)fmt.Invoke(null, new object[] { placeF.GetValue(r1) });
    var b = (string)fmt.Invoke(null, new object[] { placeF.GetValue(r2) });
    sb.AppendLine("DETERMINISM " + ids[i] + " ok=" + okP.GetValue(r1, null) + " placementsEqual=" + (a == b) + " bytes=" + a.Length);
}
return sb.ToString();
