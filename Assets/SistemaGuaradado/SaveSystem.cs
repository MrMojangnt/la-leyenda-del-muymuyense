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

    public static SaveData Peek(int slot) => ReadFiel(PathFor(slot)) ?? ReadFile(PathFor(slot) + ".bak");


}
