using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionAdventure.LevelKit
{
    [DisallowMultipleComponent]
    public sealed class LevelKitTerminalInput : MonoBehaviour
    {
        [SerializeField] private LevelKitSecurityProfile profile;
        private LevelKitTerminal focused;
        private float held;
        private bool used;

        private void Update()
        {
            if (!profile || Keyboard.current == null || !Keyboard.current.qKey.isPressed)
            {
                ResetLink();
                return;
            }
            if (used) return;

            var terminal = Physics.Raycast(transform.position, transform.forward, out var hit,
                profile.InteractionRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                ? hit.collider.GetComponentInParent<LevelKitTerminal>() : null;
            if (terminal != focused) CancelProgress();
            focused = terminal;
            if (!focused || !focused.isActiveAndEnabled) return;

            held += Time.deltaTime;
            if (held < profile.HackSeconds) focused.ShowProgress(held / profile.HackSeconds);
            else
            {
                focused.Execute();
                used = true;
            }
        }

        private void OnDisable() => ResetLink();

        private void ResetLink()
        {
            CancelProgress();
            used = false;
        }

        private void CancelProgress()
        {
            if (focused && !used) focused.Cancel();
            focused = null;
            held = 0f;
        }
    }
}
