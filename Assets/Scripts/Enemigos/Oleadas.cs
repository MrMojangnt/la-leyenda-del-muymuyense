using UnityEngine;

public class Oleadas : MonoBehaviour
{
    [SerializeField] protected bool HayBoss;
    private bool OleadaEnCurso;
    private bool OleadaFinalizada;
    public int cantidadEnemies; //cuantos enemigos habrán en la primera fase
    public int cantidadEnemiesActual;
    private int cantidadEnemiesPorInstanciar;


    [Range(1,5)]
    public int cantidadFases; 
    public int faseActual;
    public GameObject[] enemigoPrefab;
    private GameObject jugador;

    //para verificar los tiempos
    private float temporizador;
    private float intervalo = 3f;
    private bool spawneando = false;

    private int enemigosVivos;
    

    void OnTriggerEnter2D(Collider2D other)
    {
        if(OleadaFinalizada == true) return;

        if(OleadaEnCurso == true) return;



        if (other.CompareTag("Player"))
        {
            jugador = other.gameObject;
            cantidadEnemiesPorInstanciar = cantidadEnemies;
            spawneando = true;
            OleadaEnCurso = true;
            faseActual = 1;
            Debug.Log("Caíste en una trampa");
            IniciarFase();

        } 
    }
     

    void Update()
    {
        if(OleadaEnCurso == false) return;
        else
        {            

            if(cantidadEnemies <= 0) return;
            if(spawneando == true)
            {
                InstanciarEnemigos();
                return;
            }

            temporizador = temporizador + Time.deltaTime;
            if(temporizador < intervalo) return;

            temporizador = 0f;

            if(cantidadEnemiesActual > 0) return;

            if(faseActual >= 1 
            && cantidadEnemiesActual == 0
            && faseActual < (cantidadFases + 1))
            {
                ActualizarFase();
            } 

            
        }
        
    }

    private void IniciarFase()
    {
        cantidadEnemiesPorInstanciar = cantidadEnemies;
        temporizador = intervalo;
        spawneando = true;
    }

    private void ActualizarFase()
    {
        
        if(cantidadEnemies == 0) return;
        faseActual += 1;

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
        temporizador = temporizador + Time.deltaTime;
        if (temporizador < intervalo) return;

        temporizador = 0f;
        Vector3 posJugador = jugador.transform.position;
        Vector3 posEnemy = MyUtilities.RandomRangeInCircle2D(posJugador, 3f, 6f);

        GameObject instancia = Instantiate(enemigoPrefab[0], posEnemy, Quaternion.identity);
        cantidadEnemiesPorInstanciar = cantidadEnemiesPorInstanciar - 1;

        if(instancia.TryGetComponent<Enemies>(out Enemies enemigo))
        {
            enemigosVivos++;
            enemigo.OnEnemyDied += ActualizarCantidadEnemigos;
        }

        if(cantidadEnemiesPorInstanciar <= 0)
        {
            spawneando = false;
            cantidadEnemiesActual = enemigosVivos;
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

    private void ActualizarCantidadEnemigos(Enemies enemigo)
    {
        enemigo.OnEnemyDied -= ActualizarCantidadEnemigos;
        enemigosVivos = Mathf.Max(0, enemigosVivos-1);
        cantidadEnemiesActual = enemigosVivos;
    }
    
}