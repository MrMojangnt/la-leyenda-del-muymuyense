using UnityEngine;

[CreateAssetMenu(fileName = "ItemPociones", menuName = "Pocion Objects/ItemPociones")]

public class ItemPociones : ScriptableObject
{
    public string nombreItem;
}

public enum MaterialItem
{
    Hoja,
}