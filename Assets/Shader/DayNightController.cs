using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DayNightController : MonoBehaviour
{
    [Header("Duracion del ciclo")]
    [SerializeField] private float duracionDia = 300f;

    [SerializeField, Range(0f, 1f)]
    private float horaInicial = 0.30f;

    [Header("Intensidad de iluminacion")]
    [SerializeField] private float intensidadDia = 0.9f;
    [SerializeField] private float intensidadNoche = 0.12f;

    [Header("Colores")]
    [SerializeField] private Color colorDia =
        new Color(1f, 0.96f, 0.85f);
    [SerializeField] private Color colorAtardecer = 
        new Color(1f, 0.96f, 0.85f);
    [SerializeField] private Color colorNoche =
          new Color(0.12f, 0.16f, 0.42f);
    [SerializeField] private Color colorAmanecer =
           new Color (1f, 0.65f, 0.42f);

    [Header("Control")]
    [SerializeField] private bool cicloActivo = true;

    private Light2D luzGlobal;
    
    private float horaActual;

    private  float nivelDia;

    public float NivelDia => nivelDia;

    public float HoraActual => horaActual;

    private void Awake()
    {
        horaActual = horaInicial;
        CrearLuzGlobal();
        CalcularNivelDia();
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
    private void CrearLuzGlobal()
    {
        GameObject objetoLuz = 
           new GameObject("Luz Global - Dia y Noche");
        
        objetoLuz.transform.SetParent(transform);

        luzGlobal = objetoLuz.AddComponent<Light2D>();

        luzGlobal.lightType = Light2D.LightType.Global;

        luzGlobal.intensity = intensidadDia;
        luzGlobal.color = colorDia;
    }
    private void ActualizarCiclo()
    {
        if(luzGlobal == null)
        return;

        float ciclo = Mathf.Sin(
            (horaActual - 0.25f) * Mathf.PI * 2f
        );

        float nivelDia = Mathf.Clamp01(
            (ciclo + 1f) / 2f
        );
        nivelDia = Mathf.SmoothStep(0f, 1f, nivelDia);

        luzGlobal.intensity = Mathf.Lerp(
            intensidadNoche,
            intensidadDia,
            nivelDia
        );
        Color colorActual;

        if (horaActual >= 0.20f && horaActual < 0.32f)
        {
            float t = Mathf.InverseLerp(
                0.20f, 0.32f, horaActual
            );
            colorActual = Color.Lerp(
                colorAmanecer, colorDia, t
            ); 
        }
        else if (horaActual >= 0.68f && horaActual < 0.80f)
        {
            float t = Mathf.InverseLerp(
                0.68f, 0.80f, horaActual
            );

            colorActual = Color.Lerp(
                colorDia, colorAtardecer, t 
            );
        }
        else if (horaActual >= 0.80f && horaActual < 0.90f)
        {
            float t = Mathf.InverseLerp(
                0.80f, 0.90f, horaActual
            );
            colorActual = Color.Lerp(
                colorAtardecer, colorNoche, t
            );
        }
        else if (horaActual >= 0.10f && horaActual < 0.20f)
        {
            float t = Mathf.InverseLerp(
                0.10f, 0.20f, horaActual
            );

            colorActual = Color.Lerp(
                colorNoche, colorAmanecer, t
            );
        }
        else
        {
            colorActual = nivelDia > 0.5f
            ? colorDia
            : colorNoche;
        }
        luzGlobal.color = colorActual;
    }

    private void CalcularNivelDia()
    {
        float ciclo = Mathf.Sin(
            (horaActual - 0.25f) * Mathf.PI * 2f
        );
        float valor = Mathf.Clamp01((ciclo + 1f) / 2f);

        nivelDia = Mathf.SmoothStep(0f, 1f, valor);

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
