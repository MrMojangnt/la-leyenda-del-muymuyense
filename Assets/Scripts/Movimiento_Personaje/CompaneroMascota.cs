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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
