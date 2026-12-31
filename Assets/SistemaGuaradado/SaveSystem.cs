using UnityEngine;
using System.IO;
using System.Collections.Generic;

[System.Serializable]
public class SaveEntry
{
    public string id;
    public string json;
}

[System.Serializable]
public class SaveData
{
    public int version = 2;
    public int seed;
    public bool hasPlayerPos;
    public float playerX, playerY;
    public float playTime;
    public string savedAt;

    public List<Vector2Int> removed = new List<Vector2Int>();
    public List<string> flags = new List<string>();
    public List<SaveEntry> entries = new List<SaveEntry>();
}

public static class SaveSystem
{
    public static SaveData Current;
    public static int Slot = 1;

    static string PathFor(int slot) => Path.Combine(Application.persistentDataPath, "save_slot" + slot + ".json");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetsStatics()
    {
        Current = null;
        Slot = 1;
        WorldChanges.Clear();
        GameFlags.Clear();
    }
    public static bool HasSave() => HasSave(Slot);

    public static bool HasSave(int slot) => File.Exists(PathFor(slot)) || File.Exists(PathFor(slot) + ".bak");

    public static SaveData Peek(int slot) => ReadFile(PathFor(slot)) ?? ReadFile(PathFor(slot) + ".bak");
    public static SaveData Load() => Load(Slot);
    public static SaveData Load(int slot)
    {
        Slot = slot;
        var d = Peek(slot);
        if (d != null)
        {
            Current = d;
            WorldChanges.Load(d.removed);
            GameFlags.Load(d.flags);
        }
        return d;
    }
    static SaveData ReadFile(string path)
    {
        try
        {
            if (!File.Exists(path)) return null;
            return JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("SaveSystem: no se pudo leer" + path + " -> " + e.Message);
            return null;
        }
    }

    public static void Save(SaveData d)
    {
        try
        {
            string path = PathFor(Slot);
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, JsonUtility.ToJson(d, true));
            if (File.Exists(path)) File.Copy(path, path + ".bak", true);
            File.Copy(tmp, path, true);
            File.Delete(tmp);
        }
        catch (System.Exception e)
        {
            Debug.LogError("SaveSystem: no se pudo guardar ->" + e.Message);
        }
    }
    public static SaveData Begin(int defaultSeed, bool randomSeedOnNewGame)
    {
        if (Current == null) Load(Slot);
        if ( Current == null)
        {
            Current = new SaveData { seed = randomSeedOnNewGame ? Random.Range(1, int.MaxValue) : defaultSeed };
            WorldChanges.Clear();
            GameFlags.Clear();
        }
        return  Current;
    }
    public static SaveData NewGame(int slot = 1, int seed = 0)
    {
        Slot = slot;
        Current = new SaveData { seed = seed != 0 ? seed : Random.Range(1, int.MaxValue) };
        WorldChanges.Clear();
        GameFlags.Clear();
        Save(Current);
        return Current;
    }
    public static void Delete (int slot)
    {
        try
        {
            string path = PathFor(slot);
            if (File.Exists(path)) File.Delete(path);
            if (File.Exists(path + ".bak")) File.Delete(path + ".bak");
        }
        catch (System.Exception e) { Debug.LogWarning("SaveSystem: " + e.Message); }

        if (slot == Slot)
        {
            Current = null;
            WorldChanges.Clear();
            GameFlags.Clear();
        }
    }
}

    public static class InventoryChanges
    {
        
    }   

    public static class WorldChanges
    {
        static readonly HashSet<Vector2Int> removed = new HashSet<Vector2Int>();
        public static bool IsRemoved(int x, int y) => removed.Contains(new Vector2Int(x, y));
        public static void Remove(int x, int y) => removed.Add(new Vector2Int(x, y));

        public static void Remove(Vector3 worldPos) => Remove(Mathf.FloorToInt(worldPos.x), Mathf.FloorToInt(worldPos.y));
        public static List<Vector2Int> ToList() => new List<Vector2Int>(removed);
        public static void Load(List<Vector2Int> list)
        {
            removed.Clear();
            if (list != null) foreach (var c in list) removed.Add(c);
        }
        public static void Clear() => removed.Clear();
    }
    public static class GameFlags
    {
        static readonly HashSet<string> flags = new HashSet<string>();

        public static bool Has(string flag) => flags.Contains(flag);
        public static void Set(string flag) => flags.Add(flag);
        public static void Unset(string flag) => flags.Remove(flag);

        public static List<string> ToList() => new List<string>(flags);

        public static void Load(List<string> list)
        {
            flags.Clear();
            if (list != null) foreach (var f in list) flags.Add(f);
        }
        public static void Clear() => flags.Clear();
    }

