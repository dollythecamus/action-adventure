using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    [AddComponentMenu("Level Kit/Cable Run")]
    public sealed class LevelKitCableRun : MonoBehaviour
    {
        const int Sides = 12;
        const int MaxStrands = 8;
        const int MaxSegments = 256;
        const float SegmentSpacing = .25f;

        [SerializeField, Tooltip("A child endpoint or a transform on a visible support.")]
        Transform start;
        [SerializeField, Tooltip("A child endpoint or a transform on a visible support.")]
        Transform end;
        [SerializeField, Tooltip("Offset from the span midpoint, in this object's local axes. Negative Y adds sag.")]
        Vector3 bow = new Vector3(0f, -.25f, 0f);
        [SerializeField, Min(.001f)] float radius = .025f;
        [SerializeField, Range(1, MaxStrands)] int strands = 1;
        [SerializeField, Min(0f)] float separation = .08f;

        MeshFilter filter;
        Mesh generated;
        Vector3 lastStart, lastEnd, lastBow;
        float lastRadius, lastSeparation;
        int lastStrands;

        /// <summary>
        /// Connects the endpoint positions with a quadratic span. Bow is the exact offset
        /// at its midpoint in the run's local space. Radius and strand spacing are local units;
        /// use uniform run scale to keep sections round. The MeshRenderer supplies the material.
        /// </summary>
        public void Configure(Transform start, Transform end, Vector3 bow, float radius, int strands = 1, float separation = .08f)
        {
            this.start = start;
            this.end = end;
            this.bow = bow;
            this.radius = Mathf.Max(.001f, radius);
            this.strands = Mathf.Clamp(strands, 1, MaxStrands);
            this.separation = Mathf.Max(0f, separation);
            if (isActiveAndEnabled) Refresh();
        }

        void OnEnable() => Refresh();
        void Update() => Refresh();
        void OnDisable() => Release();

        void Refresh()
        {
            // The catalog reads prefab assets directly for ghosts. Never attach generated
            // data to a persistent prefab; scene instances (including Prefab Mode) own it.
            if (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded) return;
            if (!start || !end)
            {
                Release();
                return;
            }

            var a = transform.InverseTransformPoint(start.position);
            var b = transform.InverseTransformPoint(end.position);
            var chord = b - a;
            if (chord.sqrMagnitude < .000001f)
            {
                Release();
                return;
            }

            var thickness = Mathf.Max(.001f, radius);
            var count = Mathf.Clamp(strands, 1, MaxStrands);
            var gap = Mathf.Max(0f, separation);
            if (generated && a.Equals(lastStart) && b.Equals(lastEnd) && bow.Equals(lastBow)
                && thickness == lastRadius && count == lastStrands && gap == lastSeparation) return;

            if (!filter) filter = GetComponent<MeshFilter>();
            if (!generated)
            {
                generated = new Mesh { name = "Level Kit Cable (generated)", hideFlags = HideFlags.HideAndDontSave };
                generated.MarkDynamic();
            }
            BuildMesh(generated, a, chord, bow, thickness, count, gap);
            if (filter.sharedMesh != generated) filter.sharedMesh = generated;
            lastStart = a;
            lastEnd = b;
            lastBow = bow;
            lastRadius = thickness;
            lastStrands = count;
            lastSeparation = gap;
        }

        void Release()
        {
            if (!generated) return;
            if (filter && filter.sharedMesh == generated) filter.sharedMesh = null;
            if (Application.IsPlaying(gameObject)) Destroy(generated);
            else DestroyImmediate(generated);
            generated = null;
        }

        static void BuildMesh(Mesh mesh, Vector3 start, Vector3 chord, Vector3 bow, float radius, int strands, float separation)
        {
            // An even segment count samples the exact midpoint; the speed bound keeps
            // longer spans and deeper bows from stretching ring spacing unnecessarily.
            int segments = 2 * Mathf.CeilToInt(Mathf.Clamp((chord.magnitude + 4f * bow.magnitude)
                / (2f * SegmentSpacing), 1f, MaxSegments / 2f));
            int ringSize = Sides + 1; // duplicate UV seam
            int surfaceSize = (segments + 1) * ringSize;
            int strandSize = surfaceSize + 2 * ringSize; // flat cap rims plus their centers
            var vertices = new Vector3[strands * strandSize];
            var normals = new Vector3[vertices.Length];
            var uv = new Vector2[vertices.Length];
            var indices = new int[strands * (segments + 1) * Sides * 6];
            var forward = chord.normalized;
            var across = Vector3.Cross(forward, bow.normalized);
            if (across.sqrMagnitude < .000001f)
                across = Vector3.Cross(forward, Mathf.Abs(forward.y) < .99f ? Vector3.up : Vector3.forward);
            across.Normalize();

            int index = 0;
            for (int strand = 0; strand < strands; strand++)
            {
                int first = strand * strandSize;
                var offset = (strand - (strands - 1) * .5f) * separation * across;
                float distance = 0f;
                Vector3 previous = start + offset;
                for (int ring = 0; ring <= segments; ring++)
                {
                    float t = (float)ring / segments;
                    var center = start + chord * t + bow * (4f * t * (1f - t)) + offset;
                    var tangent = (chord + bow * (4f - 8f * t)).normalized;
                    if (tangent == Vector3.zero) tangent = forward;
                    var radialUp = Vector3.Cross(across, tangent).normalized;
                    distance += Vector3.Distance(previous, center);
                    previous = center;
                    int row = first + ring * ringSize;
                    for (int side = 0; side <= Sides; side++)
                    {
                        float u = (float)side / Sides;
                        float angle = side == Sides ? 0f : u * (2f * Mathf.PI);
                        float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
                        var normal = radialUp * cos + across * sin;
                        int v = row + side;
                        vertices[v] = center + radius * normal;
                        normals[v] = normal;
                        uv[v] = new Vector2(u, distance);
                        if (side == Sides) continue;

                        if (ring < segments)
                        {
                            int next = v + ringSize;
                            indices[index++] = v;
                            indices[index++] = v + 1;
                            indices[index++] = next;
                            indices[index++] = v + 1;
                            indices[index++] = next + 1;
                            indices[index++] = next;
                        }
                        if (ring == 0 || ring == segments)
                        {
                            bool isStart = ring == 0;
                            int cap = first + surfaceSize + (isStart ? 0 : ringSize);
                            int rim = cap + 1 + side;
                            vertices[cap] = center;
                            normals[cap] = isStart ? -tangent : tangent;
                            uv[cap] = new Vector2(.5f, .5f);
                            vertices[rim] = vertices[v];
                            normals[rim] = normals[cap];
                            uv[rim] = new Vector2(.5f + .5f * cos, .5f + .5f * sin);
                            int nextRim = cap + 1 + (side + 1) % Sides;
                            indices[index++] = cap;
                            indices[index++] = isStart ? nextRim : rim;
                            indices[index++] = isStart ? rim : nextRim;
                        }
                    }
                }
            }

            mesh.Clear();
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.triangles = indices;
        }
    }
}
