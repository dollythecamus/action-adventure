using System;
using UnityEngine;

namespace ActionAdventure.TowerAuthoring
{
    /// <summary>
    /// A baked cable run. Endpoints are authored socket addresses (module:socket), never loose world
    /// coordinates, so moving or replacing a module carries the cable with it.
    /// </summary>
    public sealed class TowerCableRun : MonoBehaviour
    {
        public string runId;
        public string profileId;
        public string fromSocket;
        public string toSocket;
        public bool pinned;
        public int seed;
        [Tooltip("Baked anchor-to-anchor samples in this run's local space, for reattachment and diagnostics.")]
        public Vector3[] localPath = Array.Empty<Vector3>();
        public TowerCableAttachment[] attachments = Array.Empty<TowerCableAttachment>();
    }

    [Serializable]
    public sealed class TowerCableAttachment
    {
        public string id;
        public GameObject prefab;
        [Range(0f, 1f)] public float t = 0.5f;
        public Transform instance;
    }
}
