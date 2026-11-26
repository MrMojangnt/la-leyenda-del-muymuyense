using UnityEngine;

public enum FaseDia
{
    Amanecer, 
    Dia, 
    Atardecer,
    Noche
}

public class CicloAtmosfera : MonoBehaviour
{

    public Medioambiente medioambiente;
    
    //Reloj del juego
    public float horaActual = 8f;
    public float duracionDiaSegundos = 180f;
    public int diaActual = 1;
    public FaseDia faseActual = FaseDia.Dia;

    // propiedad para q otros scripts sepan si es de noche
    public bool EsDeNoche => faseActual == FaseDia.Noche;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (medioambiente == null)
            medioambiente = FindFirstObjectByType<Medioambiente>();

            ActualizarFase();
    }

    // Update is called once per frame
    void Update()
    {
        //evalua cuando el jueg0 esta en pausa
        if (medioambiente != null && medioambiente.juegoPausado) return;

        AvanzarReloj();
        ActualizarFase();
    }

    private void AvanzarReloj()
    {
        if (duracionDiaSegundos <= 0f) return;

        //convierte segundos de la vida real en horas del juego
        float horasporSegundo = 24f / duracionDiaSegundos;
        horaActual += Time.deltaTime * horasporSegundo;

        if (horaActual >= 24f)
        {
            horaActual -= 24f;
            diaActual++;
        }
    }

    private void ActualizarFase()
    {
        if (horaActual >= 5f && horaActual < 8f)
            faseActual = FaseDia.Amanecer;
        else if (horaActual >= 8f && horaActual < 17f)
            faseActual = FaseDia.Dia;
        else if (horaActual >= 17f && horaActual < 20f)
            faseActual = FaseDia.Atardecer;
        else
            faseActual = FaseDia.Noche;
                
    }

}
