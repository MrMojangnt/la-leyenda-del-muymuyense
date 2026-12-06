using UnityEngine;
using System;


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

    public WeaponController weaponInUse;

    
    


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
    public virtual void Morir(Characters Cadaver)
    {
        //no tocar
    }


    //recibir daño
    public void RecibirDano(
        Characters jugador, 
        damageType tipoDanio, 
        int daño = 0, Characters enemigo = null) //parametros opcionales
    {
        
        float dano_float = 0;
        int damage = 0;
        
        switch (tipoDanio)
        {
            case damageType.PlayertoEnemy:
                if(jugador == null || enemigo == null) return;
                if(weaponInUse!= null)
                {
                    weaponInUse.Usar(dano_float);
                    dano_float = dano_float - enemigo._defense * 0.05f;
                }
                else
                {
                    dano_float= jugador._strenght - (enemigo._defense * 0.05f);
                }
                if(dano_float == 0) dano_float = 5f;
                damage = Convert.ToInt32(dano_float);
                ValidarDanio(damage, enemigo);

                break;
            case damageType.Enemy:

                if(enemigo == null || jugador == null) return;

                if(weaponInUse != null)
                {
                    weaponInUse.Usar(dano_float);
                    dano_float = dano_float - enemigo._defense * 0.05f;
                }
                else
                {
                    dano_float = enemigo._strenght - (jugador._defense * 0.05f);
                }
                
                if(dano_float == 0) dano_float = 5f;
                damage = Convert.ToInt32(dano_float);
                ValidarDanio(damage, jugador);
                break;

            case damageType.Lava:
                damage = daño;
                ValidarDanio(damage, jugador);
                break;

        }

    }
    
    void ValidarDanio(int damage, Characters victima)
    {
        if(damage == 0) return;
        if(victima == null) return;
        if (damage<1) damage = 5;

        if(damage<= victima._currentHP)
        {
            victima._currentHP -= damage;
            if(victima._currentHP <= 0) Morir(victima);
        }
        else
        {
            victima._currentHP = 0;
            Morir(victima);
        }
    }

        void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 2);
    }
}
