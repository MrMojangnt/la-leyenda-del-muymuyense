using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(ChunkManager))]
public class BordesAutomaticos : MonoBehaviour
{
    public int radio = 28;

    ChunkManager cm;
    Tilemap mapa;
    float espera;

    // 0 agua/camino, 1 playa, 2 nieve, 3 montana, 4 pradera, 5 bosque
    // el numero mayor se monta sobre el menor
    readonly Color?[] colores = new Color?[6];
    readonly Tile[,][] tiles = new Tile[6, 2][];

    void Update()
    {
        espera -= Time.deltaTime;
        if (espera > 0f) return;
        espera = 0.5f;

        if (cm == null) cm = GetComponent<ChunkManager>();
        if (cm.target == null) return;
        if (mapa == null) CrearMapa();

        Pintar();
    }

    void CrearMapa()
    {
        var go = new GameObject("BordesAuto");
        go.transform.SetParent(cm.groundMap.transform.parent, false);
        mapa = go.AddComponent<Tilemap>();
        var rend = go.AddComponent<TilemapRenderer>();
        var camino = cm.pathMap.GetComponent<TilemapRenderer>();
        rend.sharedMaterial = camino.sharedMaterial;
        rend.sortingLayerID = camino.sortingLayerID;
        rend.sortingOrder = camino.sortingOrder + 1;

        if (cm.shoreMap != null) cm.shoreMap.GetComponent<TilemapRenderer>().enabled = false;
        if (cm.pathEdgeMap != null) cm.pathEdgeMap.GetComponent<TilemapRenderer>().enabled = false;
    }

    int Tipo(Vector3Int c)
    {
        if (!cm.groundMap.HasTile(c) || cm.cliff1Map.HasTile(c)) return -1;
        if (cm.waterMap.HasTile(c) || cm.pathMap.HasTile(c)) return 0;

        switch (cm.SampleAt(new Vector3(c.x, c.y, 0)).biome)
        {
            case Bioma.Playa: return 1;
            case Bioma.Nieve: return 2;
            case Bioma.Montana: return 3;
            case Bioma.Bosque: return 5;
            default: return 4;
        }
    }

    void Pintar()
    {
        mapa.ClearAllTiles();
        var centro = cm.groundMap.WorldToCell(cm.target.position);
        var inicio = new Vector3Int(centro.x - radio - 1, centro.y - radio - 1, 0);
        int lado = radio * 2 + 3;

        var tipos = new int[lado, lado];
        for (int y = 0; y < lado; y++)
            for (int x = 0; x < lado; x++)
                tipos[x, y] = Tipo(inicio + new Vector3Int(x, y, 0));

        for (int y = 1; y < lado - 1; y++)
        for (int x = 1; x < lado - 1; x++)
        {
            int propio = tipos[x, y];
            if (propio < 0) continue;

            for (int t = propio + 1; t < 6; t++)
            {
                Vector3Int vecino = default;
                bool P(int dx, int dy)
                {
                    if (tipos[x + dx, y + dy] != t) return false;
                    vecino = inicio + new Vector3Int(x + dx, y + dy, 0);
                    return true;
                }

                bool u = P(0, 1), r = P(1, 0), d = P(0, -1), l = P(-1, 0);
                bool[] on =
                {
                    u, r, d, l,
                    !u && !l && P(-1, 1),  !u && !r && P(1, 1),
                    !d && !l && P(-1, -1), !d && !r && P(1, -1),
                    u && l, u && r, d && l, d && r
                };

                for (int k = 0; k < 12; k++)
                {
                    if (!on[k]) continue;
                    var set = Juego(t, propio == 0, vecino);
                    if (set == null) break;
                    var pos = inicio + new Vector3Int(x, y, 0);
                    pos.z = t * 12 + k;
                    mapa.SetTile(pos, set[k]);
                }
            }
        }
    }

    Tile[] Juego(int t, bool duro, Vector3Int muestra)
    {
        int v = duro ? 1 : 0;
        if (tiles[t, v] != null) return tiles[t, v];

        if (colores[t] == null)
        {
            var s = cm.groundMap.GetSprite(muestra);
            if (s == null) return null;
            colores[t] = Promedio(s);
        }

        tiles[t, v] = new Tile[12];
        for (int k = 0; k < 12; k++) tiles[t, v][k] = CrearTile(k, colores[t].Value, duro);
        return tiles[t, v];
    }

    static Color Promedio(Sprite s)
    {
        var rt = RenderTexture.GetTemporary(s.texture.width, s.texture.height, 0,
            RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(s.texture, rt);
        var antes = RenderTexture.active;
        RenderTexture.active = rt;

        var z = s.textureRect;
        var t = new Texture2D((int)z.width, (int)z.height, TextureFormat.RGBA32, false);
        t.ReadPixels(new Rect((int)z.x, (int)z.y, (int)z.width, (int)z.height), 0, 0);
        t.Apply();

        RenderTexture.active = antes;
        RenderTexture.ReleaseTemporary(rt);

        Color suma = Color.clear;
        var px = t.GetPixels();
        foreach (var c in px) suma += c;
        Destroy(t);

        suma /= px.Length;
        suma.a = 1f;
        return suma;
    }

    static bool Forma(int k, int x, int y)
    {
        if (x < 0 || y < 0 || x > 15 || y > 15) return false;

        int[] p = { 3,3,4,4,3,2,2,3,4,5,4,3,2,3,3,3 };
        if (k == 0) return y < p[x];
        if (k == 1) return 15 - x < p[y];
        if (k == 2) return 15 - y < p[15 - x];
        if (k == 3) return x < p[15 - y];

        int q = (k - 4) % 4;
        if (q % 2 == 1) x = 15 - x;
        if (q >= 2) y = 15 - y;

        if (k < 8) return x * x + y * y < 16;
        return x < 9 && y < 9 && (9 - x) * (9 - x) + (9 - y) * (9 - y) > 36;
    }

    static int Distancia(int k, int x, int y)
    {
        for (int d = 1; d <= 5; d++)
            for (int dx = -d; dx <= d; dx++)
                for (int dy = -d; dy <= d; dy++)
                    if (Forma(k, x + dx, y + dy)) return d;
        return 99;
    }

    static Tile CrearTile(int k, Color color, bool duro)
    {
        var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < 16; y++)
        for (int x = 0; x < 16; x++)
        {
            Color c = Color.clear;
            if (Forma(k, x, y)) c = color;
            else if (k < 8)
            {
                int d = Distancia(k, x, y);
                if (duro)
                {
                    if (d == 1) c = new Color(0f, 0f, 0f, 0.25f);
                }
                else
                {
                    bool mostrar = d == 1
                        || (d <= 3 && (x + y) % 2 == 0)
                        || (d <= 5 && (x * 7 + y * 13) % 5 == 0);
                    if (mostrar) { c = color; c.a = d == 1 ? 0.8f : 0.6f; }
                }
            }
            tex.SetPixel(x, 15 - y, c);
        }
        tex.Apply();

        var tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        return tile;
    }
}
