using UnityEngine;


public enum _tipoAlcance
{
    puno, 
    CuerpoACuerpo,
    ADistancia,
}

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]

public class WeaponData: ScriptableObject
{
    public Sprite weaponImage;
    public string nombre;
    public int damage;
    public int durabilidad;
    public int alcance;
    public _tipoAlcance tipoAlcance;  
    [Range(0,10)]
    public int peso;
}