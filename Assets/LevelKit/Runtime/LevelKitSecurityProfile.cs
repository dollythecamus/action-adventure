using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [CreateAssetMenu(menuName = "Level Kit/Security Profile")]
    public sealed class LevelKitSecurityProfile : ScriptableObject
    {
        [SerializeField, Min(0.1f)] private float interactionRange = 2.6f;
        [SerializeField, Min(0.05f)] private float hackSeconds = 0.65f;
        [SerializeField, Min(0.1f)] private float sensorRange = 5.3f;
        [SerializeField, Range(1f, 179f)] private float sensorCone = 58f;
        [SerializeField, Min(0f)] private float confirmSeconds = 0.45f;

        public float InteractionRange => interactionRange;
        public float HackSeconds => hackSeconds;
        public float SensorRange => sensorRange;
        public float SensorCone => sensorCone;
        public float ConfirmSeconds => confirmSeconds;
    }
}
