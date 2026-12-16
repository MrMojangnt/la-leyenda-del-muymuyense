using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "WorldSetting", menuName = "Wordl/World Setting")]
public class WorldSetting : ScriptableObject
{
    [Header("General")]
    public int seed = 12345;
    [Tooltip("Celdas por lado de cada chunk")]
    public int chunkSize = 32;

    [Header("Streaming")]
    [Range(1, 8)] public int loadRadius = 3;
    [Range(0, 4)] public int unloadExtra = 1;
    [Range(1, 4)] public int chunksPerFrame = 1;

    [Header("Relieve")]
    public float elevetaionScale = 0.008f;
    public float moistrureScale = 0.012f;
    public float warpScale = 0.02f;
    public float warpStrength = 14f;
    public float contrast = 1.7f;
    [Range(0f, 1f)] public float waterLevel = 0.36f;
    [Range(0f, 1f)] public float plateau1 = 0.60f;
    [Range(0f, 1f)] public float plateau2 = 0.74f;

    [Header("Rios y senderos")]
    public float riverScale = 0.010f;
    [Range(0f, 0.1f)] public float riverWidth = 0.012f;
    public float trailScale = 0.014f;
    [Range(0f, 0.1f)] public float trailWidth = 0.010f;

    [Header("Vegetacion")]
    [Range(0f, 1f)] public float forestMoisture = 0.52f;
    [Tooltip("Tamano del bloque de colocacion de arboles. 2 = denso, 3 = mas aireado")]
    public int treeBlock = 2;
    [Range(0f, 1f)] public float forestTreeChance = 0.75f;
    [Range(0f, 1f)] public float meadowTreeChance = 0.04f;
    [Range(0f, 1f)] public float mountainTreeChance = 0.30f;
    public int rockBlock = 5;
    [Range(0f, 1f)] public float grassVariantChance = 0.25f;

    [Header("Aldeas")]
    public int villageRegion = 96;
    [Range(0f, 1f)] public float villageChance = 0.6f;
    public float villageRadius = 12f;
    public float plazaRadius = 3f;

    [Header("Tiles")]
    [Tooltip("El primero es el pasto comun; el resto son variantes")]
    public TileBase[] grassTiles;
    public TileBase waterTile;
    public TileBase pathTile;
    public TileBase cliffTile;

    public TileBase cliffTile2;
    public TileBase[] flowers;
    public TileBase[] mushrooms;
    public TileBase[] pebbles;

    [Header("Prefabs (pivote en la base del sprite)")]
    public GameObject[] broadleafTrees;
    public GameObject[] pineTrees;
    public GameObject[] bigRocks;
    public GameObject[] houses;
}
