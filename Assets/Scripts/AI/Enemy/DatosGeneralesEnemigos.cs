using UnityEngine;

public class DatosGeneralesEnemigos : MonoBehaviour
{
    public EnemieData Enemigos;
    public Enemies enemigoScript;
    public bool PuedePatrullar;
    public int vida;
    public int strenght;
    public int defense;
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        enemigoScript = GetComponent<Enemies>();
        vida = Enemigos.maxHP;
        strenght = Enemigos.strenght;
        defense = Enemigos.defense;
    }

    // Update is called once per frame
    void Update()
    {
        if (enemigoScript != null)
        {
            vida = enemigoScript._currentHP;
            speed = enemigoScript._speed;
        } 
    }
}
