using UnityEngine;

public enum EstadoMascota
{
    Siguiendo, 
    BuscandoRefugio,
    Descansando
}

public class CompaneroMascota : MonoBehaviour
{

    // ests son ref principales
    public Transform jugador;
    public Medioambiente medioambiente;
    public Rigidbody2D rb;
    public SpriteRenderer sprite;

    //el estado actual
    public EstadoMascota estadoActual = EstadoMascota.Siguiendo;
    public bool estaEnRefugio = false;


    //config de mov
    public float velocidadNormal = 3.5f;
    public float velocidadRapida = 5.5f;
    public float distanciaMinima = 1.8f;
    public float margenArranque = 0.5f;
    public float distanciaCorrer = 4.5f;
    public float distanciaTeletransporte = 15f;
    public float suavizado = 6f;

    //Interaccion con clima y jugador
    public float sensibilidadViento = 0.04f;
    public float radioBusquedaRefugio = 14f;
    public KeyCode teclaLamar = KeyCode.F;

    //bloque de memoria interna
    private Vector2 direccionMovimiento = Vector2.zero;
    private float velocidadObjetivo = 0f;
    private Transform refugioCercano;
    private bool acudiendoaLlamado = false;
    private int refugiosActivos = 0;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // en caso q olvidemos arrastrar componentes en unity este los busca automaticamente
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (sprite == null) sprite = GetComponent<SpriteRenderer>();
        if (medioambiente == null) medioambiente = FindFirstObjectByType<Medioambiente>();

        if (jugador == null)
        {
            GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
            if (objJugador != null) jugador = objJugador.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //necesario para respetar la pausa global
        if (medioambiente != null && medioambiente.juegoPausado) return;
        if (jugador == null) return;

        //Lee tecla pra llamar a la mascota
        if (Input.GetKeyDown(teclaLamar))
        {
            acudiendoaLlamado = true;
            estadoActual = EstadoMascota.Siguiendo;
        }

        ActualizarEstado();

        //calcular donde y q tan rapido moverse
        CalcularMovimiento();

        //Voltear el sprite horiz. hacia donde camina
        if (sprite != null && Mathf.Abs(direccionMovimiento.x) > 0.1f)
        {
            sprite.flipX = direccionMovimiento.x < 0f;
        }


    }

    void FixedUpdate()
    {
        // todo lo que son fisicas de rigidbody2d va en fixedupdatepara q no dependa de los fps
        if (rb == null) return;

        if (medioambiente != null && medioambiente.juegoPausado)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        //suaviza el cambio de velocidad para q no frene o arranque de golpe
        Vector2 velocidadBase =  direccionMovimiento * velocidadObjetivo;
        Vector2 empujeViento = Vector2.zero;

        if (medioambiente != null && ! estaEnRefugio && medioambiente.FuerzaConAltura > 0.1f)
        {
            empujeViento = medioambiente.DireccionNormalizada * (medioambiente.FuerzaConAltura * sensibilidadViento);
        } 

        Vector2 velocidadFinal = velocidadBase + empujeViento;
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, velocidadFinal, Time.fixedDeltaTime * suavizado);
    }

    private void ActualizarEstado()
    {
        float distanciaJugador = Vector2.Distance(transform.position, jugador.position);

        //rescate por si se quedo atorada muy lejos la teletransporta cerca del jugador
        if (distanciaJugador > distanciaTeletransporte)
        {
            transform.position = (Vector2)jugador.position + Vector2.left * 1.2f;
            if (rb != null) rb.linearVelocity = Vector2.zero;
            acudiendoaLlamado = false;
            estadoActual = EstadoMascota.Siguiendo;
            return;
        }

        //si el jugador la llamo corre hacia el hasta alcanzarlo
        if (acudiendoaLlamado)
        {
            estadoActual = EstadoMascota.Siguiendo;
            if (distanciaJugador <= distanciaMinima)
                acudiendoaLlamado = false;
            return;
        }

        //si hay tormenta busca refugio
        bool hayTormenta =medioambiente != null && medioambiente.NivelActual == NivelViento.Tormenta;
        if (hayTormenta)
        {
            if (estaEnRefugio)
            {
                estadoActual = EstadoMascota.Descansando;
            }
            else
            {
                estadoActual = EstadoMascota.BuscandoRefugio;
                if (refugioCercano == null)
                    refugioCercano = BuscarRefugioMasCercano();
            }
            return;
        }

        // clima normal para evitar temblor al frenar
        refugioCercano = null;
        if (estadoActual == EstadoMascota.Descansando)
        {
            if (distanciaJugador > distanciaMinima + margenArranque)
                estadoActual = EstadoMascota.Siguiendo;
        }
        else
        {
            if (distanciaJugador <= distanciaMinima)
                estadoActual = EstadoMascota.Descansando;
            else
                estadoActual = EstadoMascota.Siguiendo;
        }


    }


    private void CalcularMovimiento()
    {
        if (estadoActual == EstadoMascota.Descansando)
        {
            direccionMovimiento = Vector2.zero;
            velocidadObjetivo = 0f;
            return;
        }

        if (estadoActual == EstadoMascota.Siguiendo)
        {
            float distancia = Vector2.Distance(transform.position, jugador.position);

            //Restar posiciones da el vector hacia el objetivo
            direccionMovimiento = ((Vector2)jugador.position - (Vector2)transform.position).normalized;
            velocidadObjetivo = (acudiendoaLlamado || distancia > distanciaCorrer) ? velocidadRapida : velocidadNormal;
            return;
        }

        if (estadoActual == EstadoMascota.BuscandoRefugio)
        {
            // si encontro refugio va hacia el y si no hay ninguno se pega al jugador
            Vector2 objetivo = (refugioCercano != null) ? (Vector2)refugioCercano.position : (Vector2)jugador.position;
            float distancia = Vector2.Distance(transform.position, objetivo);
            
            if (distancia > 0.5f)
            {
                direccionMovimiento = (objetivo - (Vector2)transform.position).normalized;
                velocidadObjetivo = velocidadRapida;
            }
            else
            {
                direccionMovimiento = Vector2.zero;
                velocidadObjetivo = 0f;
            }
        }

    }

    private Transform BuscarRefugioMasCercano()
    {
        //este busca todos los objetos en la escena los cualtes consideren zonarefugio
        ZonaRefugio[] refugio = FindObjectsByType<ZonaRefugio>(FindObjectsSortMode.None);
        Transform mejorRefugio = null;
        float menorDistancia = radioBusquedaRefugio;

        foreach (ZonaRefugio r in refugio)
        {
            float dist = Vector2.Distance(transform.position, r.transform.position);
            if (dist < menorDistancia)
            {
                menorDistancia = dist;
                mejorRefugio = r.transform;
            }
        }
        return mejorRefugio;
    }


// Detecta cuando la mascota entra o sale de un refugio
private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<ZonaRefugio>() != null)
        {
            estaEnRefugio = true;
            estaEnRefugio = refugiosActivos > 0;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<ZonaRefugio>() != null)
        {
            refugiosActivos++;
            estaEnRefugio = refugiosActivos > 0;
        }
        
    }
}

