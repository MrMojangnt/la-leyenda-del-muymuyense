using UnityEngine;

public class Oleadas : MonoBehaviour
{
    [SerializeField] protected bool HayBoss;
    public int cantidadEnemies; //cuantos enemigos habrán en la primera fase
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
        if(cantidadEnemies > 0 &&
        faseActual >= 1 && cantidadEnemiesActual == 0 
        && faseActual < (cantidadFases +1))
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

        if(faseActual <= cantidadFases)
        {
            cantidadEnemies += 2;
            IniciarFase();
        }
        else if (faseActual > cantidadFases && HayBoss)
        {
            faseActual = 0;
            ActivarBoss();
        }
        else
        {
            faseActual = 0;
            TerminarOleada();
        }
        
    }

    private void InstanciarEnemigos()
    {
        //instanciar enemigos   
    }

    private void TerminarOleada()
    {
        
    }

    private void ActivarBoss()
    {
        
    }
    
}