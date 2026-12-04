using System;
using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [DisallowMultipleComponent]
    public sealed class LevelKitTerminal : MonoBehaviour
    {
        public enum ActionKind { OpenDoor, OpenVentGate, CloseVentGate, DisableSensor }

        [Serializable]
        public struct TerminalAction
        {
            [SerializeField] private ActionKind kind;
            [SerializeField] private LevelKitPassage passage;
            [SerializeField] private LevelKitSensor sensor;

            internal bool IsWired => kind switch
            {
                ActionKind.OpenDoor => passage != null && passage.IsWired && passage.Kind == LevelKitPassage.PassageKind.Door,
                ActionKind.OpenVentGate or ActionKind.CloseVentGate => passage != null && passage.IsWired && passage.Kind == LevelKitPassage.PassageKind.VentGate,
                ActionKind.DisableSensor => sensor != null,
                _ => false
            };

            internal bool CanRun => kind == ActionKind.DisableSensor || passage.CanSetOpen(kind != ActionKind.CloseVentGate);

            internal void Run()
            {
                if (kind == ActionKind.DisableSensor) sensor.DisableDetection();
                else passage.SetOpen(kind != ActionKind.CloseVentGate);
            }
        }

        [SerializeField] private TerminalAction[] actions = Array.Empty<TerminalAction>();
        [SerializeField] private TextMesh status;

        internal void ShowProgress(float progress) => Show($"LINK {Mathf.FloorToInt(progress * 100f)}%");
        internal void Cancel() => Show("HOLD Q");

        internal void Execute()
        {
            if (actions.Length == 0 || Array.Exists(actions, action => !action.IsWired))
            {
                Show("NO VALID TARGET");
                return;
            }
            if (Array.Exists(actions, action => !action.CanRun))
            {
                Show("ACCESS BLOCKED");
                return;
            }
            foreach (var action in actions) action.Run();
            Show("LINK COMPLETE");
        }

        private void Show(string message)
        {
            if (status != null && status.text != message) status.text = message;
        }
    }
}
