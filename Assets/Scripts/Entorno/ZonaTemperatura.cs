using UnityEngine;

public class ZonaTemperatura : MonoBehaviour
{
    [SerializeField] private float temperaturaZona = 10f;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        var jugador = otro.GetComponentInParent<TemperaturaJugador>();
        if(jugador != null)
        jugador.CambiarTemperaturaObjetivo(temperaturaZona);
    }

    private void OnTriggerExit2D(Collider2D otro)
    {
        var jugador = otro.GetComponentInParent<TemperaturaJugador>();
        if(jugador != null)
        jugador.CambiarTemperaturaObjetivo(50f);
    }


}

