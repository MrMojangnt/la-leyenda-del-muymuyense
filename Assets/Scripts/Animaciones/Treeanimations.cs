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

    private const int ANCHO_HOJA = 576;
    private const int ALTO_FOTOGRAMA = 80;
    private const int TOTAL_FOTOGRAMAS = 13;

    private readonly int[] posicionesX =
    {
        0,64,128,176,256,320,360,448,512
    };

    private readonly int[] anchos =
    {
        64, 64 , 48, 80, 64, 40, 88, 64, 64
    };

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        if(hojaArboles == null)
        {
            Debug.LogError(
                "TreeSpriteAnimation2D: Falta asignar la hoja de arboles.",
                this
            );
            enabled = false;
            return;

        
        }
        if (hojaArboles.width != ANCHO_HOJA ||
        hojaArboles.height != ALTO_FOTOGRAMA * TOTAL_FOTOGRAMAS)
        {
            Debug.LogError(
                "La hoja de arboles debe medir 576 x 1040.",
                this
            );
            enabled = false;
            return;
        }
        if (tipoArbol < 0 || tipoArbol >= posicionesX.Length)
        {
            Debug.LogError("Tipo de arbol no valido.", this);
            enabled = false;
            return;
        }
        CrearFotogramas();

        fotogramaActual = Random.Range(0, TOTAL_FOTOGRAMAS);
        
        spriteRenderer.sprite = fotogramas[fotogramaActual];
        
        if (fotogramasPorSegundo > 0f)
        {
            float intervalo = 1f / fotogramasPorSegundo;

            temporizador = Random.Range(0f, intervalo);
        }
        else
        {
            temporizador = 0f;
        }
    }
    private void Update()
    {
        if (!animacionActiva || fotogramas == null)
        return;

        if (fotogramasPorSegundo <= 0f)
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

    private void CrearFotogramas()
    {
        fotogramas = new Sprite[TOTAL_FOTOGRAMAS];
         
         int x = posicionesX[tipoArbol];
         int ancho = anchos[tipoArbol];

         for (int i = 0; i < TOTAL_FOTOGRAMAS; i++)
        {
            int y = hojaArboles.height -
            ((i + 1) * ALTO_FOTOGRAMA);

            Rect region = new Rect(
                x,
                y,
                ancho,
                ALTO_FOTOGRAMA
            );
            fotogramas[i] = Sprite.Create(
                hojaArboles,
                region,
                new Vector2(0.5f, 0.5f),
                pixelesPorUnidad,
                0,
                SpriteMeshType.FullRect
            );
        }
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
    public void ActivarAnimacion(bool activar)
    {
        animacionActiva = activar;
    }

    public void CambiarVelocidad(float velocidad)
    {
        fotogramasPorSegundo = Mathf.Max(0f, velocidad);
    }
    public void CambiarTipoArbol(int nuevoTipo)
    {
        if (nuevoTipo < 0 || nuevoTipo >= posicionesX.Length)
        return;

        tipoArbol = nuevoTipo;

        if (hojaArboles != null && spriteRenderer != null)
        {
            LiberarFotogramas();
            CrearFotogramas();

            fotogramaActual = 0;
            spriteRenderer.sprite = fotogramas[0];
        }
    }

    private void LiberarFotogramas()
    {
        if (fotogramas == null)
        return;

        foreach (Sprite sprite in fotogramas)
        {
            if (sprite != null)
            Destroy(sprite);
        }
        fotogramas = null;
    }
    private void OnDestroy()
    {
        LiberarFotogramas();
    }
}
