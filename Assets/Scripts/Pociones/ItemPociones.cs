using UnityEngine;

[CreateAssetMenu(fileName = "ItemPociones", menuName = "Pocion Objects/ItemPociones")]

public class ItemPociones : ScriptableObject
{
    public Sprite ItemImagen;
    public string nombreItem;
    public MaterialItem Material;
}

public enum MaterialItem
{
    Hoja,
    Hongo
}