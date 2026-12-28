using UnityEngine;

public class SeguirAlJugador : MonoBehaviour
{

    public float velocidad;
    public bool PlayerSeen = false;
    public bool HaveEverSeen;
    public Movimiento Jugador;
    public Vector2 PosicionIniciale;
    private Patrullar Patrullaje;
    private DatosGeneralesEnemigos Data;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
    }
    void Start()
    {
        Data = GetComponentInParent<DatosGeneralesEnemigos>();
        if (Data == null)
        {
            Data = GetComponent<DatosGeneralesEnemigos>();
        }
        Patrullaje = GetComponentInParent<Patrullar>();
        if (Patrullaje == null)
        {
            Patrullaje = GetComponent<Patrullar>();
        }
        Jugador = GameObject.FindGameObjectWithTag("Player").GetComponent<Movimiento>();
        PosicionIniciale = transform.position;
        velocidad = Data.Enemigos.speed;
    }

    // Update is called once per frame
    void Update()
    {
        if (Data.speed <= 0) return;
        if (PlayerSeen == true && Data.PuedePatrullar == true)
        {
            Patrullaje.PuedeSeguirPatrullando = false;
            transform.parent.position = Vector2.MoveTowards(transform.parent.position, Jugador.transform.position, velocidad * Time.deltaTime);
        }
        if (PlayerSeen == true && Data.PuedePatrullar == false)
        {
            transform.parent.position = Vector2.MoveTowards(transform.parent.position, Jugador.transform.position, velocidad * Time.deltaTime);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Movimiento movimiento) && HaveEverSeen == false)
        {
            HaveEverSeen = true;
            PlayerSeen = true;
            Jugador = movimiento;
        }
    }

}
