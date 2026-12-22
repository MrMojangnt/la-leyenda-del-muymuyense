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
        string dir = Path.GetDirectoryName(prefabPath).Replace('\\', '/');
        string name = Path.GetFileNameWithoutExtension(prefabPath);
        if (name.EndsWith("_Sprite")) return false;

        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            var maps = new List<Tilemap>(root.GetComponentsInChildren<Tilemap>());
            if (maps.Count == 0)
            {
                Debug.LogWarning("Convertir arboles: '" + name + "' no tiene ningun Tilemap. Se omite.");
                return false;
            }
            maps.Sort((a, b) => Order(a).CompareTo(Order(b)));

            bool any = false;
            int minX = 0, minY = 0, maxX = 0, maxY = 0;
            foreach (var m in maps)
            {
                foreach (var pos in m.cellBounds.allPositionsWithin)
                {
                    if (m.GetSprite(pos) == null) continue;
                    if (!any)
                    {
                        minX = maxX = pos.x;
                        minY = maxY = pos.y;
                        any = true;
                    }
                    else
                    {
                        minX = Mathf.Min(minX, pos.x); maxX = Mathf.Max(maxX, pos.x);
                        minY = Mathf.Min(minY, pos.y); maxY = Mathf.Max(maxY, pos.y);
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
                    for (int x = 0; x < w; x++)
                        {
                            int tx = dx + x, ty = dy + y;
                            if (tx < 0 || ty < 0 || tx >= width || ty >= height) continue;
                            Color32 src = px[y * w + x];
                            if (src.a == 0) continue;
                            buf[ty * width + tx] = Over(src, buf[ty * width + tx]);
                        }
                }
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.SetPixels32(buf);
            tex.Apply();
            string pngPath = dir + "/" + name + "_Sprite.png";
            File.WriteAllBytes(pngPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(pngPath, ImportAssetOptions.ForceUpdate);
            var ti = (TextureImporter)AssetImporter.GetAtPath(pngPath);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = PPU;
            ti.filterMode = FilterMode.Point;
            ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            ti.SetTextureSettings(settings);
            ti.SaveAndReimport();

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
            if (sprite == null)
            {
                Debug.LogWarning("Convertir arboles: no se pudo crear el spride de '" + name + "'.");
                return false;
            }
            
            var go = new GameObject(name + "_Sprite");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;
            PrefabUtility.SaveAsPrefabAsset(go, dir + "/" + name + "_Sprite.prefab");
            Object.DestroyImmediate(go);
            return true;
        
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
    static int Order(Tilemap m)
    {
        var r = m.GetComponent<TilemapRenderer>();
        return r != null ? r.sortingOrder : 0;
    }
    static Color32[] ReadSprite(Sprite sp, out int w, out int h)
    {
        Rect r = sp.textureRect;
        w = Mathf.RoundToInt(r.width);
        h = Mathf.RoundToInt(r.height);
        int rx = Mathf.RoundToInt(r.x), ry = Mathf.RoundToInt(r.y);
        var tex = sp.texture;

        if (tex.isReadable)
        {
            try
            {
                var c  = tex.GetPixels(rx, ry, w, h);
                var res = new Color32[c.Length];
                for (int i = 0; i < c.Length; i++) res[i] = (Color32)c[i];
                return res;
            }
            catch { /* formato comprimido: se usa el metodo alternativo */}
        }
        var rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(tex, rt);
        var prev = RenderTexture.active;
        RenderTexture.active = rt;

        var readable = new Texture2D(w, h, TextureFormat.RGBA32, false);
        readable.ReadPixels(new Rect(rx, ry, w, h), 0, 0);
        readable.Apply();

        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        var px = readable.GetPixels32();
        Object.DestroyImmediate(readable);
        return px;
    }
    static Color32 Over(Color32 src, Color32 dst)
    {
        if (src.a == 255 || dst.a == 0) return src;
        float sa = src.a / 255f, da = dst.a / 255f;
        float oa = sa + da * (1f - sa);
        byte r =  (byte)Mathf.Clamp(Mathf.RoundToInt((src.r * sa + dst.r * da * (1f - sa)) / oa), 0, 255);
        byte g = (byte)Mathf.Clamp(Mathf.RoundToInt((src.g * sa + dst.g * da * (1f - sa)) / oa), 0, 255);
        byte b = (byte)Mathf.Clamp(Mathf.RoundToInt((src.b * sa + dst.b * da * (1f - sa)) / oa), 0, 255);
        return new Color32(r, g, b, (byte)Mathf.RoundToInt(oa * 255f));
    }
}
#endif