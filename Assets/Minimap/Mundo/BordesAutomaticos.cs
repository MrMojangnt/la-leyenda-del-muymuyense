
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(ChunkManager))]
public class BordesAutomaticos : MonoBehaviour
{
    public int radio = 30;

    ChunkManager cm;
    Tilemap mapa;
    Tile[] bordes;
    float espera;

    void Update()
    {
        espera -= Time.deltaTime;
        if (espera > 0f) return;
        espera = 0.3f;

        if (cm == null) cm = GetComponent<ChunkManager>();
        if (cm.target == null) return;
        if (bordes == null && !Preparar()) return;

        Pintar();
    }

    bool Pasto(Vector3Int c)
    {
        if (cm.waterMap.HasTile(c) || cm.pathMap.HasTile(c) || !cm.groundMap.HasTile(c)) return false;
        var b = cm.SampleAt(new Vector3(c.x, c.y, 0)).biome;
        return b != Bioma.Nieve && b != Bioma.Playa;
    }
    void Pintar()
    {
        mapa.ClearAllTiles();
        var centro = cm.groundMap.WorldToCell(cm.target.position);

        for (int y = -radio; y <= radio; y++)
        for (int x = -radio; x <= radio; x++)
            {
                var c = new Vector3Int(centro.x + x, centro.y + y, 0);
                if(!cm.waterMap.HasTile(c) && !cm.pathMap.HasTile(c)) continue;

                bool P(int dx, int dy) => Pasto(c + new Vector3Int(dx, dy, 0));
                bool u = P(0, 1), r = P(1, 0), d = P(0, -1), l = P(-1, 0);

                bool[] on =
                {
                    u, r, d, l,
                    !u && !l && P(-1, 1), !u && !r && P(1, 1),
                    !d && !l && P(-1, -1), !d && !r && P(1, -1),
                    u && l, u && r, d && l, d && r
                };

                for (int k = 0; k < 12; k++)
                     if (on[k]) mapa.SetTile(new Vector3Int(c.x, c.y, k), bordes[k]);
            }
    }
    bool Preparar()
    {
        var centro = cm.groundMap.WorldToCell(cm.target.position);
        Sprite suelo = null;
        for (int i = 0; i < 400 && suelo == null; i++)
        {
            var c = centro + new Vector3Int(i % 20 - 10, i / 20 - 10, 0);
            if(Pasto(c)) suelo = cm.groundMap.GetSprite(c);
        }
        if (suelo == null) return false;

        Color pasto = LeerColor(suelo);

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

        bordes = new Tile[12];
        for (int k = 0; k < 12; k++) bordes[k] = CrearTile(k, pasto);

        Debug.LogWarning("BordesAutomaticos activos");
        return true;
    }
    static Color LeerColor(Sprite s)
    {
        var rt = RenderTexture.GetTemporary(s.texture.width, s.texture.height, 0,
                 RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(s.texture, rt);
        var antes = RenderTexture.active;
        RenderTexture.active = rt;

        var t = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        var zonas = s.textureRect;
        t.ReadPixels(new Rect((int)zonas.center.x, (int)zonas.center.y, 1, 1), 0, 0);
        t.Apply();

        RenderTexture.active = antes;
        RenderTexture.ReleaseTemporary(rt);
        Color color = t.GetPixel(0, 0);
        Destroy(t);
        color.a = 1f;
        return color;
    }

    static bool Forma(int k, int x, int y)
    {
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
    static Tile CrearTile(int k, Color pasto)
    {
        var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < 16; y++)
        for (int x = 0; x < 16; x++)
            {
                Color c = Color.clear;
                if (Forma(k,  x, y))  c = pasto;
                else if (k < 8 && ((x > 0 && Forma(k, x - 1, y)) || (x < 15 && Forma(k, x + 1, y)) || 
                         (y > 0 && Forma(k, x, y - 1)) || (y < 15 && Forma(k, x, y + 1))))
                     c = new Color(0f, 0f, 0f, 0.25f);
                tex.SetPixel(x, 15 - y, c);

            }
            tex.Apply();

            var tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
            return tile;
    }
}
