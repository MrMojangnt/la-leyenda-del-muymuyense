using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.IO;

public class ConvertirSpritesATiles : EditorWindow
{
    private const string CarpetaPadre = "Assets";
    private const string NombreCarpeta = "TilesGenerados";
    private static string RutaCarpeta => $"{CarpetaPadre}/{NombreCarpeta}";
    [MenuItem("Tools/Convertir Sprites a Tiles")]
    private static void Convertir()
    {
        AsegurarCarpetaAssets();

        Object[] seleccionados = Selection.objects;
        int cantidad = 0;

        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (Object objeto in seleccionados)
            {
                Sprite sprite = objeto as Sprite;
                if (sprite == null)
                continue;

                Tile tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = sprite;
                tile.colliderType = Tile.ColliderType.None;

                string nombreLimpio = LimpiarNombreArchivo(sprite.name);
                string ruta = AssetDatabase.GenerateUniqueAssetPath($"{RutaCarpeta}/{nombreLimpio}.asset");

                AssetDatabase.CreateAsset(tile, ruta);
                cantidad++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        Debug.Log($"Se crearon {cantidad} Tiles en '{RutaCarpeta}'.");

    }
    private static void AsegurarCarpetaAssets()
    {
        if  (!AssetDatabase.IsValidFolder(RutaCarpeta))
        {
            AssetDatabase.CreateFolder(CarpetaPadre, NombreCarpeta);
        }
    }
    private static string LimpiarNombreArchivo(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return "TIle";
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            nombre = nombre.Replace(c, '_');
        }
        return nombre.Trim();
    }
}
