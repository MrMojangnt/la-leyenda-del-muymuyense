using UnityEngine;
public enum Categoria
{
    Armas,
    Consumibles

}
[CreateAssetMenu(fileName = "ItemsToSell", menuName = "Scriptable Objects/ItemsToSell")]

public class ItemsToSell : ScriptableObject
{
    public ItemData itemData;
    
    [Header("Datos Generales")]
    public string Nombre;
    public Sprite Imagen;
    public int precio;
    [Header("Por categoria")]
    public Categoria categoria;
    [MostrarSi("categoria",Categoria.Consumibles)]
    public int StatCuracion;
    public int Duracion;
    [MostrarSi("categoria",Categoria.Armas)]
    public int StatAtaque;
}

