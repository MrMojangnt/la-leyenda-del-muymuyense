using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DayNightController : MonoBehaviour
{
    [Header("Duracion del ciclo")]
    [SerializeField] public float duracionDia = 2880f;

    [SerializeField, Range(0f, 1f)]
    public float horaInicial = 0.25f;

    [Header("Intensidad de iluminacion")]
    [SerializeField] private float intensidadDia = 1f;
    [SerializeField] private float intensidadNoche = 0.12f;

    [Header("Colores")]
    [SerializeField] private Color colorDia =
        new Color(1f, 0.93f, 0.72f);
    [SerializeField] private Color colorAtardecer = 
        new Color(1f, 0.55f, 0.28f);
    [SerializeField] private Color colorNoche =
          new Color(0.18f, 0.24f, 0.55f);
    [SerializeField] private Color colorAmanecer =
           new Color (1f, 0.70f, 0.50f);

    [Header("Control")]
    [SerializeField] private bool cicloActivo = true;
    public string HoraTexto
    {
        get
        {
            float horasTotales = horaActual * 24f;
            int horas = Mathf.FloorToInt(horasTotales);
            int minutos = Mathf.FloorToInt((horasTotales - horas) * 60f);
            return $"{horas:00}:{minutos:00}";   // ej: "09:36"
        }
    }
    public int Horasas
    {
        get
        {
            float horasTotales = horaActual * 24f;
            int horas = Mathf.FloorToInt(horasTotales);
            return horas;   // ej: "09:36"
        }
    }
    private Light2D luzGlobal;
    
    private float horaActual;

    private  float nivelDia;

    public float NivelDia => nivelDia;

    public float HoraActual => horaActual;

    private void Awake()
    {
        horaActual = horaInicial;
        ObtenerLuzGlobal();
        CalcularNivelDia();
        ActualizarCiclo();
    } 
    private void Update()
    {
        if (cicloActivo && duracionDia > 0f)
        {
            horaActual += Time.deltaTime / duracionDia;

            if (horaActual >= 1f)
                horaActual -= 1f;
                
        }
        CalcularNivelDia();
        ActualizarCiclo();
    }
    private void ObtenerLuzGlobal()
    {
        Light2D[] luces = FindObjectsByType<Light2D>(
            FindObjectsInactive.Exclude
        );

        foreach (Light2D luz in luces)
        {
            if (luz.lightType == Light2D.LightType.Global)
            {
                luzGlobal = luz;
                return;
            }
        }
        GameObject objetoLuz =
        new GameObject("Luz Global - Dia y Noche");
        objetoLuz.transform.SetParent(transform);

        luzGlobal = objetoLuz.AddComponent<Light2D>();
        luzGlobal.lightType = Light2D.LightType.Global;
    }
    private void CalcularNivelDia()
    {
        float ciclo = Mathf.Sin(
            (horaActual - 0.25f) * Mathf.PI * 2f
        );
        float valor = Mathf.Clamp01((ciclo * 1f) / 2f);

        nivelDia = Mathf.SmoothStep(0f, 1f, valor);
    }
    private void ActualizarCiclo()
    {
        if (luzGlobal == null)
        return;

        luzGlobal.intensity = Mathf.Lerp(
            intensidadNoche,
            intensidadDia,
            nivelDia
        );
        luzGlobal.color = ObtenerColor();
    }
    private Color ObtenerColor()
    {
        float h = horaActual;

        //Noche => amanecer

        if (h >= 0.10f && h < 0.20f)
        return Color.Lerp(colorNoche, colorAmanecer,
        Mathf.InverseLerp(0.10f, 0.20f, h));

        // Amanecer -> dia
        if (h >= 0.20f && h < 0.32f)
        return Color.Lerp(colorAmanecer, colorDia,
        Mathf.InverseLerp(0.20f, 0.32f, h));

        // Dia -> atardecer
        if (h >= 0.68f && h < 0.90f)
        return Color.Lerp(colorAtardecer, colorNoche,
        Mathf.InverseLerp(0.80f, 0.90f, h));

        // Atardecer -> noche
        if (h >= 0.80f && h < 0.90f)
        return Color.Lerp(colorAtardecer, colorNoche,
        Mathf.InverseLerp(0.80f, 0.90f, h));

        //Pleno dia o plena noche
        return nivelDia > 0.5f ? colorDia : colorNoche;
    }
    public void EstablecerHora(float hora)
    {
        horaActual = Mathf.Repeat(hora, 1f);
        CalcularNivelDia();
        ActualizarCiclo();
    }
    public void ActivarCiclo(bool activo)
    {
        cicloActivo = activo;
    }
}