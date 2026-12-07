using UnityEngine;

[CreateAssetMenu(fileName = "PocionData", menuName = "Scriptable Objects/PocionData")]
public class PocionData : ScriptableObject
{
    public Sprite pocionImagen;
    public string nombrePocion;
    public float tiempoEfecto;
    public float Stat; //el numero que se le aumentará
    public TipoEfecto tipoPocion;


    public enum TipoEfecto
    {
        Veneno,
        Salud,
        Velocidad,
        Ebriedad
    }
}