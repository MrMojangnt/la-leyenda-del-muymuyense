using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public Transform player;

    [Tooltip("Guarda automaticamente cada X segundos. 0 = desactivado")]
    public float autosaveSeconds = 60f;

    float timer;

    IEnumerator Start()
    {
        yield return null;
        SaveSystem.Begin(defaultSeed: 12345, randomSeedOnNewGame: true);
        RestoreAll();
    }
    void Update()
    {
        if (SaveSystem.Current != null) SaveSystem.Current.playTime += Time.deltaTime;
        if (autosaveSeconds <= 0f) return;
        timer += Time.unscaledDeltaTime;
        if (timer >= autosaveSeconds)
        {
            timer = 0f;
            Guardar();
        }
    }
    static SaveableBehaviour[] FindSaveables()
    {
        return FindObjectsByType<SaveableBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    void RestoreAll()
    {
        var d = SaveSystem.Current;
        if (d == null) return;

        var map = new Dictionary<string, string>();
        foreach (var e in d.entries) map[e.id] = e.json;

        foreach (var s in FindSaveables())
        {
            string json;
            if (!string.IsNullOrEmpty(s.SaveId) && map.TryGetValue(s.SaveId, out json)) s.Restore(json);
        }

        if (d.hasPlayerPos && player != null)
        {
            if (player.TryGetComponent(out Rigidbody2D rb))
            {
                rb.position = new Vector2(d.playerX, d.playerY);
                rb.linearVelocity = Vector2.zero;
            }
            else
            {
                player.position = new Vector2(d.playerX, d.playerY);
            }
        }
    }
    
    [ContextMenu("Guardar ahora")]
    public void Guardar()
    {
        var d = SaveSystem.Current;
        if (d == null) return;

        if (player != null)
        {
            d.playerX = player.position.x;
            d.playerY = player.position.y;
            d.hasPlayerPos = true;
        }

        d.removed = WorldChanges.ToList();
        d.flags = GameFlags.ToList();
        d.savedAt = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        d.entries.Clear();
        var ids = new HashSet<string>();
        foreach (var s in FindSaveables())
        {
            if (string.IsNullOrEmpty(s.SaveId)) continue;
            if (!ids.Add(s.SaveId))
            {
                Debug.LogWarning("SaveManager: ID repetido en '" + s.name + "' Usa Regenerar Save Id en ese componente.");
                continue;
            }
            d.entries.Add(new SaveEntry { id = s.SaveId, json = s.Capture() });
        }
        SaveSystem.Save(d);
    }

    public void Recargar()
    {
        if (SaveSystem.Load() == null) return;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    [ContextMenu("Borrar partida del slot actual")]
    public void Borrar()
    {
        SaveSystem.Delete(SaveSystem.Slot);
        Debug.Log("Partida borrada. En la proxima ejecucion se creara un mundo nuevo.");
    }
    void OnApplicationPause(bool paused)
    {
        if (paused) Guardar();
    }

    void OnApplicationQuit()
    {
        Guardar();
    }
}
