using TMPro;
using UnityEngine;
using UnityEngine.Assemblies;
using System;

public class Characters : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] protected int _currentHP; 
    [SerializeField] protected int _maxHP; 
    [Header("Estadísticas")]
    [SerializeField] public int _strenght; //puntos de fuerza, determina cuanto hace de daño a otra criatura sin tener en cuenta la defensa de la criatura
    [SerializeField] protected int _speed; 
    [SerializeField] protected int _resistance; 
    [SerializeField] protected int _defense; //puntos de defensa que representa el porcentaje de daño que bloquea
    
    //armas a distancia
    [Header("Para armas")]
    [SerializeField] protected int _precision; 

    //ataque
    [SerializeField] protected int _criticalPoint; //posibilidad de tener un ataque crítico

    //varios
    [Header("Varios")]
    [SerializeField] protected int _XP;
    [SerializeField] protected _race _Race;
    [SerializeField] protected _healthState _HealthState; 

    //lifebar
    [Header("LifeBar")]
    public TextMeshProUGUI textHP;
    
    //raza
    protected enum _race
    {
        humano,
        orco,
        elfo,
        hada,
        demonio,
        fantasma,

    };

    protected enum _healthState 
    {
        normal,
        poisoned,
        boosted,
        flow
    }

    //Variable solo lectura
    public int Strenght => _strenght;
    public int Defense => _defense;


    //metodo para morir
    void Morir()
    {
        if (_currentHP == 0)
        {
            
        }
    }

    public void UpdateText()
    {
        textHP.text = $"{_currentHP} / {_maxHP}";
    }


    public void RecibirDano(Characters attacker)
    {
        //el pendejo no se puede atacar a si mismo
        if(attacker == null || attacker == this) return;


        float dano_float = attacker._strenght - (_defense * .05f);
        int damage = Convert.ToInt32(dano_float);

        
        //validaciones
        if (damage < 1) damage = 5;

        if(damage <= _currentHP)
        {
            _currentHP -= damage;
            UpdateText();
        }
        else
        {
            _currentHP = 0;
            UpdateText();
            Morir();

        }

    }
    
}
