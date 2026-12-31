using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ChunkManager : MonoBehaviour
{
    public WorldSettings settings;
    [Tooltip("El objeto que se mueve con el Rigidbody2D (el que tiene el script Movimiento)")]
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
    
    [Header("Orillas del agua")]
    public Tilemap shoreMap;
    [Tooltip("Los 9 del bosque 3x3, de izquierda a derecha y de arriba hacia abajo. El 4 queda vacio")]
    public TileBase[] shoreTiles = new TileBase[9];
    [Tooltip("Los 4 del bloque 2x2: arriba-izq, arriba-der, abajo-izq, abajo-der")]
    public TileBase[] innerCorners = new TileBase[4];

    [Header("Plantas de orilla")]
    public TileBase[]  shorePlants;

    [Header("Riscos")]
    public TileBase[] cliffTop = new TileBase[9];
    public TileBase[] cliffFace = new TileBase[6];
    public TileBase[] cliffInner = new TileBase[4];

    [Header("Bordes de caminos")]
    public Tilemap pathEdgeMap;
    public TileBase[] pathSides = new TileBase[9];
    public TileBase[] pathCorners = new TileBase[4];

    const int ShoreLayers = 4;

    struct Spawned { public GameObject go, prefab;}
    class Chunk { public readonly List<Spawned> objs = new List<Spawned>(); }

    WorldGen gen;
    readonly Dictionary<Vector2Int, (Meseta m, Vector2Int pos)> mesetas = new Dictionary<Vector2Int, (Meseta, Vector2Int)>();
    readonly Dictionary<Vector2Int, Chunk> loaded = new Dictionary<Vector2Int, Chunk>();
    readonly Dictionary<GameObject, Stack<GameObject>> pool = new Dictionary<GameObject, Stack<GameObject>>();
    readonly Queue<Vector2Int> queue = new Queue<Vector2Int>();
    readonly HashSet<Vector2Int> occ = new HashSet<Vector2Int>();
    TileBase[] empty;
    Vector2Int lastChunk = new Vector2Int(int.MinValue, int.MinValue);

    public WorldGen Gen => gen;

    public Cell SampleAt(Vector3 p)
    {
        return gen.Sample(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y));
    }

    void Awake()
    {
        Init();
    } 

    void Init()
    {
        gen = new WorldGen(settings);
        int n = settings.chunkSize;
        empty = new TileBase[n * n];

        var cam = Camera.main;
        if (cam != null)
        {
            cam.transparencySortMode = TransparencySortMode.CustomAxis;
            cam.transparencySortAxis = new Vector3(0f, 1f, 0f);
        }
    }
    void Start()
    { 
        Debug.Log ($"ChunkManager en {name} | shoreMap: {shoreMap != null} | pathEdgeMap: {pathEdgeMap != null} " +
                   $"| shoreTiles: {System.Array.FindAll(shoreTiles, t => t != null).Length}/8 " +
                   $"| pathSides: {System.Array.FindAll(pathSides, t => t != null).Length}/8 " +
                   $"| pathCornes: {System.Array.FindAll(pathCorners, t => t != null).Length}/4");
        if (target == null) return;
        if (placeTargetAtSpawn) MoverObjetivo(gen.FindSpawn());

        lastChunk = ToChunk(target.position);
        RebuildQueue(lastChunk);
        int pre = 9;
        while (pre-- > 0 && queue.Count > 0) Generate(queue.Dequeue());
    }

    void MoverObjetivo(Vector3 pos)
    {
        Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = pos;
            rb.linearVelocity = Vector2.zero;
        }
        target.position = pos;
    }

    void Update()
    {
        if (target == null) return;

        var cc = ToChunk(target.position);
        if (cc != lastChunk)
        {
            lastChunk = cc;
            RebuildQueue(cc);
            UnloadFar(cc);
        }

        int made = 0;
        while (queue.Count > 0 && made < settings.chunksPerFrame)
        {
            var c = queue.Dequeue();
            if (loaded.ContainsKey(c)) continue;
            if (Cheb(c, lastChunk) > settings.loadRadius) continue;
            Generate(c);
            made++;
        }
    }
    Vector2Int ToChunk(Vector3 p)
    {
        int n = settings.chunkSize;
        return new Vector2Int(
            WorldGen.FloorDiv(Mathf.FloorToInt(p.x), n),
            WorldGen.FloorDiv(Mathf.FloorToInt(p.y), n));
        
    }
    static int Cheb(Vector2Int a, Vector2Int b) => Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));

    void RebuildQueue(Vector2Int center)
    {
        queue.Clear();
        int r = settings.loadRadius;
        var list = new List<Vector2Int>();
        for (int dx = -r; dx <= r; dx++)
        {
            for (int dy = -r;  dy <= r; dy++)
            {
                var c = new Vector2Int(center.x + dx, center.y + dy);
                if (!loaded.ContainsKey(c)) list.Add(c);
            }
        }
        list.Sort((a, b) => (a - center).sqrMagnitude.CompareTo((b - center).sqrMagnitude));
        foreach (var c in list) queue.Enqueue(c);
    }
    void UnloadFar(Vector2Int center)
    {
        int limit = settings.loadRadius + settings.unloadExtra;
        var toRemove = new List<Vector2Int>();
        foreach (var kv in loaded)
            if (Cheb(kv.Key, center) > limit) toRemove.Add(kv.Key);
        foreach (var c in toRemove) Unload(c);
    }
    void Unload(Vector2Int c)
    {
        Chunk ch;
        if (!loaded.TryGetValue(c, out ch)) return;

        int n = settings.chunkSize;
        var b = new BoundsInt(c.x * n, c.y * n, 0, n, n, 1);
        groundMap.SetTilesBlock(b, empty);
        waterMap.SetTilesBlock(b, empty);
        pathMap.SetTilesBlock(b, empty);
        if (cliff1Map != null) cliff1Map.SetTilesBlock(b, empty);
        if (cliff2Map != null) cliff2Map.SetTilesBlock(b, empty);
        decoMap.SetTilesBlock(b, empty);

        foreach (var sp in ch.objs)
        {
            sp.go.SetActive(false);
            Stack<GameObject> st;
            if (!pool.TryGetValue(sp.prefab, out st)) {st = new Stack<GameObject>(); pool[sp.prefab] = st; }
            st.Push(sp.go);
        }
        if(pathEdgeMap != null)
           pathEdgeMap.SetTilesBlock(new BoundsInt(c.x * n, c.y * n, 0, n, n, ShoreLayers), new TileBase[n * n * ShoreLayers]);
        loaded.Remove(c);
        ClearShore(c.x * n,  c.y * n, n);
    }
    void Generate(Vector2Int c)
    {
        int n = settings.chunkSize;
        int x0 = c.x * n, y0 = c.y * n;

        var cells = new Cell[n, n];
        var g = new TileBase[n * n];
        var w = new TileBase[n * n];
        var p = new TileBase[n * n];
        var d = new TileBase[n * n];

        for (int y = 0; y < n; y++)
        {
          for (int x = 0; x < n; x++)
            {
                int wx = x0 + x, wy = y0 + y;
                var cell = gen.Sample(wx, wy);
                cells[x, y] = cell;
                int i = x + y * n;
                g[i] = PickGround(wx, wy, cell);

                if (cell.water)
                {
                    w[i] = (cell.frozen && settings.iceTile != null) ? settings.iceTile : settings.waterTile;
                    continue;
                }

                if (cell.path && cell.biome != Bioma.Nieve) p[i] = settings.pathTile;
                d[i] = PickDeco(wx, wy, cell);
                if (d[i] != null && NearWater(wx, wy, 1, 1, 1)) d[i] = null;

                if (!cell.path && !cell.inVillage && cell.biome != Bioma.Nieve
                    && Has(shorePlants) && gen.H(wx, wy, 910) < 0.3f
                    && NearWater(wx, wy, 1, 1, 1))
                    d[i] = RandTile(shorePlants, wx, wy);
            }
        }
        var b = new BoundsInt(x0, y0, 0, n, n, 1);
        groundMap.SetTilesBlock(b, g);
        waterMap.SetTilesBlock(b, w);
        pathMap.SetTilesBlock(b, p);
        PaintCliff(cliff1Map, 1, cells, x0, y0, n);
        PaintCliff(cliff2Map, 2, cells, x0, y0, n);
        decoMap.SetTilesBlock(b, d);
        PaintShore(cells, x0, y0, n);
        PaintPathEdges(cells, x0, y0, n);
        
        var chunk = new Chunk();
        loaded[c] = chunk;

        occ.Clear();
        SpawnTrees(chunk, cells, x0, y0, n);
        SpawnUnderstory(chunk, cells, x0, y0, n);
        SpawnRocks(chunk, cells, x0, y0, n);
        SpawnHouses(chunk, x0, y0, n);
        SpawnMesetas(chunk, x0, y0, n);
        SpawnMushrooms(chunk, cells, x0, y0, n);
    }

    static bool Has<T>(T[] a)
    {
        return a != null && a.Length > 0;
    }

    // -------------Suelo y decoracion -------------

    TileBase PickGround(int x, int y, Cell cell)
    {
        TileBase[] list = settings.grassTiles;
        switch (cell.biome)
        {
            case Bioma.Nieve: if (Has(settings.snowTiles)) list = settings.snowTiles; break;
            case Bioma.Playa: if (Has(settings.sandTiles)) list = settings.sandTiles; break;
            case Bioma.Montana: if (Has(settings.mountainGroundTiles)) list = settings.mountainGroundTiles; break;
            case Bioma.Bosque: if (Has(settings.forestFloorTiles)) list = settings.forestFloorTiles; break;
        }

        if (!cell.water && cell.biome != Bioma.Nieve && cell.biome != Bioma.Playa
            && Has(settings.dirtTiles) && gen.Dirt(x, y) > settings.dirtPatchThreshold)
        {
            list = settings.dirtTiles;
        }
        return PickVariant(list, x, y);
    }

    TileBase PickVariant(TileBase[] t, int x, int y)
    {
        if (!Has(t)) return null;
        if (t.Length == 1) return t[0];
        if (gen.H(x, y, 7) > settings.grassVariantChance) return t[0];
        int idx = 1 + Mathf.Min(t.Length - 2, (int)(gen.H(x, y, 8) * (t.Length - 1)));
        return t[idx];
    }

     TileBase PickDeco(int x, int y, Cell cell)
    {
        if (cell.path || cell.inVillage) return null;

        float r = gen.H(x, y, 50);
        float cluster = gen.Patch(x, y);
        float dens = settings.groundDetailDensity * Mathf.Lerp(0.5f, 1.5f, cluster);

        switch (cell.biome)
        {
            case Bioma.Nieve:
            return r < settings.snowDecoDensity * Mathf.Lerp(0.5f, 1.5f, cluster)
               ? RandTile(settings.snowDeco, x, y) : null;
            
            case Bioma.Playa:
            return r < 0.02f ? RandTile(settings.pebbles, x, y) : null;

            case Bioma.Montana:
               if (r < 0.03f) return RandTile(settings.pebbles, x, y);
               return Cover(x, y, dens * 0.4f);

            case Bioma.Bosque:
                {
                    if (cell.nearPath) return r < 0.08f ? RandTile(settings.pebbles, x, y) : null;

                    if (r < 0.04f)
                    {
                        TileBase m = RandTile(settings.mushrooms, x, y);
                        if (m != null) return m;
                    }
                    if (r < 0.04f + 0.18f * Mathf.Lerp(0.5f, 1.5f, cluster))
                    {
                        TileBase l = RandTile(settings.leafLitter, x, y);
                        if (l != null)  return l;
                    }
                    return Cover(x, y, dens * 1.3f);
                }

                default:
                {
                    if (cluster > 0.6f && r < 0.18f)
                    {
                        TileBase f = VegetationDistribution.Species(gen, settings.flowers, x, y);
                        if (f != null) return f;
                    }
                    if (r > 0.992f)
                    {
                        TileBase pb = RandTile(settings.pebbles, x, y);
                        if (pb != null) return pb;
                    }
                    return Cover(x, y, dens);
                }

        }
    }

    TileBase Cover(int x, int y, float density)
    {
        if (!Has(settings.groundDetail)) return null;
        density *= VegetationDistribution.Density(gen, x, y);
        if (gen.H(x, y, 51) >= density) return null;
        return RandTile(settings.groundDetail, x, y);
    }
    TileBase RandTile(TileBase[] a, int x, int y)
    {
        if (!Has(a)) return null;
        return a[Mathf.Min(a.Length - 1, (int)(gen.H(x, y, 60) * a.Length))];
    }

    void SpawnTrees(Chunk ch, Cell[,] cells, int x0, int y0, int n)
    {
        int B = Mathf.Max(1, settings.treeBlock);
        for (int by = WorldGen.FloorDiv(y0, B); by <= WorldGen.FloorDiv(y0 + n - 1, B); by++)
        {
            for (int bx = WorldGen.FloorDiv(x0, B); bx <= WorldGen.FloorDiv(x0 + n - 1, B); bx++)
            {
                int cx = bx * B + Mathf.Min(B - 1, (int)(gen.H(bx, by, 100) * B));
                int cy = by * B + Mathf.Min(B - 1, (int)(gen.H(bx, by, 101) * B));
                if (cx < x0 || cx >= x0 + n || cy < y0 || cy >= y0 + n) continue;

                var cell = cells[cx - x0, cy - y0];
                if (cell.water || cell.path || cell.nearPath || cell.inVillage) continue;
                if  (InMeseta(cx, cy, 1)) continue;

                float chance;
                GameObject[] list;
                switch (cell.biome)
                {
                    case Bioma.Nieve:
                      chance = settings.snowTreeChance;
                      list = Has(settings.snowPineTrees) ? settings.snowPineTrees : settings.pineTrees;
                      break;
                    case Bioma.Montana:
                      chance = settings.mountainTreeChance;
                      list = settings.pineTrees;
                      break;
                    case Bioma.Playa:
                      chance = settings.beachTreeChance;
                      list = settings.beachTrees;
                      break;
                    case Bioma.Bosque:
                      chance = Mathf.Lerp(settings.meadowTreeChance, settings.forestTreeChance, cell.forestDensity);
                      list = ForestList(bx, by, cx, cy);
                      break;
                    default:
                      chance = Mathf.Lerp(settings.meadowTreeChance, settings.forestTreeChance, cell.forestDensity);
                      list = settings.broadleafTrees;
                      break;
                }
                float densidad = VegetationDistribution.Density(gen, cx, cy);
                if (gen.H(bx, by, 102) > chance * densidad) continue;

                if (!Has(list)) list = Has(settings.broadleafTrees) ? settings.broadleafTrees : settings.pineTrees;
                if (!Has(list)) continue;

                if (!FlatAround(cx, cy, cell.level)) continue;
                if (NearWater(cx, cy, 2, 1, 3)) continue;

                var prefab = list[Mathf.Min(list.Length - 1, (int)(gen.H(bx, by, 104) * list.Length))];
                Spawn(ch, prefab, CellBase(cx, cy), gen.H(bx, by, 105), true, TintFor(bx, by, cx, cy));
                Occupy(occ, cx, cy, 2);
            }
        }
    }

    GameObject[] ForestList(int bx, int by, int cx, int cy)
    {
        float grove = gen.Grove(cx, cy);
        float pineProb;
        if (grove > settings.pineGroveThreshold) pineProb = 0.85f;
        else if (grove < settings.broadleafGroveThreshold) pineProb = 0.10f;
        else pineProb = 0.5f;

        bool pine = gen.H(bx, by, 103) < pineProb;
        return pine ? settings.pineTrees : settings.broadleafTrees;
    }

    Color TintFor(int bx, int by, int cx, int cy)
    {
        Color[] tints = settings.treeTints;
        if (!Has(tints)) return Color.white;

        float tone = gen.Tone(cx, cy);
        int idx = Mathf.Min(tints.Length - 1, (int)(tone * tints.Length));
        if (gen.H(bx, by, 106) < settings.tintRandom)
            idx = Mathf.Min(tints.Length - 1, (int)(gen.H(bx, by, 107) * tints.Length));

        return Color.Lerp(Color.white, tints[idx], settings.tintStrength);
    }

    void SpawnUnderstory(Chunk ch, Cell[,] cells, int x0, int y0, int n)
    {
        int B = Mathf.Max(2, settings.understoryBlock);
        for (int by = WorldGen.FloorDiv(y0, B); by <= WorldGen.FloorDiv(y0 + n - 1, B); by++)
        {
            for (int bx = WorldGen.FloorDiv(x0, B); bx <= WorldGen.FloorDiv(x0 + n - 1, B); bx++)
            {
                int cx = bx * B + Mathf.Min(B - 1, (int)(gen.H(bx, by, 400) * B));
                int cy = by * B + Mathf.Min(B - 1, (int)(gen.H(bx, by, 401) * B));
                if (cx < x0 || cx >= x0 + n || cy < y0 || cy >= y0 + n) continue;

                var cell = cells[cx - x0, cy - y0];
                if (cell.water || cell.path || cell.inVillage || cell.level >= 1) continue;
                if (InMeseta(cx, cy, 1))  continue;
                if (occ.Contains(new Vector2Int(cx, cy))) continue;

                float r = gen.H(bx, by, 402);
                if (!cell.nearPath)
                    r /= Mathf.Max(0.01f, VegetationDistribution.Density(gen, cx, cy));
                GameObject[] list = null;

                if (cell.nearPath)
                {
                    if(Has(settings.smallRocks) && r < settings.smallRockChance) list = settings.smallRocks;
                }
                else if (cell.biome == Bioma.Bosque)
                {
                   float log = settings.logChance;
                   float stump = log + settings.stumpChance;
                   float bush = stump + settings.bushChance * cell.forestDensity;

                   if (r < log) { if (Has(settings.logs)) list = settings.logs; }
                   else if (r < stump) { if (Has(settings.stumps)) list = settings.stumps; }
                   else if (r < bush) { if (Has(settings.bushes)) list = settings.bushes; }
                }
                else if (cell.biome == Bioma.Pradera)
                {
                    if (Has(settings.bushes) && r < settings.bushChance * 0.15f) list = settings.bushes;
                }
                if (!Has(list)) continue;
                if (NearWater(cx, cy, 1, 1, 1)) continue;

                var prefab = list[Mathf.Min(list.Length - 1, (int)(gen.H(bx, by, 403) * list.Length))];
                Spawn(ch, prefab, CellBase(cx, cy), gen.H(bx, by, 404), true, Color.white);
                Occupy(occ, cx, cy, 0);
            }
        }
    }

    void SpawnRocks(Chunk ch, Cell[,] cells, int x0, int y0, int n)
    {
        int B = Mathf.Max(2, settings.rockBlock);
        for (int by = WorldGen.FloorDiv(y0, B); by <= WorldGen.FloorDiv(y0 + n - 1, B); by++)
        {
            for (int bx = WorldGen.FloorDiv(x0, B); bx <= WorldGen.FloorDiv(x0 + n - 1, B); bx++)
            {
                int cx = bx * B + Mathf.Min(B - 1, (int)(gen.H(bx, by, 300) * B));
                int cy = by * B + Mathf.Min(B - 1, (int)(gen.H(bx, by, 301) * B));
                if (cx < x0 || cx >= x0 + n || cy < y0 || cy >= y0 + n) continue;

                var cell = cells[cx - x0, cy - y0];
                if (cell.water || cell.path || cell.inVillage)  continue;
                if (InMeseta(cx, cy, 1)) continue;

                float chance;
                GameObject[] list;
                switch (cell.biome)
                {
                    case Bioma.Nieve:
                         chance = settings.snowRockChance;
                         list = Has(settings.snowRocks) ? settings.snowRocks : settings.bigRocks;
                         break;
                    case Bioma.Montana:
                         chance = settings.mountainRockChance;
                         list = Has(settings.mountainRocks) ? settings.mountainRocks : settings.bigRocks;
                         break;
                    case Bioma.Playa:
                         chance = settings.meadowRockChance * 0.4f;
                         list = Has(settings.meadowRocks) ? settings.meadowRocks : settings.bigRocks;
                         break;
                    default:
                          chance = settings.meadowRockChance;
                          list = Has(settings.meadowRocks) ? settings.meadowRocks : settings.bigRocks;
                          break;
                } 
                if (!Has(list)) continue;
                 
                if (gen.H(bx, by, 302) > chance) continue;
                if (occ.Contains(new Vector2Int(cx, cy))) continue;
                if (!FlatAround(cx, cy, cell.level)) continue;
                if (NearWater(cx, cy, 1, 1, 2)) continue;

                var prefab = list[Mathf.Min(list.Length - 1, (int)(gen.H(bx, by, 303) * list.Length))];
                Spawn(ch, prefab, CellBase(cx, cy), gen.H(bx, by, 304), true);
                Occupy(occ, cx, cy, 1);
            }
        }
    }
    void SpawnHouses(Chunk ch, int x0, int y0, int n)
    {
        if (!Has(settings.houses)) return;
        int R = settings.villageRegion;
        for (int ry = WorldGen.FloorDiv(y0, R); ry <= WorldGen.FloorDiv(y0 + n - 1, R); ry++)
        {
            for (int rx = WorldGen.FloorDiv(x0, R); rx <= WorldGen.FloorDiv(x0 + n - 1, R); rx++)
            {
                var v = gen.GetVillage(rx, ry);
                if (!v.exists) continue;
                foreach (var h in v.houses)
                {
                    if (h.x < x0 || h.x >= x0 + n || h.y < y0 || h.y >= y0 + n) continue;
                    int idx = Mathf.Min(settings.houses.Length - 1, (int)(gen.H(h.x, h.y, 200) * settings.houses.Length));
                    Spawn(ch, settings.houses[idx], CellBase(h.x, h.y), 0f, false);
                }
            }
        }

    }

    void SpawnMushrooms(Chunk ch, Cell[,] cells, int x0, int y0, int n)
    {
        var list = settings.mushroomPrefabs;
        if (!Has(list)) return;

        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                var cell = cells[x, y];
                if (cell.water || cell.path || cell.inVillage) continue;
                if (cell.biome != Bioma.Bosque && cell.biome != Bioma.Pradera) continue;

                int wx = x0 + x, wy = y0 + y;
                if (gen.H(wx, wy, 600) >= settings.mushroomChance) continue;
                if (occ.Contains(new Vector2Int(wx, wy))) continue;
                if (NearWater(wx, wy, 1, 1, 1) || InMeseta(wx, wy, 1)) continue;

                var prefab = list[Mathf.Min(list.Length - 1, (int)(gen.H(wx, wy, 601) * list.Length))];
                Vector3 pos = groundMap.CellToWorld(new Vector3Int(wx, wy, 0)) + new Vector3(0.5f, 0.2f, 0f);
                Spawn(ch, prefab, pos, gen.H(wx, wy, 602), true);
            }
        }
    }

    static void Occupy(HashSet<Vector2Int> occ, int cx, int cy, int r)
    {
        for (int dx = -r; dx <= r; dx++)
           for (int dy = -r; dy <= r; dy++)
              occ.Add(new Vector2Int(cx + dx, cy + dy));
    }
    bool FlatAround(int x, int y, int level)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                var t = gen.SampleTerrain(x + dx, y + dy);
                if (t.water || t.level != level) return false;
            }
        }
        return true;
    }
    

    bool NearWater(int x, int y, int side, int down, int up)
    {
        for (int dx = -side; dx <= side; dx++)
           for (int dy = -down; dy <= up; dy++)
             if (gen.Sample(x + dx, y + dy).water) return true;
        return false;
    }
    Vector3 CellBase(int x, int y)
    {
        return groundMap.CellToWorld(new Vector3Int(x, y, 0)) + new Vector3(0.05f, 0.1f, 0f);
    }
    GameObject Spawn(Chunk ch, GameObject prefab, Vector3 pos, float variation, bool variate)
    {
        return Spawn(ch, prefab, pos, variation, variate, Color.white);
    } 

    GameObject Spawn(Chunk ch, GameObject prefab, Vector3 pos, float variation, bool variate, Color tint)
    {
        GameObject go;
        Stack<GameObject> st;
        if (pool.TryGetValue(prefab, out st) && st.Count > 0)
        {
            go = st.Pop();
            go.transform.position = pos;
            go.SetActive(true);
        }
        else
        {
            go = Instantiate(prefab, pos, Quaternion.identity, objectsRoot);
        }

        if (variate)
        {
            var sr = go.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                sr.flipX = variation < 0.5f;
                float br = 0.9f + 0.1f * Mathf.Repeat(variation * 7.31f, 1f);
                sr.color = new Color(tint.r * br, tint.g * br, tint.b * br, 1f);
            }
        }
        ch.objs.Add(new Spawned { go = go, prefab = prefab });
        return go;
    }
    void PaintShore(Cell[,] cells, int x0, int y0, int n)
    {
        if (shoreMap == null || shoreTiles.Length < 9 || innerCorners.Length < 4) return;

        var land = new bool[n + 2, n + 2];
        for (int y = -1; y <= n; y++)
        {
            for (int x = -1; x <= n; x++)
            {
                bool inside = x >= 0 && x < n && y >= 0 && y < n;
                Cell c = inside ? cells[x, y] : gen.Sample(x0 + x, y0 + y);
                land[x + 1, y + 1] = !c.water;
            }
        }
        var tiles = new TileBase[n * n * ShoreLayers];
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                int px = x + 1, py = y + 1;
                if (land[px, py]) continue;

                int i = x + y * n;
                int layer = 0;
                bool up = land[px, py + 1], down = land[px, py - 1];
                bool left = land[px - 1, py], right = land[px + 1, py];

                if (up || down || left || right)
                {
                    int row = up ? 0 : down ? 2 : 1;
                    int col = left ? 0 : right ? 2 : 1;
                    tiles[i + n * n * layer++] = shoreTiles[row * 3 + col];

                    if ((up && down) || (left && right))
                    {
                        int row2 = down ? 2 : row;
                        int col2 = right ? 2 : col;
                        tiles[i + n * n * layer++] = shoreTiles[row2 * 3 + col2];
                    }
                }
                if (!up && !left && land[px - 1, py + 1]) tiles[i + n * n * layer++] = innerCorners[0];
                if (!up && !right && land[px + 1, py + 1]) tiles[i + n * n * layer++] = innerCorners[1];
                if (!down && !left && land[px - 1, py - 1]) tiles[i + n * n * layer++] = innerCorners[2];
                if (!down && !right && land[px + 1, py - 1]) tiles[i + n * n * layer++] = innerCorners[3];
            }
        }
        shoreMap.SetTilesBlock(new BoundsInt(x0 , y0, 0, n, n, ShoreLayers), tiles);
    }

    void ClearShore(int x0, int y0, int n)
    {
        if (shoreMap == null) return;
        shoreMap.SetTilesBlock(new BoundsInt(x0, y0, 0, n, n, ShoreLayers), new TileBase[n * n * ShoreLayers]);
    }

    bool EsCamino(Cell c) => !c.water && c.path && c.biome != Bioma.Nieve;

    bool EsPastoJuntoACamino(int x, int y)
    {
        var c = gen.Sample(x, y);
        return !c.water && !c.path && c.biome != Bioma.Nieve && c.biome != Bioma.Playa;
    }

    void PaintPathEdges(Cell[,] cells, int x0, int y0, int n)
    {
        if (pathEdgeMap == null || pathSides.Length < 9 || pathCorners.Length < 4) return;

        var tiles = new TileBase[n * n * ShoreLayers];

        for (int  y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                if (!EsCamino(cells[x, y])) continue;

                bool G(int dx, int dy) => EsPastoJuntoACamino(x0 + x + dx, y0 + y + dy);
                bool up = G(0, 1), down = G(0, -1), left = G(-1, 0), right = G(1, 0);

                int i = x + y * n;
                int layer = 0;
                void Poner(TileBase t) => tiles[i + n * n * layer++] = t;

                if (up || down || left || right)
                {
                    int row = up ? 0 : down ? 2 : 1;
                    int col = left ? 0 : right ? 2 : 1;
                    Poner(pathSides[row * 3 + col]);

                    if ((up && down )|| (left && right ))
                      Poner(pathSides[(down ? 2 : row) * 3 + (right ? 2 : col)]);
                }
                if (!up && !left && G(-1, 1)) Poner(pathCorners[0]);
                if (!up && !right && G(1, 1)) Poner(pathCorners[1]);
                if (!down && !left && G(-1, -1)) Poner(pathCorners[2]);
                if (!down && !right && G(1, -1)) Poner(pathCorners[3]);
            }
        }
        pathEdgeMap.SetTilesBlock(new BoundsInt(x0, y0, 0, n, n, ShoreLayers), tiles);
    }

    readonly Dictionary<Vector2Int, bool> cacheNieve = new Dictionary<Vector2Int, bool>();
    const int MargenNieve = 2;

    bool CercaDeNieve(int x, int y)
    {
        var key = new Vector2Int(x, y);
        if (cacheNieve.TryGetValue(key, out bool cerca)) return cerca;

        for (int dx = -MargenNieve; dx <= MargenNieve && !cerca; dx++)
            for (int dy = -MargenNieve; dy <= MargenNieve && !cerca; dy++)
               cerca = gen.Sample(x + dx, y + dy).biome == Bioma.Nieve;

        cacheNieve[key] = cerca;
        return cerca;
    }

    bool High(Cell[,] cells, int x, int y, int x0, int y0, int n, int level)
    {
        bool alto;
        if (x >= 0 && x < n && y >= 0 && y < n)
           alto = !cells[x, y].water && cells[x, y].level >= level;
        
        else
        {
            var t = gen.SampleTerrain(x0 + x, y0 + y);
            alto = !t.water && t.level >= level;
        }
        return alto && !CercaDeNieve(x0 + x, y0 + y);
    }
    void PaintCliff(Tilemap map, int level, Cell[,] cells, int x0, int y0, int n)
    {
        if (map == null || cliffTop.Length < 9) return;
        var tiles = new TileBase[n * n];

        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                bool H(int dx, int dy) => High(cells, x + dx, y + dy, x0, y0, n, level);
                int i = x + y * n;

                if (H(0, 0))
                {
                    int row = !H(0, 1) ? 0 : !H(0, -1) ? 2 : 1;
                    int col = !H(-1, 0) ? 0 : !H(1, 0) ? 2 : 1;
                    tiles[i] = cliffTop[row * 3 + col];

                    if (row == 1 && col == 1 && cliffInner.Length >= 4)
                    {
                        TileBase corner = null;
                        if (!H(-1, 1)) corner = cliffInner[0];
                        else if (!H(1, 1)) corner = cliffInner[1];
                        else if (!H(-1, -1)) corner = cliffInner[2];
                        else if (!H(1, -1)) corner = cliffInner[3];
                        if (corner != null) tiles[i] = corner;
                    }
                    continue;
                }
                for (int k = 1; k <= cliffFace.Length / 3; k++)
                {
                    if (!H(0, k)) continue;
                    int col = !H(-1, k) ? 0 : !H(1, k) ? 2 : 1;
                    tiles[i] = cliffFace[(k - 1) * 3 + col];
                    break;
                }
            }
        }
        map.SetTilesBlock(new BoundsInt(x0, y0, 0, n, n, 1), tiles);
    }

    (Meseta m, Vector2Int pos) GetMeseta(int rx, int ry)
    {
        var key = new Vector2Int(rx, ry);
        if (mesetas.TryGetValue(key, out var found)) return found;

        (Meseta m, Vector2Int pos) result =  (null, default);
        if (Has(settings.mesetas) && gen.H(rx, ry, 500) < settings.mesetaChance)
        {
            int idx = Mathf.Min(settings.mesetas.Length - 1, (int)(gen.H(rx, ry, 501) * settings.mesetas.Length));
            var m = settings.mesetas[idx];
            int R = settings.mesetaRegion;
            int freeX = R - m.size.x - 2, freeY = R - m.size.y - 2;

            if (m.prefab != null && m.size.x > 0 && m.size.y > 0 && freeX >= 0 && freeY >= 0)
            {
                var pos = new Vector2Int(
                    rx * R + 1 + Mathf.Min(freeX, (int)(gen.H(rx, ry, 502) * (freeX + 1))),
                    ry * R + 1 + Mathf.Min(freeY, (int)(gen.H(rx, ry, 503) * (freeY + 1))));
                if (MesetaFits(pos, m.size)) result = (m, pos);
                
            }
        }
        mesetas[key] = result;
        return result;
    }

    bool MesetaFits(Vector2Int pos, Vector2Int size)
    {
        for (int x = -1; x <= size.x; x++)
        {
            for (int y = -1; y <= size.y; y++)
            {
                var c = gen.Sample(pos.x + x, pos.y + y);
                if (c.water || c.level != 0 || c.path || c.inVillage || CercaDeNieve(pos.x + x, pos.y + y)) return false;
            }
        }
        return true;
    }

    bool InMeseta(int x, int y, int margin)
    {
        if (!Has(settings.mesetas)) return false;
        int R = settings.mesetaRegion;
        for (int ry = WorldGen.FloorDiv(y - margin, R); ry <= WorldGen.FloorDiv(y + margin, R); ry ++)
        {
            for (int rx = WorldGen.FloorDiv(x - margin, R); rx <= WorldGen.FloorDiv(x + margin, R); rx++)
            {
                var (m, pos) = GetMeseta(rx, ry);
                if (m == null) continue;
                if (x >= pos.x - margin && x < pos.x + m.size.x + margin &&
                    y >= pos.y - margin && y < pos.y + m.size.y + margin) return true;
            }
        }
        return false;
    }

    void SpawnMesetas(Chunk ch, int x0, int y0, int n)
    {
        if (!Has(settings.mesetas)) return;
        int R = settings.mesetaRegion;
        for (int ry = WorldGen.FloorDiv(y0, R); ry <= WorldGen.FloorDiv(y0 + n - 1, R); ry++)
        {
            for (int rx = WorldGen.FloorDiv(x0, R); rx <= WorldGen.FloorDiv(x0 + n - 1, R); rx++)
            {
                var (m, pos) = GetMeseta(rx, ry);
                if (m == null) continue;
                if (pos.x < x0 || pos.x >= x0 + n || pos.y < y0 || pos.y >= y0 + n) continue;
                Spawn(ch, m.prefab, groundMap.CellToWorld(new Vector3Int(pos.x, pos.y, 0)), 0f, false);
            }
        }
    }

    [ContextMenu("Regenerate")]
    public void Regenerate()
    {
        foreach (var k in new List<Vector2Int>(loaded.Keys)) Unload(k);
        queue.Clear();
        Init();
        mesetas.Clear();
        cacheNieve.Clear();
        lastChunk = new Vector2Int(int.MinValue, int.MinValue);
    }
}

