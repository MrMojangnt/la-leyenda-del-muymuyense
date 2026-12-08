using UnityEngine;

[CreateAssetMenu(fileName = "PocionData", menuName = "Scriptable Objects/PocionData")]
public class PocionData : ScriptableObject
{
    public Sprite pocionImagen;
    public string nombrePocion;
    public float tiempoEfecto;
    [Range(1,2)]
    public int Tamano;
    public int Stat; //el numero que se le aumentará
    public TipoEfecto tipoPocion;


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