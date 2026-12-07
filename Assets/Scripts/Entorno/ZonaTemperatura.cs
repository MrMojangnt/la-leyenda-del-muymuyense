using UnityEngine;

public class ZonaTemperatura : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D otro)
    {
        var jugador = otro.GetComponentInParent<TemperaturaJugador>();
        if(jugador != null)
        jugador.CambiarTemperaturaObjetivo(10f);
    }

    private void OnTriggerExit2D(Collider2D otro)
    {
        var jugador = otro.GetComponentInParent<TemperaturaJugador>();
        if(jugador != null)
        jugador.CambiarTemperaturaObjetivo(50f);
    }
}