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
    [Range(0,5)]
    public int potencia;
    public int durabilidad;
    public float alcance;
    public float cooldownAtaque;
    public _tipoAlcance tipoAlcance;  
    [Range(0,10)]
    public float peso;
    public GameObject proyectilPrefab;
}