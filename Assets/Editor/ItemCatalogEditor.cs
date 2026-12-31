using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ItemCatalog))]
public class ItemCatalogEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        ItemCatalog catalog = (ItemCatalog)target;

        EditorGUILayout.Space(8);
        if (GUILayout.Button("Setear Nuevos ItemsData y limpiar caché"))
        {
            string[] guids = AssetDatabase.FindAssets("t:ItemData");
        }
    }
}