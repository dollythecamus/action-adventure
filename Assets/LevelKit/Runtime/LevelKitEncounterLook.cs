using ActionAdventure.Enemies;
using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [DisallowMultipleComponent, RequireComponent(typeof(LevelKitLookPreview))]
    public sealed class LevelKitEncounterLook : MonoBehaviour
    {
        [SerializeField] private LevelKitSensor sensor;
        [SerializeField] private PursuerBrain pursuer;
        private LevelKitLookPreview look;

        private void Awake() => look = GetComponent<LevelKitLookPreview>();

        private void LateUpdate()
        {
            if (!look) return;
            bool chasing = pursuer && pursuer.isActiveAndEnabled && pursuer.Body && pursuer.Body.IsAlive &&
                pursuer.State is EnemyBrain.BrainState.Chase or EnemyBrain.BrainState.Attack;
            var mood = chasing ? LevelKitLookPreview.Mood.Pursuit
                : sensor && sensor.HasLineOfSight ? LevelKitLookPreview.Mood.Search : LevelKitLookPreview.Mood.Calm;
            if (mood != look.CurrentMood) look.SetMood(mood);
        }

        private void OnDisable()
        {
            if (look && look.CurrentMood != LevelKitLookPreview.Mood.Calm)
                look.SetMood(LevelKitLookPreview.Mood.Calm);
        }
    }
}
