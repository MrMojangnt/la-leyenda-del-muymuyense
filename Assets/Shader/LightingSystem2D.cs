using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor.Localization.Plugins.XLIFF.V20;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightingSystem2D : MonoBehaviour
{
    [Header("Referencia del jugador")]
    [SerializeField] private string nombreJugador = "Personaje";

    [Header("Luz del jugador")]
    [SerializeField] private float radioJugador = 4f;
    [SerializeField] private float intensidadJugador = 1.2f;

    [SerializeField] private Color colorLuzJugador = 
        new Color(1f, 0.85f, 0.58f);

    [Header("Comportamiento dia y noche")]
    [SerializeField, Range(0f, 1f)]
    private float intensidadDuranteDia = 0f;

    [SerializeField, Range(0f, 1f)]
    private float intensidadDuranteNoche = 1f;

    [SerializeField] private float velocidadTransicion = 2f;

    [Header("Configuracion")]
    [SerializeField] private bool buscarJugadorAutomaticamente = true;
    [SerializeField] private bool crearLuzAutomaticamente = true;

    private Light2D luzJugador;
    private Transform jugador;
    private DayNightController cicloDiaNoche;

    private float intensidadObjetivo;
    private bool luzActiva = true;

    private void Awake()
    {
        cicloDiaNoche = FindAnyObjectByType<DayNightController>();
    } 
    private void Start()
    {
        if (buscarJugadorAutomaticamente)
        {
            BuscarJugador();
        }
        if (crearLuzAutomaticamente && jugador != null)
        {
            CrearLuzJugador();
        }
        ActualizarIntensidadObjetivo();
    }

    private void Udpate()
    {
        ActualizarReferenciaCiclo();
        ActualizarIntensidadObjetivo();
        ActualizarTransicion();
        ActualizarLuzJugador();
    }

    private void BuscarJugador()
    {
        GameObject objetoJugador = GameObject.Find(nombreJugador);

        if(objetoJugador == null)
        {
            Debug.LogWarning(
                "LightingSystem2D: No se encontró el jugador:" +
                nombreJugador
            );
            return;
        }
        jugador = objetoJugador.transform;
    }
    private void CrearLuzJugador()
    {
        if(jugador == null)
        return;

        Transform luzExistente = jugador.Find("luz del jugador");

        if (luzExistente != null)
        {
            luzJugador = luzExistente.GetComponent<Light2D>();
        }

        if (luzJugador == null)
        {
            GameObject objetoLuz = new GameObject("Luz del jugador");

            objetoLuz.transform.SetParent(jugador);
            objetoLuz.transform.localPosition = Vector3.zero;

            luzJugador = objetoLuz.AddComponent<Light2D>();
        }

        luzJugador.lightType = Light2D.LightType.Point;
        luzJugador.pointLightOuterRadius = radioJugador;
        luzJugador.intensity = 0f;
        luzJugador.color = colorLuzJugador;
    }

    private void ActualizarReferenciaCiclo()
    {
        if (cicloDiaNoche == null)
        {
            cicloDiaNoche =
               FindAnyObjectByType<DayNightController>();
        }
    }
    private void ActualizarIntensidadObjetivo()
    {
        if (!luzActiva)
        {
            intensidadObjetivo = intensidadJugador;
            return;
        }
        float nivelDia = ObtenerNivelDia();
        float factorNoche = 1f - nivelDia;

        float intensidadRelativa = Mathf.Lerp(
            intensidadDuranteDia,
            intensidadDuranteNoche,
            factorNoche
        );
        intensidadObjetivo =
          intensidadJugador * intensidadRelativa;
    }

    private float ObtenerNivelDia()
    {
        //se utiliza la intensidad de la luz global como
        //referencia indirecta del ciclo dia/noche.
        //Este metodo se sustituira por una propiedad directa

        return 0.5f;
    }
    private void ActualizarTransicion()
    {
        if(luzJugador == null)
        return;

        luzJugador.intensity = Mathf.MoveTowards(
            luzJugador.intensity,
            intensidadObjetivo,
            velocidadTransicion * Time.deltaTime
        );
    }
    private void ActualizarLuzJugador()
    {
        if(jugador == null || luzJugador == null)
        return;

        luzJugador.transform.position = jugador.position;
    }
    public void CambiarRadio(float nuevoRadio)
    {
        radioJugador = Mathf.Max(0f, nuevoRadio);

        if (luzJugador != null)
        {
            luzJugador.pointLightOuterRadius = radioJugador;
        }
        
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
        {
            luzJugador.color = colorLuzJugador;
        }
    }

    public Light2D ObtenerLuzJugador()
    {
        return luzJugador;
    }
    

}