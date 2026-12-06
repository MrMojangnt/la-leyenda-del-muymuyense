using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ValidadorLuzSolNoche : MonoBehaviour
{
    [Header("Luces a vigilar")]
    [SerializeField] private Light2D luzSol;
    [SerializeField] private Light2D luzGlobal;

    [Header("Umbrales esperados de noche")]

    [Tooltip("Intensidad maxima aceptable para el Sol durante la noche.")]
    [SerializeField, Range(0f, 2f)]
    private float maxIntensidadGlobalDeNoche = 0.35f;

    [Tooltip("Intensidad máxima de la luz global para detectar la noche.")]
    [SerializeField, Range(0f, 2f)]
    private float maxIntensidadSolDeNoche = 0.35f;

    [Header("Configuracion del reporte")]

    [Tooltip("Segundos entre cada reporte en consola.")]
    [SerializeField, Range(0.5f, 10f)]
    private float intervaloReporte = 2f;

    [Header("Estado actual (solo lectura)")]

    [SerializeField] private bool esDeNocheDetectado;
    [SerializeField] private bool solIluminaDemasiadoDeNoche;
    [SerializeField] private float intensidadActualSol;
    [SerializeField] private float intensidadActualGlobal;
    [SerializeField] private string resumenDiagnostico = "Sin ejecutar";
    

    private float temporizador;

    private void Awake()
    {
        BuscarReferenciasAutomaticas();
    }

    private void Reset()
    {
        BuscarReferenciasAutomaticas();
    }
    
    private void Update()
    {
        if(!Application.isPlaying)
        return;

        temporizador += Time.deltaTime;

        if (temporizador >= intervaloReporte)
        {
            temporizador = 0f;
            EvaluarLuces();
        }
    }
    
    [ContextMenu("Evaluar luces ahora")]

    public void EvaluarLuces()
    {
        BuscarReferenciasAutomaticas();

        intensidadActualSol = luzSol != null
        ? luzSol.intensity
        : -1f;

        intensidadActualGlobal = luzGlobal != null
        ? luzGlobal.intensity
        : -1f;

        esDeNocheDetectado = 
        luzGlobal != null &&
        luzGlobal.enabled &&
        luzGlobal.gameObject.activeInHierarchy &&
        intensidadActualGlobal <= maxIntensidadGlobalDeNoche;

        bool solActivo = 
        luzSol != null &&
        luzSol.enabled &&
        luzSol.gameObject.activeInHierarchy;

        solIluminaDemasiadoDeNoche =
        esDeNocheDetectado &&
        solActivo &&
        intensidadActualSol > maxIntensidadSolDeNoche;

        List<string> lucesAltas = new List<string>();

        Light2D[] todasLasLuces = 
            FindObjectsByType<Light2D>();
        
        foreach (Light2D luz in todasLasLuces)
        {
            if (luz == null ||
            !luz.enabled ||
            !luz.gameObject.activeInHierarchy)
            {
                continue;
            }
            float limite = luz == luzGlobal
            ? maxIntensidadGlobalDeNoche
            : maxIntensidadSolDeNoche;

            if (esDeNocheDetectado && luz.intensity > limite)
            {
                lucesAltas.Add(
                    luz.gameObject.name +
                    " (intensidad = " + 
                    luz.intensity.ToString("F2") +
                    ")"
                );
            }
        }
    
    StringBuilder sb = new StringBuilder();

    string estadoSol = luzSol != null
    ? intensidadActualSol.ToString("F2")
    : "NO ENCONTRADO";

    string estadoGlobal = luzGlobal != null
    ? intensidadActualGlobal.ToString("F2")
    : "NO ENCONTRADO";

    sb.Append("Noche: " + esDeNocheDetectado);
    sb.Append(" | Sol: " + estadoSol);
    sb.Append(" | Global: " + estadoGlobal);

    if (lucesAltas.Count > 0)
    {
        sb.Append(" | LUCES ALTAS DE NOCHE: ");
        sb.Append(string.Join(", ", lucesAltas));
    } 

    resumenDiagnostico = sb.ToString();

    if (solIluminaDemasiadoDeNoche || lucesAltas.Count > 0)
        {
            Debug.LogWarning(
                "[ValidadorLuzSolNoche]" + resumenDiagnostico,
                this
            );
        }
        else
        {
            Debug.Log(
                "[ValidadorLuzSolNoche]" + resumenDiagnostico,
                this
            );
        }
    }
    private void BuscarReferenciasAutomaticas()
    {
        Light2D[] todasLasLuces = 
           FindObjectsByType<Light2D>();
        
        foreach (Light2D luz in todasLasLuces)
        {
            if (luz == null)
            continue;

            if (luzGlobal == null &&
               luz.lightType == Light2D.LightType.Global)
            {
                luzGlobal = luz;
            }
            if (luzSol == null)
            {
                string nombre = luz.gameObject.name.ToLower();
                
                if (nombre.Contains("Sol") ||
                    nombre.Contains("sun"))
                {
                    luzSol = luz;
                }
            }
        }
    }
}    