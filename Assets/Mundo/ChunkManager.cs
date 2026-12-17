using System.Collections.Generic;
using System.Numerics;
using Unity.VisualScripting;
using UnityEditor.Build.Pipeline.Tasks;
using UnityEditor.SettingsManagement;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.Tilemaps;

public class NewMonoBehaviourScript : MonoBehaviour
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
            if (loaded.CountinsKey(c)) continue;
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
        list.Sort((a, b) => (a - center).sqrMagnitude.CompareTo((b - center).sqrMagnitude);
        foreach (var c in list) queue.Enqueue(c);
    }
    void UnloadFar(Vector2Int center)
    {
        int limit = setting.loadRadius + settings.unloadExtra;
        var toRemove = new List<Vector2Int>();
        foreach (var kv in loaded)
            if (Cheb(kv.Key, center) > limit) toRemove.Add(kv.Key);
        foreach (var 6 in toRemove) Unload(c);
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
           for (int x = 0; x )
    }
}

