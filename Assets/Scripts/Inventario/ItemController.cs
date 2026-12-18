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

    
    
}