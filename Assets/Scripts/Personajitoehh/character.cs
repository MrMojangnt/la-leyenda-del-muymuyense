using UnityEngine;

public class Characters : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] protected int _currentHP; 
    [SerializeField] protected int _maxHP; 
    [Header("Estadísticas")]
    [SerializeField] public int _strenght; //puntos de fuerza, determina cuanto hace de daño a otra criatura sin tener en cuenta la defensa de la criatura
    [SerializeField] protected int _speed; 
    [SerializeField] protected int _resistance; //puntos de resistencia (dictan cuanto tiempo puede correr el jugador asi a lo gta san andreas)
    [SerializeField] protected int _defense; //puntos de defensa que representa el porcentaje de daño que bloquea
    
    //armas a distancia
    [Header("Para armas")]
    [SerializeField] protected int _precision; //estadistica que determina que tan facil es darle a una criatura

    //ataque
    [SerializeField] protected int _criticalPoint; //posibilidad de tener un ataque crítico

    //varios
    [Header("Varios")]
    [SerializeField] protected int _XP;
    [SerializeField] protected _race _Race;
    [SerializeField] protected _healthState _HealthState; 
    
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

    
}
