using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightingSystem2D : MonoBehaviour
{
    private const string NOMBRE_LUZ = "Luz del jugador";

    [Header("Referencia del jugador")]
    [SerializeField] private string nombreJugador = "Personaje";

    [Header("Luz del jugador")]
    [SerializeField] private float radioJugador = 4f;
    [SerializeField, Range(0f, 1f)] private float radioInternoRelativo = 0.25f;
    [SerializeField, Range(0f, 1f)] private float suavidadBorde = 0.6f;
    [SerializeField] private float intensidadJugador = 1.2f;
    [SerializeField] private Color colorLuzJugador =
      new Color (1f, 0.85f, 0.58f);

    [Header("Comportamiento dia y noche")]
    [SerializeField, Range(0f, 1f)]
    private float intensidadDuranteDia = 0.15f;

    [SerializeField, Range(0f, 1f)]
    private float intensidadDuranteNoche = 1f;

    [SerializeField] private float velocidadTransicion = 2f;

    [Header("Configuracion")]
    [SerializeField] private bool buscarJugadorAutomaticamente = true;
    [SerializeField] private bool crearLuzAutomaticamente = true;
    [SerializeField] private bool luzActiva = true;

    private Light2D luzJugador;
    private Transform jugador;
    private DayNightController cicloDiaNoche;
    private float intensidadObjetivo;

    private void Awake()
    {
        cicloDiaNoche = FindAnyObjectByType<DayNightController>();
    }
    private void Start()
    {
        if (buscarJugadorAutomaticamente)
        BuscarJugador();

        if (crearLuzAutomaticamente && jugador != null)
        CrearLuzJugador();

        ActualizarIntensidadObjetivo();

        if(luzJugador != null)
        luzJugador.intensity = intensidadObjetivo;
    }

    private void Update()
    {
        ActualizarReferenciaCiclo();
        ActualizarIntensidadObjetivo();
        ActualizarTransicion();
    }
    private void BuscarJugador()
    {
        GameObject objetoJugador = GameObject.Find(nombreJugador);

        if (objetoJugador == null)
        {
            Debug.LogWarning(
                "LightingSystem2D: No se encontró el Jugador: " + nombreJugador
            );
            return;
        }
        jugador = objetoJugador.transform;
    }
    private void CrearLuzJugador()
    {
        if (jugador == null)
        return;

        Transform luzExistente = jugador.Find(NOMBRE_LUZ);

        if (luzExistente != null)
        luzJugador = luzExistente.GetComponent<Light2D>();

        if (luzJugador == null)
        {
            GameObject objetoLuz = new GameObject(NOMBRE_LUZ);
            objetoLuz.transform.SetParent(jugador);
            objetoLuz.transform.localPosition = Vector3.zero;
            luzJugador = objetoLuz.AddComponent<Light2D>();
        }
        luzJugador.lightType = Light2D.LightType.Point;
        luzJugador.color = colorLuzJugador;
        luzJugador.intensity = 0f;
        AplicarForma();
    }
    private void AplicarForma()
    {
        if (luzJugador == null)
        return;

        luzJugador.pointLightOuterRadius = radioJugador;
        luzJugador.pointLightInnerRadius = radioJugador * radioInternoRelativo;
        luzJugador.falloffIntensity = suavidadBorde;
    }
    private void ActualizarReferenciaCiclo()
    {
        if (cicloDiaNoche == null)
            cicloDiaNoche = FindAnyObjectByType<DayNightController>();
    }
    private void ActualizarIntensidadObjetivo()
    {
        if (!luzActiva)
        {
            intensidadObjetivo = 0f;
            return;
        }
        float nivelDia = ObtenerNivelDia();
        float factorNoche = 1f - nivelDia;

        float intensidadRelativa = Mathf.Lerp(
            intensidadDuranteDia,
            intensidadDuranteNoche,
            factorNoche
        );
        intensidadObjetivo = intensidadJugador * intensidadRelativa;
    }
    private float ObtenerNivelDia()
    {
        if (cicloDiaNoche == null)
            return 0f;
        
        return cicloDiaNoche.NivelDia;
    }
    private void ActualizarTransicion()
    {
        if (luzJugador == null)
            return;

        luzJugador.intensity = Mathf.MoveTowards(
            luzJugador.intensity,
            intensidadObjetivo,
            velocidadTransicion * Time.deltaTime
        );
    }
    public void CambiarRadio(float nuevoRadio)
    {
        radioJugador = Mathf.Max(0f, nuevoRadio);
        AplicarForma();
    }
    public void CambiarIntensidad(float nuevaIntensidad)
    {
        intensidadJugador = Mathf.Max(0f, nuevaIntensidad);
        ActualizarIntensidadObjetivo();
    }
    public void CambiarColor(Color nuevoColor)
    {
        colorLuzJugador = nuevoColor;

        if (luzJugador != null)
        luzJugador.color = colorLuzJugador;
    }
    public void ActivarLuz(bool activa)
    {
        luzActiva = activa;
    }
    public Light2D ObtenerLuzJugador()
    {
        return luzJugador;
    }
}