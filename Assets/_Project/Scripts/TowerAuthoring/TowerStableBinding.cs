using UnityEngine;

namespace ActionAdventure.TowerAuthoring
{
    [DisallowMultipleComponent]
    public sealed class TowerStableBinding : MonoBehaviour
    {
        public string placementId;
        public string socketId;

        public Transform Resolve()
        {
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                if (!root.TryGetComponent<TowerGeneratedSection>(out _)) continue;
                foreach (Transform child in root.transform)
                {
                    var placement = child.GetComponent<TowerPlacement>();
                    if (placement == null || placement.placementId != placementId) continue;
                    if (string.IsNullOrEmpty(socketId)) return child;
                    return child.Find("Mounts/" + socketId) ?? child.Find("Ports/" + socketId);
                }
            }
            return null;
        }
    }
}
