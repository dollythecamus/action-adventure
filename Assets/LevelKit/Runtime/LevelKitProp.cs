using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [DisallowMultipleComponent]
    public sealed class LevelKitProp : MonoBehaviour
    {
        [SerializeField] private bool keepUprightOnFloors = true;
        [SerializeField] private string sizeLabel = "0.32 m wide × 0.11 m deep off the surface";
        [SerializeField, TextArea] private string description;
        [SerializeField] private bool playable;
        public bool KeepUprightOnFloors => keepUprightOnFloors;
        public string SizeLabel => sizeLabel;
        public string Description => description;
        public bool Playable => playable;
    }
}
