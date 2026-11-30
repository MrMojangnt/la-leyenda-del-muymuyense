using UnityEngine;

public class ZonaAltura : MonoBehaviour
{

    public Medioambiente medioambiente;

    //altura q aplica esta zona
    public float alturaZona = 1f;

    //alturq a la que regresa al salir de la zona
    public float alturaAlSalir = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (medioambiente == null)
            medioambiente = FindFirstObjectByType<Medioambiente>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && medioambiente != null)
        {
            medioambiente.EstablecerAltura(alturaZona);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && medioambiente != null)
        {
            //solo reinicia si el usuario no paso directo a ptra zona con una altura distinta
            if (Mathf.Approximately(medioambiente.nivelAltura, alturaZona))
            {
                medioambiente.EstablecerAltura(alturaAlSalir);
            } 
        }
    }

}

   