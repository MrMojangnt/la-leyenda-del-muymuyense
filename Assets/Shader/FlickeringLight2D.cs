using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlickeringLight2D : MonoBehaviour
{
    [Header("Configuracion de luz")]
    [SerializeField] private float radio = 3f;
    [SerializeField] private float intensidad = 1.2f;

    [Header("Parpadeo")]
    [SerializeField] private float velocidad = 3f;
    [SerializeField] private float variacion = 0.2f;

    [Header("Color")]
    [SerializeField] private Color colorLuz =
        new Color(1f, 0.55f, 0.2f);

    private Light2D luz;
    private float semilla;

    private void Awake()
    {
        semilla = Random.Range(0f, 1000f);

        luz = GetComponent<Light2D>();

        if (luz == null)
            luz = gameObject.AddComponent<Light2D>();

        luz.lightType = Light2D.LightType.Point;
        luz.pointLightOuterRadius = radio;
        luz.color = colorLuz;
        luz.intensity = intensidad;
    }

    private void Update()
    {
        if (luz == null)
            return;
        
        float ruido = Mathf.PerlinNoise(
            semilla,
            Time.time * velocidad
        );

        float factor = Mathf.Lerp(
            1f - variacion,
            1f + variacion,
            ruido
        );
        luz.intensity = intensidad * factor;
    }
}
