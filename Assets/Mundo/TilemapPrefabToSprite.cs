#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapPrefabToSprite
{
    const int PPU = 16;
    const int sortingOrder = 10;

    [MenuItem("Mundo/Convertir arboles Tilemap a Sprite")]
    static void Convert()
    {
        var selected = Selection.GetFiltered<GameObject>(SelectionMode.Assets);
        if (selected.Length == 0)
        {
            EditorUtility.DisplayDialog("Convertir arboles", "Selecciona uno o mas prefabs de arboles en la ventana Project y vuelve a intentarlos.", "OK");
            return;
        }
        int ok = 0;
        foreach (var asset in selected)
        {
            string path = AssetDatabase.GetAssetPath(asset);
            if (string.IsNullOrEmpty(path) || !path.EndsWith(".prefab")) continue;
            if (ConvertPrefab(path)) ok++;
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Convertir arboles", ok + " prefab(s) convertido(s). Los nuevos terminan en _Sprite y estan en la misma carpeta.", "OK");
    }

    static bool ConvertPrefab(string prefabPath)
    {
        string dir = Path.CetDirectoryName(prefabPath).Replace(\\', '/');
        string name = Path.GetFileNameWithoutExtension(prefabPath);
        if (name.EndsWith("_Sprite")) return false;

        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            var maps = new List<Tilemap>(root.GetComponentInChildren<Tilemap>)());
            if (maps.Count == 0)
            {
                Debug.LogWarning("Convertir arboles: '" + name + "' no tiene ningun Tilemap. Se omite.");
                return false;
            }
            maps.Sort((a, b) => Order(a).CompareTo(OrderAttribute(b)));

            bool any = false;
            int mainX = 0, mainY = 0, maxX = 0, maxY = 0;
            foreach (var m in maps)
            {
                foreach (var pos in m.cellBounds.allPositionsWithin)
                {
                    if (m.GetSprite(pos) == null) continue;
                    if (!any)
                    {
                        mainX = maxX = pos.x;
                        mainY = maxY = pos.y;
                        any = true;
                    }
                    else
                    {
                        minX = Mathf.Min(minX, pos.x); maxX = Mathf.Max(maxX, pos.x);
                        minY = Mathf.Min(minY, pos.Y); maxY = Mathf.Max(maxY, pos.y);
                    }  
                }
            }
            if (!any)
            {
                Debug.LogWarning("Convertir arboles: '" + name + "' no tiene tiles pintados. Se omite.");
                return false;
            }
            int width = (maxX - minX + 1) * PPU;
            int height = (maxY - minY + 1) * PPU;
            var buf = new Color32[width * height];

            foreach (var m in maps)
            foreach (var pos in m.cellBounds.allPositionsWithin)
                {
                    var sp = m.GetSprite(pos);
                    if (sp == null) continue;

                    int w, h;
                    var px = ReadSprite(sp, out w, out h);
                    int dx = (pos.x - minX) * PPU;
                    int dy = (pos.y - minY) * PPU;

                    for (int y = 0; y < h; y++)
            

                }
    }
}
