using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[DefaultExecutionOrder(-59)]
public class AtmosferaManager : MonoBehaviour
{
    public static Transform Jugador {get; private set;}
    public static BiomaDatos Dominante {get; private set;}
    public static Color TinteLuz {get; private set;} = Color.white;
    public static float MultiplicadorLuz {get; private set; } = 1f;
    static SpriteRenderer spriteJugador;

    public static Vector2 PosicionJugador
    {
        get
        {
            if (Jugador == null) return Vector2.zero;
            if (spriteJugador != null) return spriteJugador.bounds.center;
            return Jugador.position;
        }
    }

    [Header("Referencias")]
    [SerializeField] Transform jugador;
    [SerializeField] BiomaDatos neutro;

    [SerializeField] Camera camera;

    [Header("Que controla")]
    [SerializeField] bool controlarColor = true;
    [SerializeField] bool controlarVineta = true;
    [SerializeField] bool controlarBloom = true;
    [SerializeField] bool usarNiebla = true;
    [SerializeField] int prioridadVoluman = 20;

    [Header("Niebla")]
    [SerializeField, Range(0f, 1f)] float nieblaMasAbajo = 0.5f;
    [SerializeField] int ordenNiebla = 100;

    struct Mezcla
    {
        public Color tinte, colorVineta, tintaBloom, niebla, tinteLuz;
        public float saturacion, contraste, exposicion, vineta, bloom, densidad, multLuz;

        public void Sumar(BiomaDatos d, float w)
        {
            tinte += d.tinteColor * w;
            colorVineta += d.colorVineta * w;
            tintaBloom += d.tinteBloom * w;
            niebla += d.colorNiebla * w;
            tinteLuz += d.tinteLuz * w;
            saturacion += d.saturacion * w;
            contraste += d.contraste * w;
            exposicion += d.exposicion * w;
            vineta += d.vineta * w;
            bloom += d.bloom * w;
            densidad += d.densidadNiebla * w;
            multLuz += d.multiplicadorLuz * w;
        }
    } 
    Volume volumen;
    VolumeProfile perfil;
    ColorAdjustments ajusteColor;
    Vignette vignetaFx;
    Bloom brillo;

    SpriteRenderer niebla;
    Texture2D texNiebla;
    Sprite spriteNiebla;
    bool neutroCreado;

    void Awake()
    {
        Jugador = jugador;
        spriteJugador = jugador != null ? jugador.GetComponentInChildren<SpriteRenderer>() : null;
        if (jugador == null)
        Debug.LogWarning("AtmosferaManager: arrastra el Personaje al campo Jugador.", this);

        if (neutro == null)
        {
            neutro = 
            ScriptableObject.CreateInstance<BiomaDatos>();
            neutroCreado = true;
        }
        CrearVolumen();
    }
    void OnDestroy()
    {
        if (Jugador == jugador) Jugador = null;
        if (perfil != null) Destroy(perfil);
        if (texNiebla != null) Destroy(texNiebla);
        if (spriteNiebla != null) Destroy(spriteNiebla);
        if (neutroCreado && neutro != null)
        Destroy(neutro);
        spriteJugador = null;
    }

    void CrearVolumen()
    {
        volumen = gameObject.AddComponent<Volume>();
        volumen.isGlobal = true;
        volumen.priority = prioridadVoluman;
        volumen.weight = 1f;

        perfil =
        ScriptableObject.CreateInstance<VolumeProfile>();
        ajusteColor = perfil.Add<ColorAdjustments>(false);
        vignetaFx = perfil.Add<Vignette>(false);
        brillo = perfil.Add<Bloom>(false);
        volumen.sharedProfile = perfil;
    }

    void LateUpdate()
    {
        Mezcla m = Calcular();
        AplicarVolumen(m);
        AplicarNiebla(m);
        TinteLuz = m.tinteLuz;
        MultiplicadorLuz = m.multLuz;
    }
    Mezcla Calcular()
    {
        var zonas = BiomaZona.Todas;

        float total = 0f;
        for (int i = 0; i < zonas.Count; i++)
        if (zonas[i].Datos != null) total += zonas[i].Peso;

        float escala = total > 1f ? 1f / total : 1f;
        float restante = Mathf.Max(0f, 1f - total * escala);

        Mezcla m = new Mezcla();
        BiomaDatos dom = null;
        float mayor = 0f;

        for (int i = 0; i < zonas.Count; i++)
        {
            BiomaDatos d = zonas[i].Datos;
            if (d == null) continue;
            float w = zonas[i].Peso * escala;
            if (w <= 0.0001f) continue;

            m.Sumar(d, w);
            if (w > mayor)
            {
                mayor = w;
                dom = d;
            }
        } 
        if (restante > 0.0001f) m.Sumar(neutro, restante);

        Dominante = mayor > restante ? dom : null;
        return m;
    }
    void AplicarVolumen(Mezcla m)
    {
        if (controlarColor)
        {
            ajusteColor.colorFilter.Override(m.tinte);
            ajusteColor.saturation.Override(m.saturacion);
            ajusteColor.contrast.Override(m.contraste);
            ajusteColor.postExposure.Override(m.exposicion);
        }
        if (controlarVineta)
        {
            vignetaFx.intensity.Override(m.vineta);
            vignetaFx.color.Override(m.colorVineta);
        }
        if (controlarBloom)
        {
            brillo.intensity.Override(m.bloom);
            brillo.tint.Override(m.tintaBloom);
        }
    }
    void AplicarNiebla(Mezcla m)
    {
        if (!usarNiebla || m.densidad < 0.002f)
        {
            if (niebla != null) niebla.enabled = false;
            return;
        }
        if (camera == null) camera = Camera.main;
        if (camera == null) return;

        if (niebla == null) CrearNiebla();
        if (niebla == null) return;

        niebla.enabled = true;
        niebla.color = new Color(m.niebla.r, m.niebla.g, m.niebla.b, Mathf.Clamp01(m.densidad));

        float alto = camera.orthographic ? camera.orthographicSize * 2f : 10f;
        float ancho = alto * camera.aspect;
        Vector2 tam = spriteNiebla.bounds.size;
        niebla.transform.localScale = new Vector3((ancho * 1.05f) / tam.x, (alto * 1.05f) / tam.y, 1f);

    }
    void CrearNiebla()
    {
        const int alto = 64;
        texNiebla = new Texture2D(4, alto, TextureFormat.RGBA32, false);
        texNiebla.wrapMode = TextureWrapMode.Clamp;
        texNiebla.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < alto; y++)
        {
            float t = y / (float)(alto - 1);
            float a = Mathf.Lerp(1f, 1f - nieblaMasAbajo, t);
            for (int x = 0; x < 4; x++)
            texNiebla.SetPixel(x, y, new Color(1f, 1f, 1f, a));
        }
        texNiebla.Apply();

        spriteNiebla = Sprite.Create(texNiebla, new Rect(0, 0, 4, alto), new Vector2(0.5f, 0.5f), alto);

        GameObject go = new GameObject("Niebla");
        go.transform.SetParent(camera.transform, false);
        go.transform.localPosition = new Vector3(0f, 0f, 5f);

        niebla = go.AddComponent<SpriteRenderer>();
        niebla.sprite = spriteNiebla;
        niebla.sharedMaterial = new
        Material(Shader.Find("Sprites/Default"));

        SortingLayer[] capas = SortingLayer.layers;
        niebla.sortingLayerID = capas[capas.Length - 1].id;
        niebla.sortingOrder = ordenNiebla;
    }
}