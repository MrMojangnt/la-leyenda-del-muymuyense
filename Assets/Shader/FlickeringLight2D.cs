using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlickeringLight2D : MonoBehaviour
{
    [Header("Configuracion de luz")]
    [SerializeField] private float radio = 3f;
    [SerializeField, Range(0f, 1f)] private float radioInternoRelativo = 0.2f;
    [SerializeField, Range(0f, 1f)] private float suavidadBorde = 0.6f;
    [SerializeField] private float intensidad = 1.2f;
    [SerializeField] private Color colorLuz = new Color(1f, 0.55f, 0.2f);

    [Header("Parpedeo")]
    [SerializeField] private float velocidad = 3f;
    [SerializeField, Range(0f, 1f)] private float variacion = 0.2f;
    [SerializeField, Range(0f, 0.3f)] private float variacionRadio = 0.05f;

    [Header("Dia y noche")]
    [SerializeField] private bool soloDeNoche = true;
    [SerializeField, Range(0f, 1f)] private float intensidadDeDia = 0.1f;
    [SerializeField] private float velocidadTransicion = 1.5f;

    private Light2D luz;
    private DayNightController ciclo;
    private float semilla;
    private float escalaActual = 1f;

    private void Awake()
    {
        semilla = Random.Range(0f, 1000f);

        luz = GetComponent<Light2D>();
        if (luz == null)
            luz = gameObject.AddComponent<Light2D>();

        luz.lightType = Light2D.LightType.Point;
        luz.color = colorLuz;
        luz.pointLightOuterRadius = radio;
        luz.pointLightInnerRadius = radio * radioInternoRelativo;
        luz.falloffIntensity = suavidadBorde;

        ciclo = FindAnyObjectByType<DayNightController>();
    }
    private void Udpate()
    {
        if (luz == null)
        return;

        if (ciclo == null)
        ciclo = FindAnyObjectByType<DayNightController>();

        float escalaObjetivo = 1f;
        if (soloDeNoche && ciclo != null)
        {
            float factorNoche = 1f - ciclo.NivelDia;
            escalaObjetivo = Mathf.Lerp(intensidadDeDia, 1f, factorNoche);
        }
        escalaActual = Mathf.MoveTowards(
            escalaActual,
            escalaObjetivo,
            velocidadTransicion * Time.deltaTime
        );
        float ruido = Mathf.PerlinNoise(semilla, Time.time * velocidad);

        float factor = Mathf.Lerp(1f - variacion, 1f + variacion, ruido);
        luz.intensity = intensidad * factor * escalaActual;

        float factorRadio = Mathf.Lerp(1f - variacion, 1f + variacion, ruido);
        luz.pointLightOuterRadius = radio * factorRadio;
    }
}

