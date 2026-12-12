using UnityEngine;



[CreateAssetMenu(fileName = "EnemieData", menuName = "EnemigosAI/EnemieData")]
public class EnemieData : ScriptableObject
{

    [Header("Datos Generales")]
    public race raza;
    public string Name;
    public int strenght;
    public int speed;
    public int defense;
    public int maxHP;
    public int xp_otorged;
    public float cooldownAtaque;
}