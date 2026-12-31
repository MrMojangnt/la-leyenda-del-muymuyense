using UnityEngine;
using System;
using UnityEngine.InputSystem;


public class Characters : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] public int _currentHP;
    [SerializeField] public int _maxHP;
    [Header("Estadísticas")]
    [SerializeField] public int _strenght; //puntos de fuerza, determina cuanto hace de daño a otra criatura sin tener en cuenta la defensa de la criatura
    [SerializeField] public float _speed;
    [SerializeField] public int _defense; //puntos de defensa que representa el porcentaje de daño que bloquea


    //ataque
    [SerializeField] protected int _criticalPoint; //posibilidad de tener un ataque crítico

    //varios
    [Header("Varios")]
    public int nivel = 1;
    [SerializeField] public race _Race;
    [SerializeField] public statusEffect _status; //si está bajo algún efecto

    protected Rigidbody2D rb;

    public WeaponController weaponInUse;





    //Variable solo lectura
    public int MaxHP => _maxHP;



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
                if (jugador == null || enemigo == null) return;
                if (jugador.weaponInUse != null)
                {
                    dano_float = jugador.weaponInUse.Usar(dano_float);
                    dano_float -= enemigo._defense * 0.05f;
                }
                else
                {
                    dano_float = jugador._strenght - (enemigo._defense * 0.05f);
                }
                if (dano_float == 0) dano_float = 5f;
                damage = Convert.ToInt32(dano_float);
                ValidarDanio(damage, enemigo);

                break;
            case damageType.Enemy:

                if (enemigo == null || jugador == null) return;

                if (enemigo.weaponInUse != null)
                {
                    dano_float = enemigo.weaponInUse.Usar(dano_float);
                    dano_float -= jugador._defense * 0.05f;
                }
                else
                {
                    dano_float = enemigo._strenght - (jugador._defense * 0.05f);
                }

                if (dano_float <= 0) dano_float = 5f;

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
        if (damage == 0) return;
        if (victima == null) return;
        if (damage < 1) damage = 5;

        switch (victima)
        {
            case Characters when victima is mainCharacter pj:
                if (damage <= pj._currentHP)
                {
                    pj._currentHP -= damage;
                    if (pj._currentHP <= 0)
                    {
                        Morir(pj);
                        return;
                    }
                    pj.ActivarHurtAnimacion();
                    return;
                }
                else
                {
                    pj._currentHP = 0;
                    Morir(pj);
                    return;
                }
            //la idea es replicar este switch y utilizar los scripts de animaciones y aplicar hurt y death ( pero esta va denntro de characters), cuidado con el update de jugador
            case Characters when victima is Enemies en:
                if (damage <= en._currentHP)
                {
                    en._currentHP -= damage;
                    if (en._currentHP <= 0)
                    {
                        Morir(en);
                        return;
                    }
                    if (en.animatorController != null)
                    {
                        en.animatorController.ActivarHurt();

                    }
                    return;
                }
                else
                {
                    en._currentHP = 0;
                    Morir(en);
                    return;
                }
        }

    }

    public void RecibirDanioPorTemperatura(int cantidad)
    {
        if (cantidad <= 0 || _currentHP <= 0) return;

        ValidarDanio(cantidad, this);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 2);
    }
}