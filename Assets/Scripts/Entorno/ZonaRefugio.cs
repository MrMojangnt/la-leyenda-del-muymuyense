using UnityEngine;

public class ZonaRefugio : MonoBehaviour
{

    public Medioambiente medioambiente;

    //proteccion total
    public float factorVientoDentro = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (medioambiente == null)
            medioambiente = FindFirstObjectByType<Medioambiente>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("player") && medioambiente != null)
        {
            medioambiente.EstablecerRefugio(factorVientoDentro);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && medioambiente != null)
        {
            medioambiente.EstablecerRefugio(1f);
        }
    }
}
