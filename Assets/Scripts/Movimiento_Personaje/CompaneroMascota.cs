using UnityEngine;
using UnityEngine.UIElements;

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
    public float distanciaCorrer = 4.5f;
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

    private void ActualizarEstado()
    {
        
    }


    private void CalcularMovimiento()
    {
        
    }


}
