using UnityEngine;



[CreateAssetMenu(fileName = "EnemieData", menuName = "Attack Objects/EnemieData")]
public class EnemieData : ScriptableObject
{

    [Header("Datos Generales")]
    public race raza;
    public WeaponData arma;
    public int strenght;
    public int speed;
    public int defense;
    public int maxHP;
    public int xp_otorged;
    public float rangoDeteccion;
    public float rangoAtaque;
    public float cooldownAtaque;
}