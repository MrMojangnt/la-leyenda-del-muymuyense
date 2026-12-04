using UnityEngine;



[CreateAssetMenu(fileName = "EnemieData", menuName = "Scriptable Objects/EnemieData")]
public class EnemieData : ScriptableObject
{
    public Sprite enemieSprite;
    public race raza;
    public int strenght;
    public int speed;
    public int defense;
    public int maxHP;
    public int xp_otorged;
    public float rangoDeteccion;
    public float rangoAtaque;
}