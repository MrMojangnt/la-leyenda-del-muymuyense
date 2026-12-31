using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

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
            string[] guidsAssets = AssetDatabase.FindAssets("t:ItemData");
            catalog.itemsOnInventory.Clear();

            HashSet<string> idsGuardados = new HashSet<string>();

            foreach (string i in guidsAssets)
            {
                string path = AssetDatabase.GUIDToAssetPath(i);
                ItemData itemAsset = AssetDatabase.LoadAssetAtPath<ItemData>(path);
                if (itemAsset = null) continue;

                catalog.itemsOnInventory.Add(itemAsset);

                if (string.IsNullOrEmpty(itemAsset.itemID))
                {
                    Debug.LogWarning($"ItemData sin itemID: {itemAsset.name}", itemAsset);
                }
                else if (!idsGuardados.Add(itemAsset.itemID))
                {
                    Debug.LogWarning($"iteID duplicado '{itemAsset.itemID}' en {itemAsset.name}", itemAsset);
                }

                catalog.InvalidateCache();
                EditorUtility.SetDirty(catalog);
                AssetDatabase.SaveAssets();
            }
        }
    }
}