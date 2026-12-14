using UnityEngine;

[CreateAssetMenu(fileName = "PocionData", menuName = "Pocion Objects/PocionData")]
public class PocionData : ScriptableObject
{
    public Sprite pocionImagen;
    public string nombrePocion;
    public string descripcionPocion;
    public float tiempoEfecto;
    [Range(1,2)]
    public int Tamano;
    public int Stat; //el numero que se le aumentará
    public TipoEfecto tipoPocion;
    public bool EfectoContinuo; // como cuando se va curando o haciendo daño por tiempo


    public enum TipoEfecto
    {
        Ninguno,
        Veneno,
        Curacion,
        Velocidad,
        Fuerza,
        Ebriedad
    }
}
