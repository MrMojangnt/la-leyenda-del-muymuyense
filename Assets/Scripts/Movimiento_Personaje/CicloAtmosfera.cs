using UnityEngine.UI;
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
    public Image filtroPantalla;
    public GameObject[] lucesNocturnas;

    //colores del filtro de ambiente, btw el 4to num es la transparencia

    public Color colorAmanecer = new Color(1f, 0.65f, 0.4f, 0.18f);
    public Color colorDia = new Color(1f, 1f, 1f, 0f);
    public Color colorAtardecer = new Color(0.95f, 0.45f, 0.25f, 0.25f);
    public Color colorNoche = new Color(0.05f, 0.08f, 0.22f, 0.55f);
    public Color tinteTormenta = new Color(0.08f, 0.12f, 0.18f, 0.35f);   
    public float velocidadTransicionColor = 1.5f;

    
    //Reloj del juego
    public float horaActual = 8f;
    public float duracionDiaSegundos = 180f;
    public int diaActual = 1;
    public FaseDia faseActual = FaseDia.Dia;

    // propiedad para q otros scripts sepan si es de noche
    public bool EsDeNoche => faseActual == FaseDia.Noche;
    private bool lucesEncendidas = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (medioambiente == null)
            medioambiente = FindFirstObjectByType<Medioambiente>();

            ActualizarFase();
            ActualizarlucesNocturnas(true);
    }

    // Update is called once per frame
    void Update()
    {
        //evalua cuando el jueg0 esta en pausa
        if (medioambiente != null && medioambiente.juegoPausado) return;

        AvanzarReloj();
        ActualizarFase();
        ActualizarlucesNocturnas(false);
        ActualizarAtmosfera();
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

    private void ActualizarAtmosfera()
    {
        if (filtroPantalla == null) return;

        //Elegir coor base segun la fase encontrada dl dia
        Color colorObjetivo = colorDia;
        if (faseActual == FaseDia.Amanecer) colorObjetivo = colorAmanecer;
        else if (faseActual == FaseDia.Atardecer) colorObjetivo = colorAtardecer;
        else if (faseActual == FaseDia.Noche) colorObjetivo = colorNoche;

        //si llega a haber tormenta se oscurece y/o enfria el ambiente 
        bool hayTormenta = medioambiente != null && medioambiente.NivelActual == NivelViento.Tormenta;
        if (hayTormenta)
        {
            colorObjetivo = Color.Lerp(colorObjetivo, tinteTormenta, 0.55f);
        }

         filtroPantalla.color = Color.Lerp(filtroPantalla.color, colorObjetivo, Time.deltaTime * velocidadTransicionColor);


    }

    private void ActualizarlucesNocturnas(bool forzar)
    {
       if (lucesNocturnas == null || lucesNocturnas.Length == 0) return;

       bool hayTormenta = medioambiente != null && medioambiente.NivelActual == NivelViento.Tormenta;
       bool debenEncenderse = (faseActual == FaseDia.Noche || faseActual == FaseDia.Atardecer || hayTormenta);

       // solo recorre esta lista cuando el estado cambia
       if (!forzar && debenEncenderse == lucesEncendidas) return;

       lucesEncendidas = debenEncenderse;
       foreach (GameObject luz in lucesNocturnas)
        {
            if (luz != null)
                luz.SetActive(lucesEncendidas);
        }
    }

    //metodos para mostrar la hora al jugador o quizas adelant el tiempo cuando el jugador descanse
    public string obtenerHoraFormateada()
    {
        int horas = Mathf.FloorToInt(horaActual);
        int minutos = Mathf.FloorToInt((horaActual - horas) * 60f);
        return string.Format("{0:00}:{1:00}", horas, minutos);
    }

    public void AvanzarHora(float horasExtra)
    {
        horaActual += horasExtra;
        while (horaActual >= 24f)
        {
            horaActual -= 24f;
            diaActual++;
        }

        ActualizarFase();
        ActualizarlucesNocturnas(true);
    }

}

