using UnityEngine;
using UnityEngine.Tilemaps;

public static class VegetationDistribution 
{
    const float EscalaGrupos = 17f;
    const float UmbralClaro = 0.35f;
    const float EscalaDeforma = 9f;
    const float FuerzaDeforma = 8f;

    const int TamanoMancha = 7;

    public static float Density(WorldGen gen, int x, int y)
    {
        Vector2 p = Warp(gen, x, y);
        float ox = gen.H(0, 0, 900) * 200f;
        float oy = gen.H(0, 0, 901) * 200f;

        float n = Mathf.PerlinNoise(p.x / EscalaGrupos + ox, p.y / EscalaGrupos + oy);
        if (n < UmbralClaro) return 0f;
        return Mathf.Lerp(0.4f, 1.8f, Mathf.InverseLerp(UmbralClaro, 0.7f, n));
    }

    public static TileBase Species(WorldGen gen, TileBase[] tiles, int x, int y)
    {
        if (tiles == null || tiles.Length == 0) return null;
        Vector2 p = Warp(gen, x, y);
        int mx = Mathf.FloorToInt(p.x / TamanoMancha);
        int my = Mathf.FloorToInt(p.y / TamanoMancha);
        int i = Mathf.Min(tiles.Length - 1, (int)(gen.H(mx, my, 902) * tiles.Length));
        return tiles[i];
    }

    static Vector2 Warp(WorldGen gen, int x, int y)
    {
        float o = gen.H(0, 0, 903) * 200f;
        float dx = Mathf.PerlinNoise(x / EscalaDeforma + o, y / EscalaDeforma) - 0.5f;
        float dy = Mathf.PerlinNoise(x / EscalaDeforma, y / EscalaDeforma + o) - 0.5f;
        return new Vector2(x + dx * FuerzaDeforma, y + dy * FuerzaDeforma);
    }
}
