using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    [JsonObject(MemberSerialization.OptIn)]
    internal sealed class TowerRecipe
    {
        [JsonProperty(Required = Required.Always)] public int schemaVersion;
        [JsonProperty(Required = Required.Always)] public string sectionId, bandId, catalogId, styleId, purpose;
        [JsonProperty(Required = Required.Always)] public int catalogRevision, seed;
        [JsonProperty(Required = Required.Always)] public float[] originM, boundsM;
        [JsonProperty(Required = Required.Always)] public int yawDeg;
        [JsonProperty(Required = Required.Always)] public List<ModuleSpec> modules;
        [JsonProperty(Required = Required.Always)] public List<RouteSpec> routes;
        [JsonProperty(Required = Required.Always)] public List<string> boundaries;
        [JsonProperty(Required = Required.Always)] public List<LockSpec> locks;
        [JsonProperty] public List<CableSpec> cables;
        [JsonProperty] public List<JoinSpec> joins;
        [JsonProperty] public List<MarkerSpec> markers;

        internal List<CableSpec> Cables => cables ?? (cables = new List<CableSpec>());
        internal List<JoinSpec> Joins => joins ?? (joins = new List<JoinSpec>());
        internal List<MarkerSpec> Markers => markers ?? (markers = new List<MarkerSpec>());
    }

    [JsonObject(MemberSerialization.OptIn)]
    internal sealed class ModuleSpec
    {
        [JsonProperty(Required = Required.Always)] public string id, part;
        [JsonProperty] public float[] atM;
        [JsonProperty] public int? yawDeg;
        [JsonProperty] public AttachSpec attach;
    }

    [JsonObject(MemberSerialization.OptIn)]
    internal sealed class AttachSpec
    {
        [JsonProperty(Required = Required.Always)] public string port, to;
    }

    [JsonObject(MemberSerialization.OptIn)]
    internal sealed class RouteSpec
    {
        [JsonProperty(Required = Required.Always)] public string from, to, role, verb;
    }

    [JsonObject(MemberSerialization.OptIn)]
    internal sealed class LockSpec
    {
        [JsonProperty(Required = Required.Always)] public string target, part;
        [JsonProperty(Required = Required.Always)] public float[] atM;
        [JsonProperty(Required = Required.Always)] public int yawDeg;
    }

    [JsonObject(MemberSerialization.OptIn)]
    internal sealed class CableSpec
    {
        [JsonProperty(Required = Required.Always)] public string id, profile;
        [JsonProperty] public bool auto, pinned;
        [JsonProperty] public string from, to;
        [JsonProperty] public int? seed;
        [JsonProperty] public List<float[]> viaM;
        [JsonProperty] public List<CableAttachmentSpec> attachments;
    }

    [JsonObject(MemberSerialization.OptIn)]
    internal sealed class CableAttachmentSpec
    {
        [JsonProperty(Required = Required.Always)] public string id, kind;
        [JsonProperty(Required = Required.Always)] public float t;
    }

    [JsonObject(MemberSerialization.OptIn)]
    internal sealed class JoinSpec
    {
        [JsonProperty(Required = Required.Always)] public string seam, port, remoteSection, remotePort;
        [JsonProperty] public string remoteRevision;
    }

    [JsonObject(MemberSerialization.OptIn)]
    internal sealed class MarkerSpec
    {
        [JsonProperty(Required = Required.Always)] public string id, kind;
        [JsonProperty(Required = Required.Always)] public float[] atM;
        [JsonProperty] public int yawDeg;
        [JsonProperty] public string note;
    }

    internal sealed class TowerSectionTarget
    {
        internal string id, recipe, scene;
    }

    internal static class TowerRecipeIO
    {
        internal const string Base = "Assets/_Project/TowerAuthoring";
        internal const string RecipeDir = Base + "/Recipes/";
        internal const string FixtureRecipe = RecipeDir + "validation-section.json";
        internal const string Target = Base + "/ValidationSection.unity";
        internal const string Section = "validation-section";
        internal const string Catalog = Base + "/Fixtures/ValidationCatalog.asset";
        internal const string OutputDir = "Logs/TowerAuthoring/";

        internal static readonly TowerSectionTarget[] Sections =
        {
            new TowerSectionTarget { id = "validation-section", recipe = FixtureRecipe, scene = Target },
            new TowerSectionTarget { id = "service-bend", recipe = RecipeDir + "service-bend.json", scene = Base + "/ServiceBend.unity" },
            new TowerSectionTarget { id = "entry-blockout", recipe = RecipeDir + "entry-blockout.json", scene = Base + "/EntryBlockout.unity" }
        };

        internal static TowerSectionTarget SectionForRecipe(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var normalized = path.Replace('\\', '/');
            foreach (var section in Sections)
                if (string.Equals(section.recipe, normalized, StringComparison.Ordinal)) return section;
            return null;
        }

        internal static TowerSectionTarget SectionForScene(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var normalized = path.Replace('\\', '/');
            foreach (var section in Sections)
                if (string.Equals(section.scene, normalized, StringComparison.Ordinal)) return section;
            return null;
        }

        internal static TowerSectionTarget SectionById(string id)
        {
            foreach (var section in Sections) if (section.id == id) return section;
            return null;
        }

        internal static bool IsScene(string path) { return SectionForScene(path) != null; }

        internal static string MeshDir(string sectionId) { return Base + "/Meshes/" + sectionId; }

        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);
        static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            MissingMemberHandling = MissingMemberHandling.Error,
            NullValueHandling = NullValueHandling.Ignore,
            CheckAdditionalContent = true,
        };

        internal static TowerRecipe Parse(string json)
        {
            var node = JObject.Parse(json, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
            CheckShape(node, typeof(TowerRecipe));
            return node.ToObject<TowerRecipe>(JsonSerializer.Create(Settings));
        }

        static void CheckShape(JToken token, Type type)
        {
            var optional = Nullable.GetUnderlyingType(type);
            if (optional != null) type = optional;
            if (type == typeof(string) && token.Type == JTokenType.String) return;
            if (type == typeof(int) && token.Type == JTokenType.Integer) return;
            if (type == typeof(bool) && token.Type == JTokenType.Boolean) return;
            if (type == typeof(float) && (token.Type == JTokenType.Float || token.Type == JTokenType.Integer)) return;
            if ((type.IsArray || type.IsGenericType) && token is JArray list)
            {
                var element = type.IsArray ? type.GetElementType() : type.GetGenericArguments()[0];
                foreach (var item in list) CheckShape(item, element);
                return;
            }
            if (Attribute.IsDefined(type, typeof(JsonObjectAttribute)) && token is JObject obj)
            {
                foreach (var field in type.GetFields())
                {
                    var prop = (JsonPropertyAttribute)Attribute.GetCustomAttribute(field, typeof(JsonPropertyAttribute));
                    var value = obj[field.Name];
                    if (value != null) CheckShape(value, field.FieldType);
                    else if (prop.Required == Required.Always) throw new FormatException($"Missing '{field.Name}' in '{token.Path}'.");
                }
                foreach (var property in obj.Properties())
                    if (type.GetField(property.Name) == null) throw new FormatException($"Unknown field '{property.Path}'.");
                return;
            }
            throw new FormatException($"'{token.Path}' has the wrong JSON type for {type.Name}.");
        }

        internal static string Format(object value) => JsonConvert.SerializeObject(value, Formatting.Indented, Settings) + "\n";
        internal static string Hash(byte[] bytes)
        {
            using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
        }

        internal static string Scoped(string path, string prefix, string extension)
        {
            if (path == null || !path.StartsWith(prefix, StringComparison.Ordinal) || !path.EndsWith(extension, StringComparison.Ordinal))
                throw new IOException($"Expected a project-relative {extension} inside {prefix}.");
            var name = path.Substring(prefix.Length, path.Length - prefix.Length - extension.Length);
            if (!System.Text.RegularExpressions.Regex.IsMatch(name, "^[a-zA-Z0-9_-]+\\z")) throw new IOException("Invalid scoped filename: " + path);
            CheckLinks(path);
            return Path.GetFullPath(path);
        }

        internal static void CheckLinks(string path)
        {
            for (var current = Path.GetFullPath(path); current != null; current = Path.GetDirectoryName(current))
            {
                try
                {
                    if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) throw new IOException("Symlink not allowed: " + path);
                }
                catch (FileNotFoundException) { }
                catch (DirectoryNotFoundException) { }
            }
        }

        internal static (string json, string revision) Load(string path)
        {
            var bytes = File.ReadAllBytes(Scoped(path, RecipeDir, ".json"));
            return (Utf8.GetString(bytes).TrimStart('\uFEFF'), Hash(bytes));
        }

        internal static string Save(string path, string json, string revision)
        {
            var full = Scoped(path, RecipeDir, ".json");
            var bytes = Utf8.GetBytes(json);
            Replace(full, bytes, revision);
            return Hash(bytes);
        }

        internal static void Replace(string full, byte[] bytes, string expected = null)
        {
            var temp = full + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllBytes(temp, bytes);
                if (expected != null && Hash(File.ReadAllBytes(full)) != expected) throw new IOException("Revision conflict; reload the recipe before saving or building.");
                if (File.Exists(full)) File.Replace(temp, full, null);
                else if (expected == null) File.Move(temp, full);
                else throw new IOException("Revision conflict; the source file disappeared.");
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        internal static void Output(string path, string extension, string text)
        {
            var full = Scoped(path, OutputDir, extension);
            Directory.CreateDirectory(Path.GetDirectoryName(full));
            Replace(full, Utf8.GetBytes(text));
        }

        internal static float[] Array(Vector3 value) => new[] { value.x, value.y, value.z };
        internal static Vector3 Vector(float[] value) => new Vector3(value[0], value[1], value[2]);
    }
}
