using UnityEngine;
using UnityEngine.Tilemaps;
using NUnit.Framework;


#if UNITY_EDITOR
using UnityEditor;
#endif
public class WorldBootstrap : MonoBehaviour
{
    public WorldSettings settings;
    public Transform player;

    [Tooltip("Agrega Tilemap Collider 2D a Water. Cliff1 y Cliff2. Activalo cuando tus Rule Tiles ya tengan colision configurada.")]
    public bool addColliders = false;

    [ContextMenu("Crear mundo infinito")]
    public void Crear()
    {
        if (settings == null)
        {
            Debug.LogWarning("WorldBootstrp: asigna el asset WorldSettings.");
            return;
        }
        if (player == null)
        {
            Debug.LogWarning("WorldBootstrap: asigna el Player (Personaje).");
            return;
        }
        var gridGO = new GameObject("MundoInfinito");
        gridGO.AddComponent<Grid>();

        string[] names = { "Ground", "Water", "Path", "Cliff1", "Cliff2", "Deco"};
        var maps = new Tilemap[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            var go = new GameObject(names[i]);
            go.transform.SetParent(gridGO.transform, false);
            maps[i] = go.AddComponent<Tilemap>();
            var r = go.AddComponent<TilemapRenderer>();
            r.sortingOrder = 1;

            bool solid = names[i] == "Water" || names[i] == "Cliff1" || names[i] == "Cliff2";
            if (addColliders && solid) go.AddComponent<TilemapCollider2D>();
        }
        var objects = new GameObject("Objects");
         
        var WorldGo = new GameObject("World");
        var cm = WorldGo.AddComponent<ChunkManager>();
        cm.settings = settings;
        cm.target = player;
        cm.groundMap = maps[0];
        cm.waterMap = maps[1];
        cm.pathMap = maps[2];
        cm.cliff1Map = maps[3];
        cm.cliff2Map = maps[4];
        cm.decoMap = maps[5];
        cm.objectsRoot = objects.transform;

        #if UNITY_EDITOR
            Undo.RegisterCreatedObjectUndo(gridGO, "Crear mundo infinito");
            Undo.RegisterCreatedObjectUndo(objects, "Crear mundo infinito");
            Undo.RegisterCreatedObjectUndo(WorldGo, "Crear mundo infinito");
            Selection.activeGameObject = WorldGo;

        #endif
            Debug.Log("Mundo infinito creado, Desactiva tu Grid anterior y dale Play");
    }
}
