using UnityEngine;

public class TemperaturaJugador : MonoBehaviour
{
    [SerializeField] private float temperaturaActual = 50f;
    [SerializeField] private float temperaturaObjetivo = 50f;
    [SerializeField] private float velocidadCambio = 5f;

    private void Update()
    {
        temperaturaActual = Mathf.MoveTowards(
            temperaturaActual,
            temperaturaObjetivo,
            velocidadCambio * Time.deltaTime
        );
    }

    public void CambiarTemperaturaObjetivo(float nuevoObjetivo)
    {
        temperaturaObjetivo = nuevoObjetivo;
    }
}