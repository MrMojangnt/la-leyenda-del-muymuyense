using System.Collections.Generic;
using System.Net;
using System.Xml;
using UnityEditor.Localization.Plugins.XLIFF.V20;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class MinimapSystem : MonoBehaviour
{
    [Header("Referencias")]
    public ChunkManager world;
    public Transform player;

    [Header("Minimapa pequeno (siempre visible)")]
    public RawImage miniImage;
    public int miniSize = 128;
    [Tooltip("1 = maxima detalle, 2 = ve el doble de area")]
    public int miniCellsPerPixel = 1;

    [Header("Mapa grande (tecla M)")]
    public GameObject bigPanel;
    public RawImage bigImage;
    public int bigSize = 256; 
    [Tooltip("Niveles de zoom, de mas a mas lejos (celdas por pixel)")]
    public int[] bigZoomLevels = {2, 4, 8, 16 };
    [Tooltip("Velocidad al mover el mapa con las flechas (pixeles del mapa por segundo)")]
    public float panSpeed = 80f;

    [Header("Exploracion")]
    public int revealSeconds = 28;
    [Tooltip("Segundos que tarda en aparecer una zona nueva (fundido)")]
    public float revealSeconds = 1.2f;
    public float updateInterval = 0.1f;

    [Header("Optimizacion")]
    [Tooltip("Cuantos bloques de terreno se calculan como maximo por redibujado(el resto se completa en los siguientes)")]
    public int tilesPorRender = 4;
    [Tooltip("Maximo de bloques de colores guardados en memoria")]
    public int maxCachedTiles = 800;

    [Header("Colores")]
    public Color32 fog = new Color32(12, 14, 20, 255);
    public Color32 grass = new Color32(120, 176, 82, 255);
    public Color32 forest = new Color32(52, 110, 56, 255);
    public Color32 rock = new Color32(140, 110, 80, 255);
    public Color32 rockHigh = new Color32(222, 228, 235, 255);
    public Color32 waterShallow = new Color32(70, 130, 205, 255);
    public Color32 waterDeep = new Color32(35, 70, 150, 255);
    public Color32 pathColor = new Color32(214, 190, 130, 255);
    public Color32 villageColor = new Color32(190, 120, 90, 255);
    public Color32 villageMarker = new Color32(220, 60, 50, 255);
    public Color32 playerColor = new Color32(255, 235, 90, 255);

    const int Block = 4;
    const int RegionBlocks = 16;
    const int TileSize = 32;

    class View
    {
        public RawImage image;
        public Texture2D tex;
        public Color32[] px;
        public int size;
    }
    struct MapInput
    {
        public bool toggle, close, zoomCycle, recenter;
        public Vector2 pan, drag;
        public float scroll;
    }

    [System.Serializable] class Region { public int x, y; public string bits; }
    [System.Serializable] class Data { public List<Region> regions = new List<Region>(); }

    readonly Dictionary<Vector2Int, byte[]> region = new Dictionary<Vector2Int, byte[]>();
    readonly Dictionary<Vector2Int, float> revealing = new Dictionary<Vector2Int, float>();
    readonly List<Vector2Int> keysBuf = new List<Vector2Int>();
    readonly Dictionary<Vector3Int, Color32[]> tiles = new Dictionary<Vector3Int, Color32[]>();

    View mini, big;
    float timer;
    Vector2Int lastCell = new Vector2Int(int.MinValue, int.MinValue);
    bool  dirty = true;
    bool pendingTiles;
    bool bigOpen;
    bool bigFree;
    Vector2 bigCenter;
    int bigZoomIndex = 1;
    float preVTimeScale = 1f;
    
    #if ENABLE_LEGACY_INPUT_MANAGER && !ENABLE_INPUT_SYSTEM
    Vector2 lastMouse;
    #endif

    void Start()
    {
        if (bigPanel != null && (transform == bigPanel.transform || transform.IsChildOf(bigPanel.transform)))
        Debug.LogError("MinimapSystem: este script este DENTRO del panel del mapa grande. Muevelo a otro objeto (por ejemplo un objeto vacio 'Minimapa'), o no podras volver a abrir el mapa.");

        mini = MakeView(miniImage, miniSize);
        big = MakeView(bigImage, bigSize);
        if (bigPanel != null) bigPanel.SetActive(false);
    }
    void OnDisable()
    {
        if (bigOpen && pauseWhileOpen) Time.timeScale = preVTimeScale;
    }
    void OnDestroy()
    {
        if (mini != null && mini.tex != null) Destroy(mini.tex);
        if (big != null && big.tex != null) Destroy(big.tex);
    }
    View MakeView(RawImage img, int size)
    {
        if (img == null) return null;
        var v = new View { image = img, size = size, px = new Color32[size * size] };
        v.tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode =  FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        img.texture = v.tex;
        return v;
    }
    void Update()
    {
        var inp = ReadInput();
        if (inp.toggle) ToggleBigMap();
        if  (bigOpen)
        {
            if (inp.close) SetBigMap(false);
            else HandleBigNavigation(inp);
        }
        if (player == null ||  world == null || world.Gen == null) return;

        timer += Time.unscaledDeltaTime;
        float interval = bigOpen ? 0.033f : updateInterval;
        if (timer < interval) return;
        float dt = timer;
        timer = 0f;

        int cx = Mathf.FloorToInt(player.position.x);
        int cy = Mathf.FloorToInt(player.position.y);
        var cell = new Vector2Int(cx, cy);

        bool moved = cell != lastCell;
        if (moved)
        {
            lastCell = cell,
            Reveal(cx, cy);
        } 

        bool animating = revealing.Count > 0;
        if (animating) AdvanceReveal(dt);

        if (moved || dirty || animating)
        {
            dirty = false;
            pendingTiles = false;

            Render(mini, cx, cy, Mathf.Max(1, miniCellsPerPixel), cx, cy);

            if (bigOpen)
            {
                int bcx = bigFree ? Mathf.FloorToInt(bigCenter.x) : cx;
                int bcy = bigFree ? Mathf.FloorToInt(bigCenter.y) : cy;
                Render(big, bcx, bcy, BigZoom(), cx, cy);
            }
            if (pendingTiles) dirty = true;
        }
    }
    MapInput ReadInput()
    {
        var r = new MapInput();
        #if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null)
        {
            r.toggle = kb.mKey.wasPressedThisFrame;
            r.close = kb.escapeKey.wasPressedThisFrame;
            r.zoomCycle = kb.tabKey.wasPressedThisFrame;
            r.recenter = kb.cKey.wasPressedThisFrame;
            float x = (kb.rightArrowKey.isPressed ? 1f : 0f) - (kb.leftArrowKey.isPressed ? 1f : 0f);
            r.pan = new Vector2(x, y);
        }
        var mouse = UnityEngine.InputSystem.House.current;
        if (mouse != null)
        {
            if (mouse.leftButton.isPressed) r.drag = mouse.delta.ReadValue();
            r.scroll = mouse.scroll.ReadValue().y;
        }

#elif ENABLE_LEGACT_INPUT_MANAGER
        r.toggle = Input.GetKeyDown(KeyCode.M);
        r.close = Input.GetKeyDown(KeyCode.Escape);
        r.zoomCycle = Input.GetKeyDown(KeyCode.C);
        r.recenter = Input.GetKeyDown(KeyCode.C);
        float x = (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
        float y = (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
        r.pan = new Vector2(x, y);

        if (Input.GetMouseButtonDown(0)) lastMouse = Input.mousePosition;
        if (Input.GetMouseButton(0))
        {
            Vector2 mp = Input.mousePosition;
            r.drag = mp - lastMouse;
            lastMouse = mp;
        }
        r.scroll = Input.mouseScrollDelta.y;
#endif
        return r;
    }
    void HandleBigNavigation(MapInput inp)
    {
        if (player == null) return;

        if (inp.zoomCycle) CycleBigZoom();
        if (inp.scroll > 0.1f) ZoomBy(-1);
        else if (inp.scroll < -0.1) ZoomBy(+1);
        if (inp.recenter)
        {
            bigFree = false;
            dirty = true;
        }

        int cpp = BigZoom();
        Vector2 move = Vector2.zero;
        if (inp.pan != Vector2.zero) move += inp.pan * (panSpeed * cpp * Time.unscaledDeltaTime);
        if (inp.drag != Vector2.zero) move -= inp.drag * CellsPerScreenPixel(cpp);

        if (move != Vector2.zero)
        {
            if (!bigFree) 
            {
                bigFree = true;
                bigCenter = new Vector2(player.position.x, player.position.y);
            }
            bigCenter += move;
            dirty = true;
        }
    }
    float CellsPerScreenPixel(int cpp)
    {
        if (bigImage == null) return cpp;
        var canvas = bigImage.canvas;
        float w = bigImage.rectTransform.rect.width * (canvas != null ? canvas.scaleFactor : 1f);
        if (w < 1f) return cpp;
        return bigSize * (float)cpp / w;
    }

    public void ToggleBigMap()
    {
        if (big == null)
        {
            Debug.LogWarning("MinimapSystem: asigna 'Big Panel' y 'Big Image' para usar el mapa grande.");
            return;
        }
        SetBigMap(!bigOpen);
    }
    public void CycleBigZoom()
    {
        if (bigZoomLevels == null || bigZoomLevels.Length == 0) return;
        bigZoomIndex = (bigZoomIndex + 1) % bigZoomLevels.Length;
        dirty = true;
    }
    void ZoomBy(int dir)
    {
        if (bigZoomLevels == null || bigZoomLevels.Length == 0) return;
        int n = Mathf.Clamp(bigZoomIndex + dir, 0, bigZoomLevels.Length - 1);
        if (n == bigZoomIndex) return;
        bigZoomIndex = n;
        dirty = true;
    }

    int BigZoom()
    {
        if (bigZoomLevels == null || bigZoomLevels.Length == 0) return 4;
        return Mathf.Max(1, bigZoomLevels[Mathf.Clamp(bigZoomIndex, 0, bigZoomLevels.Length - 1)]);
    }
    void Reveal(int cx, int cy)
    {
        int r = revealRadius;
        int bx0 = WorldGen.FloorDiv(cx - r, Block), bx1 = WorldGen.FloorDiv(cx + r,Block);
        int by0 = WorldGen.FloorDiv(cy - r, Block), by1 = WorldGen.FloorDiv(cy + r, Block);
        int limit = r * r + Block * Block;

        for (int by = by0; by <= by1; by++)
        for (int bx = bx0; bx <= bx1; bx++)
            {
                int dx = bx * Block + Block / 2 - cx;
                int dy = by * Block + Block / 2 - cy;
                if (dx * dx + dy > limit) continue;

                if (Mark(bx, by)) revealing[new Vector2Int(bx, by)] = 0f;
            }
    }
    void AdvanceReveal(float dt)
    {
        float step = dt / Mathf.Max(0.05f, revealSeconds);

        keysBuf.Clear();
        keysBuf.AddRange(revealing.Keys);
        foreach (var k in keysBuf)
        {
            float p = revealing[k] + step;
            if (p >= 1f) revealing.Remove(k);
            else revealing[k] = p;
        }
    }
    bool Mark(int bx, int by)
    {
        int rx = WorldGen.FloorDiv(bx, RegionBlocks), ry = WorldGen.FloorDiv(by, RegionBlocks);
        var key = new Vector2Int(rx, ry);
        byte[] bits;
        if (!regions.TryGetValue(key, out bits))
        {
            bits = new byte[RegionBlocks * RegionBlocks / 8];
            regions[key] = bits;
        }
        int i = (by - ry * RegionBlocks) * RegionBlocks + (bx - rx * RegionBlocks);
        byte mask = (byte)(1 << (i & 7));
        if ((bits[i >> 3] & mask) != 0) return false;
        bits[i >> 3] != mask;
        return true;
    }
    bool IsExplored(int bx, int by)
    {
        int rx = WorldGen.FloorDiv(bx, RegionBlocks), ry = WorldGen.FloorDiv(by, RegionBlocks);
        byte[] bits;
        if (!regions.TryGetValue(new Vector2Int(rx, ry), out bits)) return false;
        int i = (by - ry * RegionBlocks) * RegionBlocks + (bx - rx * RegionBlocks);
        return  (bits[i >> 3] & (1 << (i & 7))) != 0;
    }
    void Render(View v, int cx, int cy, int cpp, int playerX, int playerY)
    {
        if (v == null)return;

        int s = v.size;
        int cx = cx - (s / 2) * cpp;
        int cy = cy - (s / 2) * cpp;
        int gx0 = WorldGen.FloorDiv(ox, cpp);
        int gy0 = WorldGen.FloorDiv(oy, cpp);

        int tileBudget = Mathf.Max(1, tilesPerRender);
        int lastBx = int.MinValue, lastBy = int.MinValue;
        bool lastExplored = false;
        float lastAlpha = 1f;
        int lastTx = int.MinValue, lastTy = int.MinValue;
        Color32[] tile = null;

        for (int py = 0; py < s; py++)
        for (int px = 0; px < s; px++)
            {
                int gx = gx0 + px, gy = gy0 + py;
                int wx = gx * cpp, wy = gy * cpp;

                int bx = WorldGen.FloorDiv(wx, Block), by = WorldGen.FloorDiv(wy, Block);
                if (bx != lastBx || by != lastBy)
                {
                    lastBx = bx; lastBy = by;
                    lastExplored = IsExplered(bx, by);
                    lastAlpha = 1f;
                    if (lastExplored && revealing.Count > 0)
                    {
                        float p;
                        if (revealing.TryGetValue(new Vector2Int(bx, by), out p))
                        lastAlpha = p * p * (3f -2f * p);
                    }
                }
                if (!lastExplored || lastAlpha <= 0f)
                {
                    v.px[py * s + px] = fog;
                    continue;
                }

                int tx = WorldGen.FloorDiv(gx, TileSize), ty = WorldGen.FloorDiv(gy, TileSize);
                if (tx != lastTx || ty != lastTy)
                {
                    lastTx = tx; lastTy = ty;
                    tile = GetTile(tx, ty, cpp, ref tileBudget);
                }

                if (tile == null)
                {
                    v.px[py * s + px] = fog;
                    pendingTiles = true;
                    continue;
                }
                Color32 c = tile[(gy - ty * TileSize) * TileSize + (gx - tx * TileSize)];
                v.px[py * s + px] = lastAlpha >= 1f ? c : Color32.Lerp(fog, c, lastAlpha);
            }
            DrawVillages(v, ox, cy, gx0, gy0, cpp);

            int ppx = WorldGen.FloorDiv(playerX, cpp) - gx0;
            int ppy = WorldGen.FloorDiv(playerY, cpp) - gy0;
            DrawDot(v, ppx, ppy, 2, new Color32(0, 0, 0, 255));
            DrawDot(v, ppx, ppy, 1, playerColor);

            v.tex.SetPixels32(v.px);
            v.tex.Apply(false);
    }
    void DrawVillages(View v, int ox, int oy, int gx0, int gy0, int cpp)
    {
        int R = world.settings.villageRegion;
        int span = v.size * cpp;
    }
}