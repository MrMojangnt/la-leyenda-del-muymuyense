using System.Collections.Generic;
using UnityEditor.Build.Pipeline.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ProceduralMap : MonoBehaviour
{
    [Header("Mapa")]
    public int width = 200;
    public int height = 200;
    public int seed = 0;
    public bool randomSeed = true;

    [Header("Ruido")]
    public float elevetaionScale = 0.02f;
    public float moistrureScale = 0.035f;
    [Range(1, 6)] public int octaves = 4;

    [Header("Umbrales")]
    [Range(0f, 1f)] public float waterLevel = 0.30f;
    [Range(0f, 1f)] public float mountainLevel = 0.68f;
    [Range(0f, 1f)] public float foreastMoisture = 0.50f;

    [Header("Tilemaps(en este orden de capas)")]
    public Tilemap groundMap;
    public Tilemap waterMap;
    public Tilemap clifMap;
    public Tilemap pathMap;
    public Tilemap decoMap; 

    [Header("Tiles)")]
    public TileBase[] grassTiles;
    public TileBase[] waterTile;
    public TileBase cliffTile;

    public TileBase pathTile;
    public TileBase[] flowers;
    public TileBase[] mushrooms;
    public TileBase[] smallRocks;

    [Header("Objetos grandes (prefabs con SpriteRenderer)")]
    public Transform objectsPatent;
    public GameObject[] treePrefabs;
    public GameObject[] pinePrefabs;
    public GameObject[] bigRockPrefabs;
    public GameObject housePrefab;

    [Header("Densidades")]
    [Range(0f, 1f)] public float forestTreeDensity = 0.35f;
    [Range(0f, 1f)] public float meadowTreeDensity = 0.015f;
    [Range(0f, 1f)] public float mountainRockDensity = 0.04f;
    public int forestTreeSpacing = 2;
    public int meadowTreeSpacing = 4;
    public int housesCount = 3;
    public int pathsCount = 3;

    enum Biome { Water, Meadow, Forest, Mountain }

    Biome[,] biomes;
    bool[,] occupied;
    Vector2 offElev, offMoist;
    System.Random rng;

    void Start() => Generate();

    [ContextMenu("Generate")]
    public void Generate();
    {
        if (randomSpeed) seed = Random.Range(int.MinValue / 2, int.MaxValue / 2);
        rng = new System.Random(seed);
        off
    }

}
