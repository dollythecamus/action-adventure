using System.Collections.Generic;
using UnityEngine;

namespace ActionAdventure.LevelKit
{
    /// <summary>Describes a normal prefab; never creates or updates its geometry.</summary>
    [DisallowMultipleComponent]
    public sealed class LevelKitPiece : MonoBehaviour
    {
        public const float Pitch = .5f;
        public enum Shape
        {
            Corridor, Corner, Room, OpenTerrace, Climb, EndWall, TallClimb, FixedShell, FixedRoute,
            FloorSlab, CeilingSlab, WallPanel, Elevation
        }

        [SerializeField] private Shape shape;
        [SerializeField] private int clearWidth = 4;
        [SerializeField] private float clearHeight = 3.5f;
        [SerializeField] private float depth = 4f;
        [SerializeField] private string catalogTitle;
        [SerializeField, TextArea] private string catalogDescription;
        [SerializeField] private string collisionSummary;
        [SerializeField] private bool sceneryOnly;
        [SerializeField] private bool uncovered;
        [SerializeField] private float guideRadius;
        [SerializeField] private float guideSweep;

        public Shape Kind => shape;
        public int Width => clearWidth;
        public float Height => clearHeight;
        public float Depth => depth;
        public bool IsClimb => shape == Shape.Climb || shape == Shape.TallClimb;
        public bool HasShellPresets => shape <= Shape.TallClimb;
        public bool IsSlab => shape is Shape.FloorSlab or Shape.CeilingSlab;
        public string Group => IsClimb || shape is Shape.FixedRoute or Shape.Elevation ? "Routes" : "Shell";
        public string Description => catalogDescription;
        public string CollisionSummary => collisionSummary;
        public bool SceneryOnly => sceneryOnly;
        public bool Uncovered => uncovered || shape == Shape.OpenTerrace;
        public float GuideRadius => guideRadius;
        public float GuideSweep => guideSweep;
        public string Title => !string.IsNullOrEmpty(catalogTitle) ? catalogTitle : shape switch
        {
            Shape.Corridor => "Enclosed Corridor",
            Shape.Corner => "Enclosed Right Corner",
            Shape.OpenTerrace => "Open Terrace / Bridge",
            Shape.Climb => "Short Stepped Mantle",
            Shape.TallClimb => "Tall Climb Connector",
            Shape.EndWall => "End Wall",
            Shape.FloorSlab => "Floor",
            Shape.CeilingSlab => "Ceiling",
            Shape.WallPanel => "Wall Panel",
            _ => "Through Room"
        };

        public IEnumerable<Transform> Openings
        {
            get
            {
                // Existing prefabs and scene overrides store these geometry markers under this name.
                var root = transform.Find("Sockets");
                if (root == null) yield break;
                foreach (Transform child in root) yield return child;
            }
        }
    }
}
