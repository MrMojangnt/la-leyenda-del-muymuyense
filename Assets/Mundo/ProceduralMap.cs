using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEditor.Localization.Plugins.XLIFF.V12;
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
    public void Generate()
    {
        if (randomSpeed) seed = Random.Range(int.MinValue / 2, int.MaxValue / 2);
        rng = new System.Random(seed);
        offElev = new Vector2(rng.Next(-10000, 10000), rng.Next(-10000, 10000));
        offMoist = new Vector2(rng.Next(-10000, 10000), rng.Next(-10000, 10000));

        ClearAll();
        biomes = new Biome[width, height];
        occupied = new bool[width, height];

        BuildBiomes();
        SmoothBiomes(2);
        PaintTerrain();
        DrawPaths();
        PlaceHouses();
        ScatterDecoration();
    }

    float Fbm(float x, float y, float scale, Vector2 off)
    {
        float amp = 1f, freq = 1f, sum = 0f, norm = 0f;
        for (int i = 0; i < octaves; i++)
        {
            sum += Mathf.PerlinNoise((x + off.x) * scale * freq, (y + off.y) * scale * freq) * amp;
            norm += amp; amp *= 0.5f; freq *= 2f;
        }
        return sum / norm;
    }

    void BuildBiomes()
    {
        for  (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                float e = Fbm(x, y, elevetaionScale, offElev);
                float m = Fbm(x, y, moistrureScale, offMoist);

                Biome b;
                if (e < waterLevel && m > 0.4f) b = Biome.Water;
                else if (e > mountainLevel) b = Biome.Mountain;
                else if (m > foreastMoisture) b = Biome.Forest;
                else b = Biome.Meadow;
                biome[x, y] = b;
            }
    }

    void SmoothBiomes(int iterator)
    {
        for (int it = 0; it < iterations; it++)
        {
            var copy = (Biome[,])biomes.Clone();
            for (int x = 1; x < width - 1; x++)
             for(int y = 1; y < height - 1; y++)
                {
                    var count = new Dictionary<Biome, int>();
                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            var nb = biomes[x + dx, y + dy];
                            counts[nb] = counts.TryGetValue(nb, out int c) ? c + 1 : 1;
                        }
                 Biome best = biomes[x, y]; int bestC = 0;
                 foreach  (var kv in counts) if  (kv.Value > bestC) { best = kv.Key; bestC = kv.Value;}
                 copy[x, y] = best;
                }
                biomes = copy;

        }
    }
    void PaintTerrain()
    {
        var gPos = new List<Vector3Int>(); var gTiles = new List<TileBase>();
        var wPos = new List<Vector3Int>(); var wTiles = new List<TileBase>();
        var cPos = new List<Vector3Int>(); var cTiles = new List<TileBase>();

        for (int x = 0; x < width; x++)
           for (int y = 0; y < height; y++)
            {
                var p = new Vector3Int(x, y, 0);
                var b = biomes[x, y];

                if (b == Biome.Water)
                {
                    wPos.Add(p); wTiles.Add(waterTile);
                    occupied[x, y] = true;
                    continue;
                }
                gPos.Add(p);
                gTiles.Add(grassTiles[rng.Next(grassTiles.Length)]);

                if (b == Biome.Mountain)
                {
                    cPos.Add(p); cTiles.Add(cliffTile);
                }
            } 
        groundMap.SetTiles(g.Pos.ToArray)
    }


}
