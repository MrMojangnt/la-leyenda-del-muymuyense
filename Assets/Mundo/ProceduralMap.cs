using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ProceduralMap : MonoBehaviour
{
    [Header("Mapa")]
    public int width = 200;
    public int height = 200;
    public int seed = 0;
    public bool randomSpeed = true;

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
    public TileBase waterTile;
    public TileBase cliffTile;

    public TileBase pathTile;
    public TileBase[] flowers;
    public TileBase[] mushrooms;
    public TileBase[] smallRocks;

    [UnityEngine.Serialization.FormerlySerializedAs("objectsPatent")]
    public Transform objectsParent;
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
                biomes[x, y] = b;
            }
    }

    void SmoothBiomes(int iterations)
    {
        for (int it = 0; it < iterations; it++)
        {
            var copy = (Biome[,])biomes.Clone();
            for (int x = 1; x < width - 1; x++)
             for(int y = 1; y < height - 1; y++)
                {
                    var counts = new Dictionary<Biome, int>();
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
        groundMap.SetTiles(gPos.ToArray(), gTiles.ToArray());
        waterMap.SetTiles(wPos.ToArray(), wTiles.ToArray());
        clifMap.SetTiles(cPos.ToArray(), cTiles.ToArray());
    }

    void DrawPaths()
    {
        if (pathTile == null) return;
        var points = new List<Vector2Int>();
        int tries = 0;
        while (points.Count < pathsCount + 1 && tries++ < 2000)
        {
            int x = rng.Next(10, width -10), y = rng.Next(10, height - 10);
            if (biomes[x, y] == Biome.Meadow || biomes[x, y] == Biome.Forest)
            points.Add(new Vector2Int(x, y));
        }
        for (int i = 0; i < points.Count - 1; i++)
        WalkPath(points[i], points[i + 1]);

    }

    void WalkPath(Vector2Int a, Vector2Int b)
    {
        var cur = a;
        int guard = 0;
        while (cur != b && guard++ < width * height)
        {
            Vector2Int dir;
            if (rng.NextDouble() < 0.25)
               dir = rng.Next(4) switch { 0 => Vector2Int.up, 1 => Vector2Int.down, 2 => Vector2Int.left, _ => Vector2Int.right };
            
            else
            {
                int dx = b.x - cur.x, dy = b.y - cur.y;
                dir = Mathf.Abs(dx) > Mathf.Abs(dy) ? new Vector2Int((int)Mathf.Sign(dx), 0)
                                                    : new Vector2Int(0, (int)Mathf.Sign(dy));

            }
            var next = cur + dir;
            if (next.x < 1 || next.y < 1 || next.x >= width - 1 || next.y >= height - 1)continue;
            if (biomes[next.x, next.y] == Biome.Water || biomes[next.x, next.y] == Biome.Mountain) continue;

            cur = next;

            for (int ox = 0; ox <= 1; ox++)
              for (int oy = 0;  oy <= 1; oy++)
                {
                    int px = cur.x + ox, py = cur.y + oy;
                    if  (px >= width || py >= height) continue;
                    if (biomes[px, py] == Biome.Water || biomes[px, py] == Biome.Mountain) continue;
                    pathMap.SetTile(new Vector3Int(px, py, 0), pathTile);
                    occupied[px, py] = true;
                }
        }
    }
    void PlaceHouses()
    {
        if (housePrefab == null) return;
        int placed = 0, tries = 0;
        while (placed < housesCount && tries++ < 3000)
        {
            int x = rng.Next(6, width - 6), y = rng.Next(6, height - 6);
            if (!AreaIs(x, y, 3, Biome.Meadow)) continue;
            SpawnObject(housePrefab, x, y);
            MarkArea(x, y, 3);
            placed++;
        }
    }
    bool AreaIs(int cx, int cy, int r, Biome b)
    {
        for (int x = cx - r; x <= cx + r; x++)
           for (int y = cy - r; y <= cy + r; y++)
             if (biomes[x, y] != b || occupied[x, y]) return false;
        return true;
    }
    void MarkArea(int cx, int cy, int r)
    {
        for (int x = cx - r; x <= cx + r; x++)
        for (int y = cy - r; y <= cy + r; y++)
        occupied[x, y] = true;
    }
    void ScatterDecoration()
    {
        for (int x = 0; x < width; x++)
        for  (int y = 0; y < height; y++)
            {
                if (occupied[x, y]) continue;
                float r = (float)rng.NextDouble();

                switch (biomes[x, y])
                {
                    case Biome.Forest:
                    if (r < forestTreeDensity && FreeAround(x, y, forestTreeSpacing))
                        {
                            var list = rng.NextDouble() < 0.6 ? treePrefabs : pinePrefabs;
                            TryTree(list, x, y);
                        }
                        else if (r < forestTreeDensity + 0.03f) SetDeco(x, y, mushrooms);
                        break;

                    case Biome.Meadow:
                     if (r < meadowTreeDensity && FreeAround(x, y, meadowTreeSpacing))
                         TryTree(treePrefabs, x, y);
                    
                     else if (r < 0.12f) SetDeco(x, y, flowers);
                     break;

                    case Biome.Mountain:
                      if (r < mountainRockDensity && bigRockPrefabs != null && bigRockPrefabs.Length > 0
                      && FreeAround(x, y, 3))
                        {
                            SpawnObject(bigRockPrefabs[rng.Next(bigRockPrefabs.Length)], x, y);
                            occupied[x, y] = true;
                        }
                        else if (r < mountainRockDensity + 0.05f) SetDeco(x, y, smallRocks);
                        else if (r < mountainRockDensity + 0.07f) TryTree(pinePrefabs, x, y);
                        break;

                }
            }
    }
    void TryTree(GameObject[] list, int x, int y)
    {
       if (list == null || list.Length == 0) return;
       SpawnObject(list[rng.Next(list.Length)], x, y);
       occupied[x, y] = true;
    }
        

   void SetDeco(int x, int y, TileBase[] tiles)
    {
            if (tiles == null || tiles.Length == 0) return;
            decoMap.SetTile(new Vector3Int(x, y, 0), tiles[rng.Next(tiles.Length)]);
    }

    bool FreeAround(int cx, int cy, int radius)
    {
            for (int x = Mathf.Max(0, cx - radius); x <= Mathf.Min(width - 1, cx + radius); x++)
            for (int y = Mathf.Max(0, cy - radius); y <= Mathf.Min(height - 1, cy + radius); y++)
            if (occupied[x, y]) return false;
            return true;
    }
    void SpawnObject(GameObject prefab, int x, int y)
    {
            var pos = groundMap.GetCellCenterWorld(new Vector3Int(x, y, 0));
            var go = Instantiate(prefab, pos, Quaternion.identity, objectsParent);
            foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>())
            sr.sortingOrder = -Mathf.RoundToInt(pos.y * 100f);
    }

    void ClearAll()
    {
            groundMap.ClearAllTiles();waterMap.ClearAllTiles(); clifMap.ClearAllTiles();
            pathMap.ClearAllTiles(); decoMap.ClearAllTiles();
            if (objectsParent != null)
              for (int i = objectsParent.childCount - 1; i >= 0; i--)
                DestroyImmediate(objectsParent.GetChild(i).gameObject);
    }
}

