using UnityEngine;

public class TemperaturaJugador : MonoBehaviour
{
    [SerializeField] private float temperaturaActual = 50f;
    [SerializeField] private float temperaturaObjetivo = 50f;
    [SerializeField] private float velocidadCambio = 5f;
    [SerializeField] private Characters personaje;
    [SerializeField] private bool tieneAbrigo;

    private float tiempoConFrio;

    private void Update()
    {
        float velocidad = velocidadCambio;
        bool enfriandoEnZonaFria = temperaturaObjetivo < 50f
            && temperaturaObjetivo < temperaturaActual;

        if (tieneAbrigo && enfriandoEnZonaFria)
               velocidad *= 0.5f;

        temperaturaActual = Mathf.MoveTowards(
            temperaturaActual,
            temperaturaObjetivo,
            velocidad * Time.deltaTime
        );

       bool temperaturaExtrema = temperaturaActual <= 20f || temperaturaActual >= 80f;
       if (!temperaturaExtrema || personaje == null)
        {
            tiempoConFrio = 0f;
            return;
        }
       
        tiempoConFrio += Time.deltaTime;

        if (tiempoConFrio >= 1f)
        {
            tiempoConFrio -= 1f;
            personaje.RecibirDanioPorTemperatura(5);
        }
    }

    public void CambiarTemperaturaObjetivo(float nuevoObjetivo)
    {
        temperaturaObjetivo = nuevoObjetivo;
    }
}