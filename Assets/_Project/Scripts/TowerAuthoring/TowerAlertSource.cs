using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionAdventure.TowerAuthoring
{
    /// <summary>Known-state test source: keys 1/2/3 drive Calm/Search/Pursuit on the owning controller.</summary>
    [RequireComponent(typeof(TowerAlertController))]
    public sealed class TowerAlertSource : MonoBehaviour
    {
        TowerAlertController _controller;

        void Awake() { _controller = GetComponent<TowerAlertController>(); }

        public void Calm() { _controller.SetState(TowerAlertState.Calm); }
        public void Search() { _controller.SetState(TowerAlertState.Search); }
        public void Pursuit() { _controller.SetState(TowerAlertState.Pursuit); }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.digit1Key.wasPressedThisFrame) Calm();
            if (keyboard.digit2Key.wasPressedThisFrame) Search();
            if (keyboard.digit3Key.wasPressedThisFrame) Pursuit();
        }
    }
}
