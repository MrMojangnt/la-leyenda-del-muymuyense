using UnityEditor.Localization.Plugins.XLIFF.V12;
using UnityEngine;

public class SeguirAlJugador : MonoBehaviour
{
    
    public float velocidad;
    public bool PlayerSeen= false;
    public bool HaveEverSeen;
    public Movimiento Jugador;
    public Vector2 PosicionIniciale;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {

    }
    void Start()
    {
        PosicionIniciale = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerSeen == true)
        {

            transform.parent.position = Vector2.MoveTowards(transform.parent.position,Jugador.transform.position, velocidad * Time.deltaTime);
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
