using TMPro;
using UnityEngine;
using System;
using Unity.GraphToolkit.Editor;

public class Characters : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] protected int _currentHP; 
    [SerializeField] protected int _maxHP; 
    [Header("Estadísticas")]
    [SerializeField] public int _strenght; //puntos de fuerza, determina cuanto hace de daño a otra criatura sin tener en cuenta la defensa de la criatura
    [SerializeField] public int _speed; 
    [SerializeField] protected int _defense; //puntos de defensa que representa el porcentaje de daño que bloquea
    
    //armas a distancia
    [Header("Para armas")]
    [SerializeField] protected int _precision; 

    //ataque
    [SerializeField] protected int _criticalPoint; //posibilidad de tener un ataque crítico

    //varios
    [Header("Varios")]
    [SerializeField] protected int _XP;
    [SerializeField] protected race _Race;
    [SerializeField] protected healthState _HealthState; 

    protected Rigidbody2D rb;

    public WeaponController weaponC;

    
    


    //Variable solo lectura
    public int Strenght => _strenght;
    public int Defense => _defense;
    public int MaxHP => _maxHP;
    public int CurrentHP => _currentHP;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    //metodo para morir
    public virtual void Morir(string Tag)
    {
        //no tocar
    }


    //recibir daño
    public void RecibirDano(
        string Tag, 
        damageType tipoDanio, 
        int daño = 0, Characters attacker = null) //parametros opcionales
    {
        
        float dano_float;
        int damage = 0;
        
        switch (tipoDanio)
        {
            case damageType.PlayertoEnemy:
            case damageType.Enemy:

                if(attacker == null || attacker == this) return;

                dano_float = attacker._strenght - (_defense * 0.05f);
                damage = Convert.ToInt32(dano_float);
                break;

            case damageType.Lava:
                damage = daño;
                break;

        }

        
        //validaciones
        if (damage < 1) damage = 5;

        if(damage <= _currentHP)
        {
            _currentHP -= damage;
            if(_currentHP == 0)Morir(Tag);
        }
        else
        {
            _currentHP = 0;
            Morir(Tag);

        }

    }
    
}
