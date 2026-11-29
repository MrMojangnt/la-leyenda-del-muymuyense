using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;
using UnityEditor.Localization.Plugins.XLIFF.V20;

public class ShadowController2D : MonoBehaviour
{
    [Header("REFERENCIAS")]
    [SerializeField] private DayNightController cicloDiaNoche;
    [SerializeField] private bool buscarAutomaticamente = true;

    [Header("CONTROL GENERAL")]
    [SerializeField] private bool sombrasActivas = true;
    [SerializeField] private bool incluirObjetosInactivos = true;
    [SerializeField] private bool controlarLuces = true;

    [Header("INTENSIDAD DE SOMBRAS")]
    [SerializeField, Range(0f, 1f)]
    private float intensidadGlobal = 1f;

    [SerializeField, Range(0f, 1f)]
    private float intensidadDia = 0.65f;

    [SerializeField, Range(0f, 1f)]
    private float intensidadNoche = 1f;

    [Header("TRANSCIONES")]
    [SerializeField] private bool transicionesSuaves = true;

    [SerializeField, Min(0.01f)]
    private float velocidadTransicion = 2f;

    [Header("ACTUALIZACION AUTOMATICA")]
    [SerializeField] private bool detectarNuevosObjetos = true;

    [SerializeField, Min(0.1f)]
    private float intervaloBusqueda = 2f;

    private ShadowCaster2D[] sombras;

    private readonly Dictionary<Light2D, float>
          intensidadesOriginales = new Dictionary<Light2D, float>();
    private readonly HashSet<Light2D>
         lucesRegistradas = new HashSet<Light2D>();
    private float tiempoBusqueda;

    private float intensidadActual = 1f;

    private float objetivoIntensidad = 1f;

    private float factorNoche; 

    public bool SombrasActivas => sombrasActivas;

    public float IntensidadActual => intensidadActual;

    public int CantidadSombras =>
       sombras != null ? sombras.Length : 0;

    public int CantidadLuces => lucesRegistradas.Count;

    private void Awake()
    {
        if (buscarAutomaticamente)
        {
            BuscarRefencias();
        }

        intensidadActual = intensidadGlobal;
    }
    private void Start()
    {
        if (cicloDiaNoche == null)
        {
            cicloDiaNoche =
            FindAnyObjectByType<DayNightController>();
        }
        ActualizarIntensidadObjetivo();
        AplicarSombras();
    }

    private void Update()
    {
        ActualizarBusqueda();
        ActualizarCicloDiaNoche();
        ActualizarTransicion();
        ActualizarLuces();
    }

    public void BuscarRefencias()
    {
        sombras = FindObjectsByType<ShadowCaster2D>(
            FindObjectsInactive.Include
        );

        Light2D[] lucesEncontradas =
         FindObjectsByType<Light2D>(
            FindObjectsInactive.Exclude
         );

        foreach (Light2D luz in lucesEncontradas)
        {
            if (luz == null)
               continue;
            if (luz.lightType == Light2D.LightType.Global)
               continue;

            if (!intensidadesOriginales.ContainsKey(luz))
            {
                intensidadesOriginales.Add(
                    luz,
                    luz.shadowIntensity
                );
            }
        };
        AplicarSombras();
        Debug.Log(
            "[Sombras] Emisores encontrados: " +
            sombras.Length +
            " | Luces registradas:" +
            intensidadesOriginales.Count 
        );
    }


    private void ActualizarBusqueda()
    {
        if (!detectarNuevosObjetos)
           return;
        tiempoBusqueda += Time.deltaTime;

        if ( tiempoBusqueda >= intervaloBusqueda)
        {
            tiempoBusqueda = 0f;
            BuscarRefencias();
        }
    }

    private void ActualizarCicloDiaNoche()
    {
        if (cicloDiaNoche == null)
        {
            factorNoche = 0f;
        }
        else
        {
            float hora = cicloDiaNoche.HoraActual;

            float ciclo = Mathf.Sin(
                (hora - 0.25f) * Mathf.PI * 2f
            );

            float nivelDia = Mathf.Clamp01(
                (ciclo + 1f) * 0.5f
            );

            factorNoche = 1f - nivelDia;
        } 
        ActualizarIntensidadObjetivo();
    }
    private void ActualizarIntensidadObjetivo()
    {
        float intensidadHorario = Mathf.Lerp(
            intensidadDia,
            intensidadNoche,
            factorNoche
        );

        objetivoIntensidad = Mathf.Clamp01(
            intensidadGlobal * intensidadHorario
        );
    }

    private void ActualizarTransicion()
    {
        if (!transicionesSuaves)
        {
            intensidadActual = objetivoIntensidad;
            return;
        }

        intensidadActual = Mathf.MoveTowards(
            intensidadActual,
            objetivoIntensidad,
            velocidadTransicion * Time.deltaTime
        );
    }
    private void ActualizarLuces()
    {
      if (!controlarLuces)
      return;

      foreach (var entrada in intensidadesOriginales)
        {
            Light2D luz = entrada.Key;

            if (luz == null)
             continue;

            if (!luz.gameObject.activeInHierarchy)
               continue;
            float intensidadFinal = sombrasActivas
            ? entrada.Value * intensidadActual
            : 0f;

            luz.shadowIntensity = Mathf.Clamp01(
                intensidadFinal
            );
        }
    }
   public void ActivarSombras(bool activar)
    {
        sombrasActivas = activar;

        AplicarSombras();
        ActualizarLuces();
    } 
    private void AplicarSombras()
    {
        if (sombras != null)
            return;
        foreach (ShadowCaster2D sombra in sombras)
        {
            if (sombra != null)
                sombra.enabled = sombrasActivas;
        }
    }
    public void EstablecerIntensidad(float intensidad)
    {
        intensidadGlobal = Mathf.Clamp01(intensidad);
        ActualizarIntensidadObjetivo();
    }
    public void EstablecerIntensidadDia(float intensidad)
    {
        intensidadDia = Mathf.Clamp01(intensidad);
        ActualizarIntensidadObjetivo();
    }
    public void EstablecerIntensidadNoche(float intensidad)
    {
        intensidadNoche = Mathf.Clamp01(intensidad);
        ActualizarIntensidadObjetivo();
    }

    public void EstablecerIntensidadDeLuz(
        Light2D luz,
        float intensidad
    )
    {
        if (luz == null)
            return;

        if (luz.lightType == Light2D.LightType.Global)
        return;

        float valor = Mathf.Clamp01(intensidad);

        if (intensidadesOriginales.ContainsKey(luz))
        {
            intensidadesOriginales[luz] = valor;
        }
        else
        {
            intensidadesOriginales.Add(luz, valor);
        }
        ActualizarLuces();
    }

    private void OnDisable()
    {
        foreach (var entrada in intensidadesOriginales)
        {
            if (entrada.Key != null)
            {
                entrada.Key.shadowIntensity = entrada.Value;
            }
        }
    }
}