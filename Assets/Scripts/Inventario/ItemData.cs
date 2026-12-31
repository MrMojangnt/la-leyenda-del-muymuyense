using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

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
    public string itemID;
    public TipoItem tipoItem;
    public string nombreItem;
    public Sprite iconoItem;
    public string infoItem;
    public int cantidadMaximaStackeable;
    public GameObject prefabItem;

    public WeaponData weaponData;
    public PocionData pocionData;

#if UNITY_EDITOR
    private void Oalidate()
    {
        if (!Application.isPlaying && string.IsNullOrEmpty(itemID))
        {
            itemID = System.Guid.NewGuid().ToString("N");
            EditorUtility.SetDirty(this);
        }
    }
#endif
}
