using UnityEngine;

public class DejarAljugador : MonoBehaviour
{
    public SeguirAlJugador Seguimiento;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Seguimiento.PlayerSeen == false)
        {
            transform.parent.position = Vector2.MoveTowards(transform.position, Seguimiento.PosicionIniciale, Seguimiento.velocidad *Time.deltaTime);
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Seguimiento.PlayerSeen = false;
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && Seguimiento.HaveEverSeen == true)
        {
            Seguimiento.PlayerSeen = true;
        }
    }


}
