using UnityEngine;



[CreateAssetMenu(fileName = "EnemieData", menuName = "Attack Objects/EnemieData")]
public class EnemieData : ScriptableObject
{
    [Header("Animaciones")]
    public Sprite enemieSprite;
    public Texture2D idle;
    public Texture2D walk;
    public Texture2D run;
    public Texture2D attack;
    public Texture2D hurt;
    public Texture2D death;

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