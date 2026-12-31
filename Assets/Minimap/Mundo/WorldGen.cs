using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public enum Bioma
{
    Pradera,
    Bosque,
    Montana,
    Nieve,
    Playa
}

public struct Cell
{
    public float elevation, moisture, temperature, forestDensity;
    public int level;
    public bool water, path, nearPath, inVillage, frozen;
    public Bioma biome;
}

public struct Village
{
    public bool exists;
    public Vector2Int center;
    public float radius;
    public List<Vector2Int> houses;
}

public class WorldGen
{
    readonly WorldSettings s;
    readonly Vector2 oE, oM, oWx, oWy, oR, oT, oC, oP, oTm, oG, oTi, oD;
    readonly Dictionary<Vector2Int, Village> villages = new Dictionary<Vector2Int, Village>();
    readonly Dictionary<Vector2Int, bool> waterCache = new Dictionary<Vector2Int, bool>();
    const int MaxWaterCache = 200000;

    public WorldGen(WorldSettings settings)
    {
        s = settings;
        var r = new System.Random(s.seed);
        oE = RandOff(r); oM = RandOff(r); oWx = RandOff(r); oWy = RandOff(r);
        oR = RandOff(r); oT = RandOff(r); oC = RandOff(r); oP = RandOff(r);
        oTm = RandOff(r);
        oG = RandOff(r); oTi = RandOff(r); oD = RandOff(r);
    }
    static Vector2 RandOff(System.Random r) => new Vector2(r.Next(100, 1000), r.Next(100, 1000));
    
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
    static float Stretch(float v) => Mathf.Clamp01((v - 0.5f) * 2.2f + 0.5f);
    public float Grove(int x, int y) => Stretch(Fbm(x, y, s.groveScale, oG, 2));
    public float Tone(int x, int y) => Stretch(Fbm(x, y, s.tintScale, oTi, 2));
    public float Dirt(int x, int y) => Stretch(Fbm(x, y, 0.05f, oD, 3));

    void Warp(int x, int y, out float wx, out float wy)
    {
        wx = x + (Mathf.PerlinNoise(x * s.warpScale + oWx.x, y * s.warpScale + oWx. y) - 0.5f) * 2f * s.warpStrength;
        wy = y + (Mathf.PerlinNoise(x * s.warpScale + oWy.x, y * s.warpScale + oWy.y) - 0.5f) * 2f * s.warpStrength; 
    } 

    bool RawWater(int x, int y)
    {
        var key = new Vector2Int(x, y);
        if (waterCache.TryGetValue(key, out bool water)) return water;

        Warp(x, y, out float wx, out float wy);
        float elevation = Contrast(Fbm(wx, wy, s.elevationScale, oE, 4));
        water = elevation < s.waterLevel;

        if (!water && elevation < s.plateau1)
        {
            float moisture = Contrast(Fbm(x, y, s.moistureScale, oM, 3));
            float rn = Fbm(wx, wy, s.riverScale, oR, 2);
            water = Mathf.Abs(rn - 0.5f) < s.riverWidth * (0.5f + moisture);
        }
        if (waterCache.Count >= MaxWaterCache) waterCache.Clear();
        waterCache[key] = water;
        return water;
    }
    bool IsWater(int x, int y)
    {
        if (!RawWater(x, y)) return false;
        for (int ox = -1; ox <= 0; ox++)
        {
            for (int oy = -1; oy <= 0; oy++)
            {
                if (RawWater(x + ox, y + oy) && RawWater(x + ox + 1, y + oy) &&
                    RawWater(x + ox, y + oy + 1) && RawWater(x + ox + 1, y + oy + 1))
                    return true;
            }
        }
        return false;
    }


    public Cell SampleTerrain(int x, int y)
    {
        Warp(x, y, out float wx, out float wy);

        var c = new Cell();
        c.elevation = Contrast(Fbm(wx, wy, s.elevationScale, oE, 4));
        c.moisture = Contrast(Fbm(x, y, s.moistureScale, oM, 3));

        float tn = Contrast(Fbm(x, y, s.temperatureScale, oTm, 3));
        c.temperature = Mathf.Clamp01(
            tn * (1f - s.coolingByElevation) +
            (1f - c.elevation) * s.coolingByElevation +
            s.temperatureOffset);

        c.water = IsWater(x, y);
        c.level = c.water ? 0 : (c.elevation < s.plateau1 ? 0 : (c.elevation < s.plateau2 ? 1 : 2));

        if (!c.water && c.level == 0)
        {
            {
                float tr = Fbm(wx, wy, s.trailScale, oT, 2);
                float dtr = Mathf.Abs(tr - 0.5f);
                if(dtr < s.trailWidth) c.path = true;
                else if (dtr < s.trailWidth * s.trailClearance) c.nearPath = true;
            }
        }
        float clearing = Mathf.PerlinNoise(x * 0.07f + oC.x, y * 0.07f + oC.y);
        float ew = s.forestEdgeWidth;
        float f = Mathf.InverseLerp(s.forestMoisture - ew * 0.45f, s.forestMoisture + ew * 0.55f, c.moisture);
        c.forestDensity = Mathf.SmoothStep(0f, 1f, f) * Mathf.Lerp(0.6f, 1f, clearing);

        c.frozen = c.water && c.temperature < s.snowTemperature;
        c.biome = Classify(c);
        if (c.biome == Bioma.Nieve && !s.trailsInSnow)
        {
            c.path = false;
            c.nearPath = false;
        }
        return c;
    }

    Bioma Classify(Cell c)
    {
        if (c.water) return Bioma.Pradera;
        if (c.temperature < s.snowTemperature) return Bioma.Nieve;
        if (c.level >= 1) return Bioma.Montana;
        if (s.useBeaches && c.elevation < s.waterLevel + s.beachWidth) return Bioma.Playa;
        if (c.forestDensity > 0.5f) return Bioma.Bosque;
        return Bioma.Pradera;
    }

    static bool Habitable(Cell c)
    {
        return !c.water && c.level == 0 && (c.biome == Bioma.Pradera || c.biome == Bioma.Bosque);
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
            if (Habitable(tc))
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
                    if (Habitable(th)) v.houses.Add(hp);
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

