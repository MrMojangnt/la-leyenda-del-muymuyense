using Unity.VisualScripting;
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

        if (iconoItem != null && itemInfo.iconoItem)
        {
            iconoItem.sprite = itemInfo.iconoItem;
        }

        gameObject.name = $"Item_{itemInfo.nombreItem}";
    }

    public bool SePuedeRecoger(GameObject jugador)
    {
        if (itemInfo == null) return false;
        if (itemInfo == null) return false;

        Inventario inventarioScript = null;
        Transform transformActual = jugador.transform;

        while (transformActual != null && inventarioScript == null)
        {
            inventarioScript = transformActual.GetComponentInParent<Inventario>();
            transformActual = transformActual.parent;
        }

        if (inventarioScript == null)
        {
            foreach (Transform children in jugador.GetComponentInChildren<Transform>())
            {
                inventarioScript = children.GetComponent<Inventario>();
                if (inventarioScript != null) break;
            }
        }

        if(inventarioScript == null) return false;

        return inventarioScript.AgregarItem(itemInfo, cantidadItem);
    }

    public WeaponData ObtenerWeaponData()
    {
        if (itemInfo == null || itemInfo.tipoItem != TipoItem.Arma) return null;

        return itemInfo.weaponData;
    }

    public PocionData ObtenerPocionData()
    {
        if (itemInfo == null || itemInfo.tipoItem != TipoItem.Pocion) return null;

        return itemInfo.pocionData;
    }



}