var sb = new System.Text.StringBuilder();
var flags = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
var asm = System.Reflection.Assembly.Load("Assembly-CSharp-Editor");
var svc = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerSectionService", true);
var repT = asm.GetType("ActionAdventure.EditorTools.TowerAuthoring.TowerReport", true);
var eval = svc.GetMethod("Evaluate", flags);
var run = svc.GetMethod("Run", flags);
var diagF = repT.GetField("diagnostics");
var okP = repT.GetProperty("ok");
var placeF = repT.GetField("placements");
var cableF = repT.GetField("cableCount");
var dir = "Assets/_Project/TowerAuthoring/Recipes/";
string[] ids = new string[] { "validation-section", "service-bend", "entry-blockout" };
string[] revs = new string[] {
    "ae60592c6e73f6a211a9389bdc711aed3b1a41d3fa8d6408304d5674ed87fad3",
    "9dc07576b98ac53ffb264fe7789a96227bd31c4c070f24f04f2ed316eddc51bc",
    "ea1a889065029b6d4d1becaa7f4093ca9160762a4ef065f4db443c4a03111a59" };
int i;
for (i = 0; i < ids.Length; i++)
{
    var path = dir + ids[i] + ".json";
    try
    {
        var rep = run.Invoke(null, new object[] { "validate", path, revs[i], null, null, false, false });
        var ok = (bool)okP.GetValue(rep, null);
        var places = ((System.Collections.ICollection)placeF.GetValue(rep)).Count;
        var cables = cableF.GetValue(rep);
        var codes = new System.Text.StringBuilder();
        System.Collections.IEnumerable ds = (System.Collections.IEnumerable)diagF.GetValue(rep);
        foreach (object d in ds) { var t = d.GetType(); codes.Append(t.GetProperty("code").GetValue(d, null)).Append(" "); }
        sb.AppendLine("VALIDATE " + ids[i] + " ok=" + ok + " placements=" + places + " cables=" + cables + " diags=" + codes);
    }
    catch (Exception ex) { sb.AppendLine("VALIDATE " + ids[i] + " EXCEPTION " + ex.GetType().Name + ": " + ex.Message); }
}
try
{
    var rep = run.Invoke(null, new object[] { "validate", dir + "validation-section.json", "0", null, null, false, false });
    sb.Append("STALE-REV ok=").Append(okP.GetValue(rep, null)).Append(" codes=");
    System.Collections.IEnumerable ds = (System.Collections.IEnumerable)diagF.GetValue(rep);
    foreach (object d in ds) { var t = d.GetType(); sb.Append(t.GetProperty("code").GetValue(d, null)).Append(" "); }
    sb.AppendLine();
}
catch (Exception ex) { sb.AppendLine("STALE-REV EXCEPTION " + ex.GetType().Name + ": " + ex.Message); }
string[] mutants = new string[] {
    "val-bad-anchor.json", "val-orphan-lock.json", "entry-stale-seam.json",
    "entry-no-boundary.json", "val-duplicate-id.json", "entry-unknown-profile.json" };
string[] expect = new string[] {
    "broken-cable-anchor", "orphan-lock", "stale-seam", "missing-boundary", "duplicate-id", "unknown-cable-profile" };
for (i = 0; i < mutants.Length; i++)
{
    var rep = System.Activator.CreateInstance(repT);
    var json = System.IO.File.ReadAllText("/var/lib/hermes/.hermes/cache/scratch/verify/" + mutants[i]);
    try
    {
        eval.Invoke(null, new object[] { json, rep, null });
        var codes = new System.Text.StringBuilder();
        System.Collections.IEnumerable ds = (System.Collections.IEnumerable)diagF.GetValue(rep);
        foreach (object d in ds) { var t = d.GetType(); codes.Append(t.GetProperty("code").GetValue(d, null)).Append(" "); }
        var text = codes.ToString();
        sb.AppendLine("NEG " + mutants[i] + " ok=" + okP.GetValue(rep, null) + " expect=" + expect[i] +
                      " present=" + text.Contains(expect[i]) + " codes=" + text);
    }
    catch (Exception ex) { sb.AppendLine("NEG " + mutants[i] + " EXCEPTION " + ex.GetType().Name + ": " + ex.Message); }
}
return sb.ToString();
