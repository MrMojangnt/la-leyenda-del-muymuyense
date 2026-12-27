#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class AutoEdgeTileBuilder
{
    [MenuItem("Mundo/Crear tile de bordes automatico (desde tileset)")]
    static void Build()
    {
        var seen = new HashSet<Sprite>();
        var sprites = new List<Sprite>();
        foreach (var o in Selection.objects)
        {
            var sp = o as Sprite;
            if (sp != null)
            {
                if (seen.Add(sp)) sprites.Add(sp);
                continue;
            }
            var tex = o as Texture2D;
            if (tex != null)
            {
                string p  = AssetDatabase.GetAssetPath(tex);
                foreach (var a in AssetDatabase.LoadAllAssetsAtPath(p))
                {   
                    var s2 = a as Sprite;
                     if (s2  != null && seen.Add(s2)) sprites.Add(s2);   
                }
            }
        }
        if (sprites.Count < 4)
        {
            EditorUtility.DisplayDialog("Tile de bordes",
            "Selecciona la imagen de tu tileset en Project (debe estar cortada en sprites: Sprite Mode = Multiple y Slice).",
            "OK");
            return;
        }

        var texture = sprites[0].texture;
        sprites.RemoveAll (s => s.texture != texture);

        int cw = Mathf.Max(1, Mathf.RoundToInt(sprites[0].rect.width));
        int ch = Mathf.Max(1, Mathf.RoundToInt(sprites[0].rect.height));

        var cells = new Dictionary<Vector2Int, Sprite>();
        int minC = int.MaxValue, maxC = int.MinValue, minR = int.MaxValue, maxR = int.MinValue;
        foreach (var s in sprites)
        {
            int c = Mathf.RoundToInt(s.rect.x / cw);
            int r = Mathf.RoundToInt(s.rect.y / ch);
            cells[new Vector2Int(c, r)] = s;
            minC = Mathf.Min(minC, c); maxC = Mathf.Max(maxC, c);
            minR = Mathf.Min(minR, r); maxR = Mathf.Max(maxR, r);
        }
        if (maxC - minC < 2 || maxR - minR < 2)
        {
            EditorUtility.DisplayDialog("Tile de bordes",
            "No encontre un recuadro de al menos 3x3 tiles. Si la imagen tiene mas cosas, selecciona solo los sprites del recuadro.",
            "OK");
            return;
        }
        Sprite At(int c, int r)
        {
            Sprite s;
            return cells.TryGetValue(new Vector2Int(c, r), out s) ? s : null;
        }
        Sprite MidOfRow(int r)
        {
            var list = cells.Where(kv => kv.Key.y == r && kv.Key.x > minC && kv.Key.x < maxC)
                            .OrderBy(kv => kv.Key.x).Select(kv => kv.Value).ToList();
            return list.Count > 0 ? list[list.Count / 2] : null;
        }
        Sprite MidOfCol(int c)
        {
            var list = cells.Where(kv => kv.Key.x == c && kv.Key.y > minR && kv.Key.y < maxR)
            .OrderBy(kv => kv.Key.y).Select(kv => kv.Value).ToList();
            return list.Count > 0 ? list[list.Count / 2] : null;
        }

        var tile = ScriptableObject.CreateInstance<AutoEdgeTile>();
        tile.topLeft = At(minC, maxR);
        tile.topRight = At(maxC, maxR);
        tile.bottomLeft = At(minC, minR);
        tile.bottomRight = At(maxC, minR);
        tile.top = MidOfRow(maxR);
        tile.bottom = MidOfRow(minR);
        tile.left = MidOfCol(minC);
        tile.right = MidOfCol(maxC);
        tile.center = MidOfRow(maxR - 1);
        if (tile.center == null) tile.center = tile.top;

        string dir = Path.GetDirectoryName(AssetDatabase.GetAssetPath(texture)).Replace('\\', '/');
        string path = dir + "/" + texture.name + "_AutoEdge.asset";
        if (AssetDatabase.LoadAssetAtPath<AutoEdgeTile>(path) != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(tile, path);
        EditorUtility.SetDirty(tile);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = tile;
        EditorGUIUtility.PingObject(tile);

        var missing = new List<string>();
        if (tile.topLeft == null) missing.Add("esquina arriba-izquierda");
        if (tile.topRight == null) missing.Add("esquina arriba-derecha");
        if (tile.bottomLeft == null) missing.Add("esquina abajo-izquierda");
        if (tile.bottomRight == null) missing.Add("esquina abajo-derecha");
        if (tile.top == null) missing.Add("borde de arriba");
        if (tile.bottom == null) missing.Add("borde de abajo");
        if (tile.left == null) missing.Add("borde izquierdo");
        if (tile.right == null) missing.Add("borde derecho");
        if (tile.center == null) missing.Add("centro");

        string msg = "Tile creado:\n" + path + "\n\nRecuadro detectado: " + (maxC - minC + 1) + " columnas x " +  (maxR - minR + 1) + " filas. ";
        if (missing.Count > 0)
        msg += "\n\nNo encontre: " + string.Join(", ", missing) + ".\nPuedes arrastrar esos sprites a mano en el Inspector.";
        else 
        msg += "\n\nLas 9 casillas se rellenaron.";
        msg += "\n\nAhora arrastra este tile al campo 'Cliff Tile' de MyWorld.";

        EditorUtility.DisplayDialog("Tile de bordes", msg, "OK");
    }
}
#endif