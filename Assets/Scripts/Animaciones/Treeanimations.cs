using UnityEditor.Localization.Plugins.XLIFF.V20;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class TreeSpriteAnimation2D : MonoBehaviour
{
    [Header("Sprite Sheet")]
    [SerializeField] private Texture2D hojaArboles;

    [Header("Variedad del arbol")]
    [SerializeField, Range(0, 8)]
    private int tipoArbol = 0;

    [Header("Animacion")]
    [SerializeField] private float fotogramasPorSegundo = 8f;
    [SerializeField] private bool animacionActiva = true;
    [SerializeField] private bool reproducirEnBucle = true;

    [Header("Configuracion")]
    [SerializeField] private float pixelesPorUnidad = 16f;

    private SpriteRenderer spriteRenderer;
    private Sprite[] fotogramas;

    private float temporizador;
    private int fotogramaActual;

    private const int TOTAL_FOTOGRAMAS = 13;

    private readonly int[] posicionesX = {0, 64, 128, 176, 256, 320, 360, 448, 512};
    private readonly int[] anchos = {64, 64, 48, 80, 64, 40, 88, 64, 64};

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        if (!Inicializar()) return;

        fotogramaActual = Random.Range(0, TOTAL_FOTOGRAMAS);
        spriteRenderer.sprite = fotogramas[fotogramaActual];

        if (fotogramaActual > 0f)
        {
            float intervalo = 1f / fotogramasPorSegundo;
            temporizador = Random.Range(0f, intervalo);
        }
    }
    private void OnValidate()
    {
        if (spriteRenderer == null)
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (hojaArboles != null && spriteRenderer != null)
        {
            LiberarFotogramas();
            if (CrearFotogramas())
            {
                spriteRenderer.sprite = fotogramas[0];
            }
        }
    }
    private bool Inicializar()
    {
        if (hojaArboles == null)
        {
            Debug.LogError("TreeSpriteAnimation2D: Falta asignar lo hoja de arboles.", this);
            enabled = false;
            return false;
        }
        if (tipoArbol < 0 || tipoArbol >= posicionesX.Length)
        {
            Debug.LogError("TreeSpriteAnimation2D: Tipo de arbol no valido.", this);
            enabled = false;
            return false;
        }
        if (!CrearFotogramas())
        {
             enabled = false;
             return false;
        }
        return true;
    }
    private void Update()
    {
        if (!animacionActiva || fotogramas == null || fotogramasPorSegundo <= 0f)
        return;

        temporizador += Time.deltaTime;
        float intervalo = 1f / fotogramasPorSegundo;

        while (temporizador >= intervalo)
        {
            temporizador -= intervalo;
            AvanzarFotograma();

            if (!animacionActiva)
            break;
        }
    }
    private bool CrearFotogramas()
    {
        float escalaX = hojaArboles.width / 576f;
        float altoFotograma = hojaArboles.height / (float)TOTAL_FOTOGRAMAS;

        int x  = Mathf.RoundToInt(posicionesX[tipoArbol] * escalaX);
        int ancho = Mathf.RoundToInt(anchos[tipoArbol] * escalaX);
        int alto = Mathf.RoundToInt(altoFotograma);

        if (x + ancho > hojaArboles.width || alto <= 0)
        {
            Debug.LogError($"TreeSpriteAnimation2D: Medidas invalidas en la textura ({hojaArboles.width}x{hojaArboles.height}). Cambia Max Size a 2048 en el importandor.", this);
            return false;
        }
        fotogramas = new Sprite[TOTAL_FOTOGRAMAS];

        for (int i = 0; i < TOTAL_FOTOGRAMAS; i++)
        {
            int y = hojaArboles.height - ((i + 1) * alto);
            y = Mathf.Max(0, y);

            Rect region = new Rect(x, y, ancho, alto);

            fotogramas[i] = Sprite.Create(
                hojaArboles,
                region,
                new Vector2(0.5f, 0f),
                pixelesPorUnidad,
                0,
                SpriteMeshType.FullRect
            );
        }
        return true;
    }
    private void AvanzarFotograma()
    {
        fotogramaActual++;

        if (fotogramaActual >= TOTAL_FOTOGRAMAS)
        {
            if (reproducirEnBucle)
            {
                fotogramaActual = 0;
            }
            else
            {
                fotogramaActual = TOTAL_FOTOGRAMAS - 1;
                animacionActiva = false;
            }
        }
        spriteRenderer.sprite = fotogramas[fotogramaActual];
    }
    public void ActivarAnimacion(bool activar) => animacionActiva = activar;
    public void CambiarVelocidad(float velocidad) => fotogramasPorSegundo = Mathf.Max(0f, velocidad);
    public void CambiarTipoArbol(int nuevoTipo)
    {
        if (nuevoTipo < 0 || nuevoTipo >= posicionesX.Length)
        return;

        tipoArbol = nuevoTipo;

        if (hojaArboles != null && spriteRenderer != null)
        {
            LiberarFotogramas();
            if (CrearFotogramas())
            {
                fotogramaActual = 0;
                spriteRenderer.sprite = fotogramas[0];
            }
        }
    }
    private void LiberarFotogramas()
    {
        if (fotogramas == null) return;

        foreach (Sprite sprite in fotogramas)
        {
            if (sprite != null)
            {
                if (Application.isPlaying)
                Destroy(sprite);
                else 
                DestroyImmediate(sprite);
            }
        }
        fotogramas = null;
    }
    private void OnDestroy()
    {
        LiberarFotogramas();
    }
}