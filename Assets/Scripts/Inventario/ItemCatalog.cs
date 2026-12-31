using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemCatalog", menuName = "Inventario/ItemCatalog")]
public class ItemCatalog : ScriptableObject
{
    public List<ItemData> itemsOnInventory = new List<ItemData>();
    private Dictionary<string, ItemData> itemByID;

    public ItemData Get(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;

        if (itemByID == null)
        {
            itemByID = new Dictionary<string, ItemData>();
            foreach (var i in itemsOnInventory)
            {
                if (i != null && !string.IsNullOrEmpty(i.itemID) && !itemByID.ContainsKey(i.itemID))
                {
                    itemByID[i.itemID] = i;
                }
            }

        }

        ItemData found;
        if (itemByID.TryGetValue(id, out found))
        {
            return found;
        }

        return null;
    }

    public void InvalidateCache()
    {
        itemByID = null;
    }
}