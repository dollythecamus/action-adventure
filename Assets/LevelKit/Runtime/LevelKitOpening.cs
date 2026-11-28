using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [DisallowMultipleComponent]
    public sealed class LevelKitOpening : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float width = 2f;
        [SerializeField, Min(0.01f)] private float height = 3.5f;

        public float Width => width;
        public float Height => height;
    }
}
