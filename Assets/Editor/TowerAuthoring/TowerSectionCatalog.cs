using System;
using UnityEngine;
using ActionAdventure.Player;
using ActionAdventure.Traversal;
using ActionAdventure.TowerAuthoring;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    public sealed class TowerSectionCatalog : ScriptableObject
    {
        public string catalogId;
        public int revision;
        public MovementProfile movement;
        public TowerSectionStyle style;
        public TowerAlertProfile alertProfile;
        public TowerCableProfile[] cableProfiles;
        public Material cableMaterial;
        public GameObject hangingBox;
        public Material fixtureEmissive;
        public TowerPartDefinition[] parts;
    }

    [Serializable]
    public sealed class TowerPartDefinition
    {
        public string id;
        public GameObject prefab;
        public string dependencyHash;
        public Bounds occupied;
        public TowerPort[] ports;
        public TowerLane[] lanes;
        public TowerMount[] mounts;
        public TowerMantle[] mantles;
    }

    [Serializable]
    public sealed class TowerMantle
    {
        public string id;
        public Vector3 volumeCenter, volumeSize, exitPoint, localNormal;
        public float reach = 1.9f, bandLow = -0.2f, bandHigh = 1.2f, duration = .5f;
        public MantleStyle style = MantleStyle.PullUp;
        public MantleSource usableFrom = MantleSource.Any;
    }

    [Serializable]
    public sealed class TowerPort
    {
        public string id, kind;
        public float width, height;
        public bool internalOnly;
    }

    [Serializable]
    public sealed class TowerLane
    {
        public string from, to;
        public Vector3[] via;
    }

    [Serializable]
    public sealed class TowerMount
    {
        public string id, kind;
        public Vector2 footprint;
    }
}
