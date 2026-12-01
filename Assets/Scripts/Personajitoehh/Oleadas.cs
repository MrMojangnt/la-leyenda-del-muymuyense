using UnityEngine;

public class Oleadas : MonoBehaviour
{
    public bool HayBoss;
    public int cantidadEnemies;
    public int cantidadEnemiesActual;
    [Range(1,5)]
    public int cantidadFases;
    public int faseActual;
    public Enemies enemigo;


    void Start()
    {
        faseActual = 1;
        IniciarFase();
    }

    void Update()
    {
        if(faseActual >= 1 && cantidadEnemiesActual == 0)
        {
            ActualizarFase();
        }
    }

    private void IniciarFase()
    {
        
    }

    private void ActualizarFase()
    {
        faseActual += 1;

        if(cantidadEnemies == 0) return;
        if(cantidadEnemies <= 2)
        {
            cantidadEnemies *= 2;
        }
        else if(cantidadEnemies == 3)
        {
            cantidadEnemies = cantidadEnemies + (cantidadEnemies -1 );
        }
        else
        {
            cantidadEnemies = cantidadEnemies + (cantidadEnemies -2);
        }
    }
    private void AumentarEnemigos()
    {
        
    }
}