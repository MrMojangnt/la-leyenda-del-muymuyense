using UnityEngine;

public class ItemController : MonoBehaviour
{
    public ItemData itemInfo;

    [Min(1)]
    public int cantidadItem = 1;

    private SpriteRenderer iconoItem;

    private void Awake()
    {
        iconoItem = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        SetearInfoItem();
    }

    private void SetearInfoItem()
    {
        if (itemInfo == null)
        {
            Debug.Log("Caballo no le pusiste el itemData");
            return;
        }

        if(iconoItem != null && itemInfo.iconoItem)
        {
            iconoItem.sprite =itemInfo.iconoItem;
        }

        gameObject.name = $"Item_{itemInfo.nombreItem}";
    }

    public WeaponData ObtenerWeaponData()
    {
        if (itemInfo == null || itemInfo.tipoItem != TipoItem.Arma) return null;

        return itemInfo.weaponData;
    }

    public PocionData ObtenerPocionData()
    {
        if(itemInfo == null || itemInfo.tipoItem != TipoItem.Pocion) return null;

        return itemInfo.pocionData;
    }



}