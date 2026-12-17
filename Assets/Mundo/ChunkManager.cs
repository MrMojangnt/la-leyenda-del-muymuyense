using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ChunkManager : MonoBehaviour
{
    public WorldSettings setting;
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

    WorldGen gen;
    readonly Dictionary<Vector2Int, Chunk> loaded = new Dictionary<Vector2Int, Chunk>();
    readonly Dictionary<GameObject, Stack<GameObject>> pool = new Dictionary<GameObject, Stack<GameObject>>();
    readonly Queue<Vector2Int> queue = new Queue<Vector2Int>();
    TileBase[] empty;
    Vector2Int lastChunk = new Vector2Int(int.MinValue, int.MinValue);

    public WorldGen Gen => gen;

    void Awake()
    {
        Init();
    } 

    void Init()
    {
        gen = new WorldGen(setting);
        int n = setting.chunkSize;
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
        if (target == null) return;
        if (placeTargetAtSpawn) target.position = gen.FindSpawn();

        lastChunk = ToChunk(target.position);
        RebuildQueue(lastChunk);
        int pre = 9;
        while (pre-- > 0 && queue.Count > 0) Generate(queue.Dequeue());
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
        while (queue.Count > 0 && made < setting.chunksPerFrame)
        {
            var c = queue.Dequeue();
            if (loaded.ContainsKey(c)) continue;
            if (Cheb(c, lastChunk) > Settings.loadRadius) continue;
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
        int r = Settings.loadRadius;
        var list = new List<Vector2Int>();
        for (int dx = -r; dx <= r; dx++)
           for (int dy = -r; dy <= r; dy++)
            {
                var c = new Vector2Int(center.x + dx, center.y + dy);
                if (!loaded.ContainsKey(c)) list.Add(c);
            }
        list.Sort((a, b) => (a - center).sqrMagnitude.CompareTo((b - center).sqrMagnitude));
        foreach (var c in list) queue.Enqueue(c);
    }
    void UnloadFar(Vector2Int center)
    {
        int limit = setting.loadRadius + settings.unloadExtra;
        var toRemove = new List<Vector2Int>();
        foreach (var kv in loaded)
            if (Cheb(kv.Key, center) > limit) toRemove.Add(kv.Key);
        foreach (var c in toRemove) Unload(c);
    }
    void Unload(Vector2Int c)
    {
        Chunk ch;
        if (!loaded.TryGetValue(c, out ch)) return;

        int n = setting.chunkSize;
        var b = new BoundsInt(c.x * n, c.y * n, 0, n, n, 1);
        groundMap.SetTilesBlock(b, empty);
        waterMap.SetTilesBlock(b, empty);
        pathMap.SetTilesBlock(b, empty);
        cliff1Map.SetTilesBlock(b, empty);
        cliff2Map.SetTilesBlock(b, empty);
        decoMap.SetTilesBlock(b, empty);

        foreach (var sp in ch.objs)
        {
            sp.go.SetActive(false);
            Stack<GameObject> st;
            if (!pool.TryGetValue(sp.prefab, out st)) {st = new Stack<GameObject>(); pool[sp.prefab] = st; }
            st.Push(sp.go);
        }
        loaded.Remove(c);
    }
    void Generate(Vector2Int c)
    {
        int n = settings.chunkSize;
        int x0 = c.x * n, y0 = c.y * n;

        var cells = new Cell[n, n];
        var g = new TileBase[n * n];
        var w = new TileBase[n * n];
        var p = new TileBase[n * n];
        var c1 = new TileBase[n * n];
        var c2 = new TileBase[n * n];
        var d = new TileBase[n * n];

        for (int y = 0; y < n; y++)
           for (int x = 0; x < n; x++)
            {
                int wx = x0 + x, wy = y0 + y;
                var cell = gen.Sample(wx, wy);
                cells[x, y] = cell;
                int i = x + y * n;

                g[i] = PickGrass(wx, wy);
                
                int i = x + y * n;

                g[i] = PickGrass(wx, wy);

                if (cell.water)
                {
                    w[i] = Settings.waterTile;
                    continue;
                }

                if (cell.path) p[i] = setting.pathTile;
                if (cell.level >= 1) c1[i] = settings.cliffTile;
                if (cell.level >= 2) c2[i] = settings.cliffTile2 != null ? setting.cliffTile2 : setting.cliffTile;
                d[i] = PickDeco(wx, wy, cell);
            }
        var b = new BoundsInt(x0, y0, 0, n, n, 1);
        groundMap.SetTilesBlock(b, g);
        waterMap.SetTilesBlock(b, w);
        pathMap.SetTilesBlock(b, p);
        cliff1Map.SetTilesBlock(b, c1);
        cliff2Map.SetTilesBlock(b, c2);
        decoMap.SetTilesBlock(b, d);
        
        var chunk = new Chunk();
        loaded[c] = chunk;

        SpawnTrees(chunk, cells, x0, y0, n);
        SpawnRocks(chunk, cells, x0, y0, n);
        SpawnHouses(chunk, x0, y0, n);
    }

    TileBase PickGrass(int x, int y)
    {
        var t = setting.grassTiles;
        if (t == null || t.Length == 0) return null;
        if (t.Length == 1) return t[0];
        if (gen.H(x, y, 7) > settings.grassVariantChance) return t[0];
        int idx = 1 + Mathf.Min(t.Length - 2, (int)(gen.H(x, y, 8) * (t.Length - 1)));
        return t[idx];
    }
    TileBase PickDeco(int x, int y, Cell cell)
    {
        if (cell.path || cell.inVillage) return null;
        float r = gen.H(x, y, 50);

        if (cell.level >= 1) return r < 0.03f ? RandTile(setting.pebbles, x, y) : null;
        if (cell.forestDensity > 0.55f) return r < 0.04f ? RandTile(setting.mushrooms, x, y) : null;
        if (gen.Patch(x, y) > 0.6f) return r < 0.30f ? RandTile(setting.flowers, x, y) : null;
        return r < 0.01f ? RandTile(setting.pebbles, x, y) : null;
    }
    TileBase RandTile(TileBase[] a, int x, int y)
    {
        if (a == null || a.Length == 0) return null;
        return a[Mathf.Min(a.Length - 1, (int)(gen.H(x, y, 60) * a.Length))];
    }

    void SpawnTrees(Chunk ch, Cell[,] cells, int x0, int y0, int n)
    {
        int B = Mathf.Max(1, settings.treeBlock);
        for (int by = WorldGen.FloorDiv(y0, B); by <= WorldGen.FloorDiv(y0 + n - 1, B); by++)
        {
            int cx = bx * B + Mathf.Min(B - 1, (int)(gen.H(bx, by, 100) * B));
            int cy = by * B + Mathf.Min(B - 1, (int)(gen.H(bx, by, 101) * B));
            if (cx < x0 || cx >= x0 + n || cy < y0 || cy >= y0 + n) continue;

            var cell = cells[cx - x0, cy - y0];
            if (cell.water || cell.path || cell.inVillage) continue;

            float chance = cell.level 
        }
    }
}

