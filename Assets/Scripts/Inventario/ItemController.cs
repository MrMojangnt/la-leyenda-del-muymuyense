using UnityEngine;


public class ItemController : MonoBehaviour
{
    [Header("ItemInfo")]
    public ItemData itemInfo;
    public string nombreItemActual;
    public Sprite iconoItemActual;
    public TipoItem tipoItem;
    public int cantidadMaximaStackeable;

    public int cantidadItem;
    
    private void Start()
    {
        if (itemInfo == null) return;
    }

    private void SetearInfoItem()
    {
        if (itemInfo != null)
        {
            nombreItemActual = itemInfo.nombreItem;
            iconoItemActual = itemInfo.iconoItem;
            cantidadMaximaStackeable = itemInfo.cantidadMaximaStackeable;



        }
        else
        {
            nombreItemActual = "Item Desconocido";
            iconoItemActual = null;
            cantidadMaximaStackeable = 0;
            
            cantidadItem = 0;
        }
    }

    private void SetearTipoItem()
    {
        tipoItem = itemInfo.tipoItem;

        switch (tipoItem)
        {
            case TipoItem.Arma:
                //en teoria deberia de activarse algo para permitir poner la weaponData
                break;
            case TipoItem.Pocion:
                break;    
        }
    }
    
}