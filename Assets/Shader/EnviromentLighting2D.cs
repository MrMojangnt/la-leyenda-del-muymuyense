using UnityEngine;
using UnityEngine.Rendering;

public class EnviromentLightng2D : MonoBehaviour
{
    public enum TipoClima
    {
        Despejado,
        Nublado,
        Lluvioso,
        Tormenta,
        Niebla

    }

    [Header("Referencias")]
    [SerializeField] private DayNightController cicloDiaNoche;

    [Header("Configuracion de clima")]
    [SerializeField] private TipoClima climaActual = TipoClima.Despejado;

    [SerializeField, Range(0f, 1f)]
    private float intensidadClima = 0.5f;

    [Header("Efectos ambientales")]
    [SerializeField] private ParticleSystem lluvia;
    [SerializeField] private ParticleSystem niebla;
    [SerializeField] private ParticleSystem polvo;
    [SerializeField] private ParticleSystem luciernagas;

    [Header("Intensidad de particulas")]
    [SerializeField] private float cantidadLluvia = 100f;
    [SerializeField] private float cantidadNiebla = 15f;
    [SerializeField] private float cantidadLuciernagas = 8f;

    [Header("Transiciones")]
    [SerializeField] private float velocidadTransicion = 2f;

    [Header("Colores ambientales")]
    [SerializeField] private Color colorDia = 
      new Color(1f, 0.95f, 0.82f);

    [SerializeField] private Color colorTormenta =
       new Color(0.45f, 0.48f, 0.60f);
    
    [Header("Overlay ambiental opcional")]
    [SerializeField] private SpriteRenderer overlayAmbiental;

    [SerializeField, Range(0f, 1f)]
    private float opacidadNiebla = 0.25f;

    private float nivelDia;
    private float intensidadLluviaActual;
    private float intensidadNieblaActual;

    private float intensidadPolvoActual;

    private float intensidadLuciernagasActual;

    private float objetivoLluvia;
    private float objetivoNiebla;
    private float objetivoPolvo;
    private float objetivoLuciernagas;

    private void Start()
    {
       if (cicloDiaNoche == null)
        {
            Debug.LogWarning(
                "EnviromentLighting2D: Asigna DayNightController en el Inspector."
            );
        } 
    }
}