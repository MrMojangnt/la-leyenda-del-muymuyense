using UnityEditor.Localization.Plugins.XLIFF.V20;
using UnityEngine;

public class DejarAljugador : MonoBehaviour
{
    private SeguirAlJugador Seguimiento;
    private Patrullar patrullaje;
    private DatosGeneralesEnemigos Data;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        patrullaje = GetComponentInParent<Patrullar>();
        Data = GetComponentInParent<DatosGeneralesEnemigos>();
        Seguimiento = patrullaje.GetComponentInChildren<SeguirAlJugador>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Seguimiento.PlayerSeen == false && Data.PuedePatrullar == true)
        {
            patrullaje.PuedeSeguirPatrullando = true;
        }
        if (Seguimiento.PlayerSeen == false && Data.PuedePatrullar == false)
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
