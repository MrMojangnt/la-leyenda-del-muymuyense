using UnityEngine;
using System.Collections;

public class Oleadas : MonoBehaviour
{
    [SerializeField] protected bool HayBoss;
    private bool OleadaEnCurso;
    private bool OleadaFinalizada;
    public int cantidadEnemies; //cuantos enemigos habrán en la primera fase
    public int cantidadEnemiesActual;
    [Range(1,5)]
    public int cantidadFases; 
    public int faseActual;
    public GameObject[] enemigoPrefab;
    private GameObject jugador;
    

    void OnTriggerEnter2D(Collider2D other)
    {
        if(OleadaFinalizada == true) return;

        if(OleadaEnCurso == true) return;



        if (other.CompareTag("Player"))
        {
            jugador = other.gameObject;
            OleadaEnCurso = true;
            faseActual = 1;
            Debug.Log("Caiste en una trampa");
            IniciarFase();

        } 
    }
     

    void Update()
    {
        if(OleadaEnCurso == false) return;
        else
        {
            if(cantidadEnemies > 0 &&
            faseActual >= 1 && cantidadEnemiesActual == 0
            && faseActual < (cantidadFases + 1))
            {
                ActualizarFase();
            }
        }
        
    }

    private void IniciarFase()
    {
        InstanciarEnemigos();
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
        Vector3 posEnemy = Vector3.zero * 2;
        Vector3 posJugador = jugador.transform.position;
        
        StartCoroutine(InstanciarEsperando(posEnemy, posJugador));
        
    }

    private IEnumerator InstanciarEsperando(Vector3 posEnemy, Vector3 posJugador)
    {
        for(int i = 0; i<cantidadEnemies; i++)
        {
            posEnemy = MyUtilities.RandomRangeInCircle2D(posJugador, 3f, 6f);
            Instantiate(enemigoPrefab[0], posEnemy, Quaternion.identity);

            yield return new WaitForSeconds(3.5f);
        }
    }

    private void TerminarOleada()
    {
        OleadaEnCurso = false;
        OleadaFinalizada= true;
    }

    private void ActivarBoss()
    {
        
    }
    
}