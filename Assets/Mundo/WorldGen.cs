using System.Collections.Generic;
using UnityEngine;

public struct Cell
{
    public float elevation, moisture, forestDensity;
    public int level;
    public bool water, path, inVillage;
}

public struct Village
{
    public bool exists;
    public Vector2Int center;
    public float radius;
    public List<Vector2Int> houses;
}

public class WordGen
{
    readonly WorldSettings s;
    readonly Vector2 oE, oM, oWx, oWy, oR, oT, oC, oP;
    readonly Dictionary<Vector2Int, Village> villages = new Dictionary<Vector2Int, Village>();

    public WorldGen(WorldSettings settings)
    {
        s = settings;
        var r = new System.Random(s.seed);
        oE = RandOff(r); oM = RandOff(r); oWx = RandOff(r); oWy = RandOff(r);
        oR = RandOff(r); oT = RandOff(r); oC = RandOff(r); oP = RandOff(r);
    }
    static Vector2 RandOff(System.Random r) => new Vector2(r.Next(10000, 60000), r.Next(10000, 60000));
    
    public static int FloorDiv(int a, int b) => Mathf.FloorToInt(a / (float)b);

    public float H(int x, int y, int salt)
    {
        unchecked
        {
            uint h =(uint)(x * 374761393 + y * 668265263 + salt * 362437 + s.seed * 1274126177);
            h ^= h >> 16; h *= 0x7feb352dU;
            h ^= h >> 15; h *= 0x846ca68bU;
            h ^= h >> 16;
            return (h & 0xFFFFFFu) / 16777216f;
        }
    }
    static float Fbm(float x, float y, float Scale, Vector2 off, int octaves)
    {
        float amp = 1f, freq = 1f, sum = 0f, norm = 0f;
        for (int i = 0; i < octaves; i++)
        {
            sum += Mathf.PerlinNoise(x * Scale * freq + off.x, y * Scale * freq + off.y) * amp;
            norm += amp; amp *= 0.5f; freq *= 2f;
        }
        return sum / norm;
    }
    float Contrast(float v) => Mathf.Clamp01((v - 0.5f) * s.contrast + 0.5f);

    public float Patch(int x, int y) => Mathf.PerlinNoise(x * 0.12f + oP.x, y * 0.12f + oP.y);

    public Cell SampleTerrain(int x, int y)
    {
        float wx = x + (Mathf.PerlinNoise(x * s.warpScale + oWx.x, y * s.warpScale + oWx.y) - 0.5f) * 2f * s.warpStrength;
        float wy = y + (Mathf.PerlinNoise(x * s.warpScale + oWy.x, y * s.warpScale + oWy.y) - 0.5f) * 2f * s.warpStrength;

        var c = new Cell();
        c.elevation = Contrast(Fbm(wx, wy, s.elevetaionScale, oE, 4));
        c.moisture = Contrast(Fbm(x, y, s.moistrureScale, oM, 3));

        c.water = c.elevation < s.waterLevel;
        c.level = c.water ? 0 : (c.elevation < s.plateau1 ? 0 : (c.elevation < s.plateau2 ? 1 : 2));

        if (!c.water && c.level == 0)
        {
            float rn = Fbm(wx, wy, s.riverScale, oR, 2);
            if (Mathf.Abs(rn - 0.5f) < s.riverWidth * (0.5f + c.moisture))
            {
                c.water = true;
            }
            else
            {
                float tn = Fbm(wx, wy, s.trailScale, oT, 2);
                if (Mathf.Abs(tn - 0.5f) < s.trailWidth) c.path = true;
            }
        }
        float clearing = Mathf.PerlinNoise(x * 0.07f + oC.x, y * 0.07f + oC.y);
        float f = Mathf.InverseLerp(s.forestMoisture - 0.08f, s.forestMoisture + 0.10f, c.moisture);
        c.forestDensity = Mathf.SmoothStep(0f, 1f, f) * Mathf.Lerp(0.6f, 1f, clearing);
        return c;
    }
    public Cell Sample(int x, int y)
    {
        var c = SampleTerrain(x, y);
        var v = GetVillage(FloorDiv(x, s.villageRegion), FloorDiv(y, s.villageRegion));
        if (v.exists)
        {
            float d = Vector2.Distance(new Vector2(x, y), v.center);
            if (d < v.radius)
            {
                c.inVillage = true;
                if (d < s.plazaRadius && !c.water && c.level == 0) c.path =  true;
            }
        }
        return c;
    }
    public Village GetVillage(int rx, int ry)
    {
        var key = new Vector2Int(rx, ry);
        Village v;
        if (villages.TryGetValue(key, out v)) return v;

        v = new Village { houses = new List<Vector2Int>() };
        if (H(rx, ry, 11) < s.villageChance)
        {
            int size = s.villageRegion;
            int margin = Mathf.CeilToInt(s.villageRadius) + 2;
            var center = new Vector2Int(
                rx * size + margin + (int)(H(rx, ry, 12) * (size - 2 * margin)),
                ry * size + margin + (int)(H(rx, ry, 13) * (size - 2 * margin)));

            var tc = SampleTerrain(center.x, center.y);
            if (!tc.water && tc.level == 0)
            {
                int n = 3 + (int)(H(rx, ry, 14) * 3f);
                for (int i = 0; i < n; i++)
                {
                    float ang = (i / (float)n + H(rx, ry, 20 + i) * 0.12f) * Mathf.PI * 2f;
                    float dist = s.plazaRadius + 3f + H(rx, ry, 40 + i) * 3f;
                    var hp = new Vector2Int(
                        center.x + Mathf.RoundToInt(Mathf.Cos(ang) * dist),
                        center.y + Mathf.RoundToInt(Mathf.Sin(ang) * dist));
                    var th = SampleTerrain(hp.x, hp.y);
                    if (!th.water && th.level == 0) v.houses.Add(hp);
                } 
                if (v.houses.Count >= 2)
                {
                    v.exists = true;
                    v.center = center;
                    v.radius = s.villageRadius;
                }
            }
        } 
        villages[key] = v;
        return v;
    }

    public Vector3 FindSpawn()
    {
        for (int r = 0; r < 400; r += 2)
           for (int a = 0; a < 16; a++)
            {
                float ang = a / 16f * Mathf.PI * 2f;
                int x = Mathf.RoundToInt(Mathf.Cos(ang) * r);
                int y = Mathf.RoundToInt(Mathf.Sin(ang) * r);
                var c = Sample(x, y);
                if (!c.water && c.level == 0 && !c.path && c.forestDensity < 0.5f)
                    return new Vector3(x + 0.5f, y + 0.5f, 0f);
            }

            return Vector3.zero; 
    }
}

