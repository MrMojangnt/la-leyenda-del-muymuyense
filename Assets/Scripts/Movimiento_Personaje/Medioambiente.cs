using UnityEngine;

public class Medioambiente : MonoBehaviour
{
    public Rigidbody2D jugadorRb;
    //Estado actual del viento

    //control de pausa
    public bool juegoPausado = false;

    public bool vientoActivo = false;
    public float fuerzaActual = 0f;

    // valores negativos empujan a la izquierda y positivos a la derecha(Intensidad de rafagas)
    public float fuerzaMinima = -40f;
    public float fuerzaMaxima = -18f;

    //tiempos aleatorios

    public float tiempoMinespera = 2f;
    public float tiempoMaxEspera = 6f;
    public float duracionMinRafaga = 1.5f;
    public float duracionMaxRafaga = 4f;


    private float temporizador;


    void Start()
    {
        vientoActivo = false;
        fuerzaActual = 0f;
        temporizador= Random.Range(tiempoMinespera, tiempoMaxEspera);
    }

    // Update is called once per frame
    void Update()
    {
        //si el juego esta pausado no avanzamos los temporizadores del viento
        temporizador -= Time.deltaTime;

        if (temporizador <= 0f)
        {
            vientoActivo = !vientoActivo;

            if (vientoActivo)
            {
                fuerzaActual = Random.Range(fuerzaMinima, fuerzaMaxima);
                temporizador = Random.Range(duracionMinRafaga, duracionMaxRafaga);
            }
            else
            {
                fuerzaActual = 0f;
                temporizador = Random.Range(tiempoMinespera, tiempoMaxEspera);
            }
        }

    }

    void FixedUpdate()
    {
        //si el juego esta en pausa el viento no aplica ninguna fuerza
        if (juegoPausado || !vientoActivo || jugadorRb == null) return;
        {
            jugadorRb.AddForce(new Vector2(fuerzaActual, 0f), ForceMode2D.Force);
        }
    }
    //metodo util para llamar desde tu menu o script de pausa
    public void EstablecerPausa(bool pausado)
    {
        juegoPausado = pausado;
    }
}

