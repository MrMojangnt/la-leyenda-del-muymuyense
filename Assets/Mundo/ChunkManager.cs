using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public WorldSetting setting;
    public Transform target;
    public bool placeTargetAtSpawn = true;

    [Header("Tilemap (un solo set para TODO el mundo)")]
    public Tilemap groundMap;
    public Tilemap waterMap;
    public Tilemap pathMap;
    public Tilemap cliff1Map;
    public Tilemap cliff2Map;
    public Tilemap decoMap;
    public Transform objectsRoot;

    struct Spawned { public GameObject go, prefab;}
    class Chunk { public readonly List<Spawned> objs = new List<Spawned>(); }

    
}
