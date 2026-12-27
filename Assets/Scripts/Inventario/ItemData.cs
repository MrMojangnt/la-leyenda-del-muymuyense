using UnityEngine;

public enum TipoItem
{
    Arma,
    Pocion,
    Comida,
    Armadura,
    Plantas,
    Stackeable,
};

[CreateAssetMenu(fileName = "ItemData", menuName = "Inventario/ItemData")]
public class ItemData : ScriptableObject
{
    public TipoItem tipoItem;
    public string nombreItem;
    public Sprite iconoItem;
    public int cantidadMaximaStackeable;
    public GameObject prefabItem;

    public WeaponData weaponData;
    public PocionData pocionData;
}
