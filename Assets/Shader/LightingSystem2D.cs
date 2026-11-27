using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightingSystem2D : MonoBehaviour
{
    [Header("Configuracion del dia y noche")]
    [SerializeField] private float duracionCiclo = 300f;
    [SerializeField, Range(0f, 1f)]
    private float horaInicial = 0.5f;

    [Header("Iluminacion ambiental")]
    [SerializeField] private float intensidadDia = 0.9f;
    [SerializeField] private float intensidadNoche = 0.12f;

    [Header("Luz del jugador")]
    [SerializeField] private float radioJugador = 4f;
    [SerializeField] private float intensidadJugador = 1.2f;

    private Light2D luzGlobal;
    private Light2D luzJugador;
    private Transform jugador;

    private float horaActual;

    private Color colorDia = new Color(1f, 0.95f, 0.82f);
    private Color colorNoche = new Color(0.20f, 0.25f, 0.48f);
    
    private void Start()
    {
        horaActual = horaInicial;

        CrearLuzGlobal();
        BuscarJugador();
        ActualizarIluminacion();
    }
    private void Udpate()
    {
        if (duracionCiclo > 0f)
        {
            horaActual += Time.deltaTime / duracionCiclo;

            if (horaActual > 1f)
                horaActual -= 1f;
        }

        ActualizarIluminacion();
        ActualizarLuzJugador();
    }

    private void CrearLuzGlobal()
    {
        GameObject objetoLuz = new GameObject("Luz Global 2D");
        objetoLuz.transform.SetParent(transform);

        luzGlobal = objetoLuz.AddComponent<Light2D>();

        luzGlobal.lightType = Light2D.LightType.Global;
        luzGlobal.intensity = intensidadDia;
        luzGlobal.color = colorDia;
    }

    private void BuscarJugador()
    {
        GameObject objetoJugador = GameObject.Find("Personaje");

        if (objetoJugador == null)
        {
            Debug.LogWarning(
                "No se encontro el objeto Personaje"
            );
            return;
        }
        jugador = objetoJugador.transform;

        GameObject objetoLuz = new GameObject("Luz del jugador");

        objetoLuz.transform.SetParent(jugador);
        objetoLuz.transform.localPosition = Vector3.zero;

        luzJugador = objetoLuz.AddComponent<Light2D>();

        luzJugador.lightType = Light2D.LightType.Point;
        luzJugador.pointLightOuterRadius = radioJugador;
        luzJugador.intensity = 0f;
        luzJugador.color = new Color(1f, 0.85f, 0.58f);
    }

    private void ActualizarIluminacion()
    {
        if(luzGlobal == null)
        return;

        float ciclo = Mathf.Sin(
            (horaActual - 0.25f) * Mathf.PI * 2f
        );

        float nivelDia = Mathf.Clamp01(
            (ciclo + 1f) / 2f
        );

        float intensidad = Mathf.Lerp(
            intensidadNoche,
            intensidadDia,
            nivelDia
        );
        Color color = Color.Lerp(
            colorNoche,
            colorDia,
            nivelDia
        );
        luzGlobal.intensity = intensidad;
        luzGlobal.color = color;

        if (luzJugador != null)
        {
            luzJugador.intensity = Mathf.Lerp(
                intensidadJugador,
                0f,
                nivelDia
            );
        }
    }

    private void ActualizarLuzJugador()
    {
        if (jugador == null || luzJugador == null)
           return;

        luzJugador.transform.position = jugador.position;
    }
}