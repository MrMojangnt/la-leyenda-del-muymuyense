using UnityEngine;
using UnityEngine.UI;

public class BarraResistencia : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Resistencia fuente;
    [SerializeField] Transform seguir;

    [SerializeField] Camera camara;

    [Header("Posicion")]
    [SerializeField] bool sobreElJugador = true;
    [SerializeField] Vector2 desplazamientoMundo = new Vector2(0f, 1.6f);
    [SerializeField] Vector2 posicionPantalla = new Vector2(40f, 40f);

    [Header("Tamaño (referencias 1920x1080)")]
    [SerializeField] Vector2 tamano = new Vector2(90f, 10f);
    [SerializeField] float borde = 2f;

    [Header("Colores")]
    [SerializeField] Color colorFondo = new Color(0f, 0f, 0f, 0.7f);
    [SerializeField] Color colorRechazo = new Color(0.8f, 0.1f, 0.1f, 0.9f);
    [SerializeField] Color colorLleno = new Color(0.35f, 0.85f, 0.4f, 1f);
    [SerializeField] Color colorMedio = new Color(0.95f, 0.8f, 0.25f, 1f);
    [SerializeField] Color colorBajo = new Color(0.9f, 0.3f, 0.25f, 1f);
    [SerializeField] Color colorAgotado = new Color(0.55f, 0.55f, 0.65f, 1f);
    [SerializeField] Color colorMarca = new Color(1f, 1f, 1f, 0.85f);

    [Header("Comportamiento")]
    [SerializeField] bool ocultarCuandoLleno = true;
    [SerializeField] float segundosAntesDeOcultar = 1.2f;
    [SerializeField] float velocidadFade = 5f;
    [SerializeField] float suavizadoRelleno = 12f;
    [SerializeField] float frecuenciaParpadeo = 7f;
    [SerializeField] int ordenCanvas = 60;

    Canvas canvas;
    RectTransform panel;
    CanvasGroup grupo;
    Image fondo;
    Image relleno;
    Image marca;
    Texture2D textura;
    Sprite sprite;

    float mostrado = 1f;
    float ultimoCambio;
    float flash;
    bool enlazado;

    void Start()
    {
        Construir();
        ultimoCambio = Time.unscaledTime;
    }
    void OnDestroy()
    {
        Desenlazar();
        if (canvas != null) Destroy(canvas.gameObject);
        if (sprite != null) Destroy(sprite);
        if (textura != null) Destroy(textura);
    }

    void Construir()
    {
        textura = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        textura.SetPixel(0, 0, Color.white);
        textura.filterMode = FilterMode.Point;
        textura.Apply();
        sprite = Sprite.Create(textura, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);

        GameObject goCanvas = new GameObject("BarraResistenciaCanvas");
        canvas = goCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = ordenCanvas;

        CanvasScaler escalador = goCanvas.AddComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080);
        escalador.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        escalador.matchWidthOrHeight = 0.5f;

        panel = CrearRect("Panel", goCanvas.transform);
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.zero;
        panel.pivot = new Vector2(0.5f, 0.5f);
        panel.sizeDelta = tamano;

        grupo = panel.gameObject.AddComponent<CanvasGroup>();
        grupo.interactable = false;
        grupo.blocksRaycasts = false;
        grupo.alpha = 0f;

        fondo = CrearImagen("Fondo", panel, colorFondo);
        Estirar(fondo.rectTransform, 0f);

        relleno = CrearImagen("Relleno", panel, colorLleno);
        Estirar(relleno.rectTransform, borde);
        relleno.type = Image.Type.Filled;
        relleno.fillMethod = Image.FillMethod.Horizontal;
        relleno.fillOrigin = 0;
        relleno.fillAmount = 1f;

        marca = CrearImagen("MarcaUmbral", panel, colorMarca);
        RectTransform rm = marca.rectTransform;
        rm.anchorMin = new Vector2(0.3f, 0f);
        rm.anchorMax = new Vector2(0.3f, 1f);
        rm.pivot = new Vector2(0.5f, 0.5f);
        rm.anchoredPosition = Vector2.zero;
        rm.sizeDelta = new Vector2(2f, 0f);
    }
    RectTransform CrearRect(string nombre, Transform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        return go.GetComponent<RectTransform>();
    }
    Image CrearImagen(string nombre, RectTransform padre, Color color)
    {
        RectTransform r = CrearRect(nombre, padre);
        Image im = r.gameObject.AddComponent<Image>();
        im.sprite = sprite;
        im.color = color;
        im.raycastTarget = false;
        return im;
    }
    void Estirar(RectTransform r, float margen)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector3.one;
        r.offsetMin = new Vector2(margen, margen);
        r.offsetMax = new Vector2(-margen, -margen);
    }

    void Enlazar()
    {
        if (fuente == null || enlazado) return;

        fuente.OnCambio += AlCambiar;
        fuente.OnAgotado += AlAgotarse;
        fuente.OnRecuperado += AlRecuperarse;
        fuente.OnIntentoRechazado += AlRechazar;
        enlazado = true;

        mostrado = fuente.Porcentaje;

        RectTransform rm = marca.rectTransform;
        float u = Mathf.Clamp01(fuente.UmbralRecuperacion);
        rm.anchorMin = new Vector2(u, 0f);
        rm.anchorMax = new Vector2(u, 1f);
    }

    void Desenlazar()
    {
        if (fuente == null || !enlazado) return;

        fuente.OnCambio -= AlCambiar;
        fuente.OnAgotado -= AlAgotarse;
        fuente.OnRecuperado -= AlRecuperarse;
        fuente.OnIntentoRechazado -= AlRechazar;
        enlazado = false;
    }
    void AlCambiar(float actual, float maxima) { ultimoCambio = Time.unscaledTime; }
    void AlAgotarse() { ultimoCambio = Time.unscaledTime; flash = 1f; }
    void AlRecuperarse() { ultimoCambio = Time.unscaledTime; }
    void AlRechazar() { ultimoCambio = Time.unscaledTime; flash = 1f; }

    void LateUpdate()
    {
        if (panel == null) return;

        if (fuente == null)
        {
            fuente = Resistencia.Instancia;
            if (fuente == null) return;
        }
        if (!enlazado) Enlazar();
        if (camara == null) camara = Camera.main;

        float dt = Time.unscaledDeltaTime;
        float p = fuente.Porcentaje;

        mostrado = Mathf.Lerp(mostrado, p, 1f - Mathf.Exp(-suavizadoRelleno * dt));
        relleno.fillAmount = mostrado;
        relleno.color = ColorPara(p);

        flash = Mathf.MoveTowards(flash, 0f, dt * 3f);
        fondo.color = Color.Lerp(colorFondo, colorRechazo, flash);

        marca.color = new Color(colorMarca.r, colorMarca.g, colorMarca.b, fuente.Agotado ? colorMarca.a : 0f);

        bool lleno = p >= 0.999f;
        bool visible = !ocultarCuandoLleno || !lleno || fuente.Agotado || (Time.unscaledTime - ultimoCambio) < segundosAntesDeOcultar;
        grupo.alpha = Mathf.MoveTowards(grupo.alpha, visible ? 1f : 0f, velocidadFade * dt);

        ColocarPanel();
    }
    Color ColorPara(float p)
    {
        if (fuente.Agotado)
        {
            float pulso = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * frecuenciaParpadeo);
            return Color.Lerp(colorAgotado, colorBajo, pulso);
        }
        if (p > 0.5f) return Color.Lerp(colorMedio, colorLleno, (p - 0.5f) * 2f);
        return Color.Lerp(colorBajo, colorMedio, p * 2f); 
    }
    void ColocarPanel()
    {
        if (sobreElJugador)
        {
            if (camara == null) return;

            Transform objetivo = seguir != null ? seguir : fuente.transform;
            Vector3 mundo = objetivo.position + (Vector3)desplazamientoMundo;
            Vector3 pantalla = camara.WorldToScreenPoint(mundo);

            Vector2 pos = new Vector2(Mathf.Round(pantalla.x), Mathf.Round(pantalla.y));
            panel.anchoredPosition = pos / Mathf.Max(0.01f, canvas.scaleFactor);
        }
        else
        {
            panel.anchoredPosition = posicionPantalla + tamano * 0.5f;
        }
    }
}
