using System.Collections.Generic;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace ActionAdventure.LevelKit.Editor
{
    internal static class LevelKitSurface
    {
        static readonly ShaderTagId LightMode = new ShaderTagId("LightMode");
        static readonly Dictionary<Shader, CullRule[]> CullRules = new();
        static RenderPipelineAsset pipeline;

        readonly struct CullRule
        {
            internal readonly string Pass;
            internal readonly string Property;
            internal readonly CullMode Literal;

            internal CullRule(string pass, string property, CullMode literal)
            { Pass = pass; Property = property; Literal = literal; }
        }

        static LevelKitSurface() => EditorApplication.projectChanged += CullRules.Clear;

        internal static bool TryHit(Ray ray, int visibleLayers, out Vector3 point, out Vector3 normal) =>
            TryHit(ray, visibleLayers, default, out point, out normal, out _);

        internal static bool TryHit(Ray ray, int visibleLayers, Scene scene, out Vector3 point, out Vector3 normal, out MeshFilter hit)
        {
            point = normal = Vector3.zero;
            hit = null;
            float nearest = float.PositiveInfinity;
            foreach (var filter in Object.FindObjectsByType<MeshFilter>())
            {
                var go = filter.gameObject;
                var mesh = filter.sharedMesh;
                if (mesh == null || (visibleLayers & (1 << go.layer)) == 0 || !go.scene.isLoaded ||
                    !go.scene.IsValid() || (scene.IsValid() && go.scene != scene) ||
                    UnityEditor.SceneManagement.EditorSceneManager.IsPreviewScene(go.scene) ||
                    SceneVisibilityManager.instance.IsHidden(go)) continue;
                var renderer = filter.GetComponent<MeshRenderer>();
                if (renderer == null || !renderer.enabled || renderer.forceRenderingOff ||
                    !renderer.bounds.IntersectRay(ray, out float boundsDistance) || boundsDistance > nearest) continue;

                // Transform the direction without normalizing: the ray parameter stays in world units.
                var toLocal = filter.transform.worldToLocalMatrix;
                var origin = toLocal.MultiplyPoint3x4(ray.origin);
                var direction = toLocal.MultiplyVector(ray.direction);
                var materials = renderer.sharedMaterials;
                using var snapshot = MeshUtility.AcquireReadOnlyMeshData(mesh);
                var data = snapshot[0];
                if (data.vertexCount == 0) continue;
                using var vertices = new NativeArray<Vector3>(data.vertexCount, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
                data.GetVertices(vertices);
                for (int s = 0; s < data.subMeshCount; s++)
                {
                    var sub = data.GetSubMesh(s);
                    if (sub.topology != MeshTopology.Triangles || sub.indexCount < 3) continue;
                    bool showFront = false, showBack = false;
                    // Unity draws the last submesh again with any surplus materials.
                    int materialEnd = s == data.subMeshCount - 1 ? materials.Length : Mathf.Min(s + 1, materials.Length);
                    for (int m = s; m < materialEnd; m++)
                    {
                        var material = materials[m];
                        if (material == null) continue;
                        IncludeVisibleFaces(material, ref showFront, ref showBack);
                    }
                    if (!showFront && !showBack) continue;
                    using var indices = new NativeArray<int>(sub.indexCount, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
                    data.GetIndices(indices, s, true);
                    for (int i = 0; i + 2 < indices.Length; i += 3)
                    {
                        var a = vertices[indices[i]];
                        var e1 = vertices[indices[i + 1]] - a;
                        var e2 = vertices[indices[i + 2]] - a;
                        if (!Intersect(origin - a, direction, e1, e2, showFront, showBack, out float distance) || distance >= nearest) continue;
                        nearest = distance;
                        hit = filter;
                        normal = toLocal.transpose.MultiplyVector(Vector3.Cross(e1, e2)).normalized;
                        if (Vector3.Dot(normal, ray.direction) > 0) normal = -normal;
                    }
                }
            }
            if (float.IsPositiveInfinity(nearest)) return false;
            point = ray.GetPoint(nearest);
            return true;
        }

        static void IncludeVisibleFaces(Material material, ref bool front, ref bool back)
        {
            var current = GraphicsSettings.currentRenderPipeline;
            if (pipeline != current)
            {
                pipeline = current;
                CullRules.Clear();
            }
            var shader = material.shader;
            if (shader != null)
            {
                if (!CullRules.TryGetValue(shader, out var rules)) CullRules[shader] = rules = ReadCullRules(shader);
                if (rules.Length > 0)
                {
                    foreach (var rule in rules)
                    {
                        if (!material.GetShaderPassEnabled(rule.Pass)) continue;
                        Include(rule.Property != null && material.HasProperty(rule.Property) ? (CullMode)material.GetInt(rule.Property) : rule.Literal,
                            ref front, ref back);
                    }
                    return;
                }
            }
            Include(material.HasProperty("_Cull") ? (CullMode)material.GetInt("_Cull") :
                material.HasProperty("_CullMode") ? (CullMode)material.GetInt("_CullMode") : CullMode.Back, ref front, ref back);
        }

        static void Include(CullMode cull, ref bool front, ref bool back)
        {
            front |= cull != CullMode.Front;
            back |= cull != CullMode.Back;
        }

        static CullRule[] ReadCullRules(Shader shader)
        {
            // Pass.SourceCode is the program body; literal and inherited ShaderLab states live in the imported shader.
            var data = ShaderUtil.GetShaderData(shader);
            int active = data.ActiveSubshaderIndex;
            if (active < 0 || active >= data.SerializedSubshaderCount) return System.Array.Empty<CullRule>();
            var subshader = data.GetSerializedSubshader(active);
            using var imported = new SerializedObject(shader);
            var passes = imported.FindProperty($"m_ParsedForm.m_SubShaders.Array.data[{active}].m_Passes");
            if (subshader == null || passes == null || !passes.isArray || passes.arraySize != subshader.PassCount) return System.Array.Empty<CullRule>();
            var visible = new List<CullRule>();
            for (int i = 0; i < passes.arraySize; i++)
            {
                var pass = subshader.GetPass(i);
                if (pass.IsGrabPass) continue;
                string tag = pass.FindTagValue(LightMode).name;
                if (string.IsNullOrEmpty(tag)) tag = pipeline != null ? "SRPDEFAULTUNLIT" : "ALWAYS";
                if (!IsColorPass(tag)) continue;
                var culling = passes.GetArrayElementAtIndex(i).FindPropertyRelative("m_State.culling");
                var value = culling?.FindPropertyRelative("val");
                var parameter = culling?.FindPropertyRelative("name")?.stringValue;
                if (value == null) continue;
                var literal = value.floatValue >= 0 && value.floatValue <= 2 ? (CullMode)(int)value.floatValue : CullMode.Back;
                visible.Add(new CullRule(tag, string.IsNullOrEmpty(parameter) || parameter[0] == '<' ? null : parameter, literal));
            }
            return visible.ToArray();
        }

        static bool IsColorPass(string tag) => tag.ToUpperInvariant() is "SRPDEFAULTUNLIT" or "UNIVERSALFORWARD" or "UNIVERSALFORWARDONLY" or
            "UNIVERSALGBUFFER" or "LIGHTWEIGHTFORWARD" or "UNIVERSAL2D" or "ALWAYS" or "FORWARDBASE" or "DEFERRED";

        static bool Intersect(Vector3 relative, Vector3 direction, Vector3 edge1, Vector3 edge2, bool showFront, bool showBack, out float distance)
        {
            distance = 0;
            var p = Vector3.Cross(direction, edge2);
            float determinant = Vector3.Dot(edge1, p);
            if (Mathf.Abs(determinant) < 1e-9f || !(determinant > 0f ? showFront : showBack)) return false;
            float u = Vector3.Dot(relative, p) / determinant;
            if (u < 0 || u > 1) return false;
            var q = Vector3.Cross(relative, edge1);
            float v = Vector3.Dot(direction, q) / determinant;
            if (v < 0 || u + v > 1) return false;
            distance = Vector3.Dot(edge2, q) / determinant;
            return distance > 0;
        }

        internal static Pose Mount(LevelKitProp prop, Vector3 point, Vector3 normal, float twist, float offset)
        {
            var up = prop.KeepUprightOnFloors && normal.y > .707f ? Vector3.up : normal;
            var heading = Vector3.ProjectOnPlane(Mathf.Abs(up.y) > .707f ? Vector3.forward : Vector3.up, up);
            return new Pose(point + normal * offset, Quaternion.LookRotation(heading, up) * Quaternion.Euler(0, twist, 0));
        }
    }
}
