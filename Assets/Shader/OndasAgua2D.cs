using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class OndasAgua2D : MonoBehaviour
{
    private class Onda
    {
        public SpriteRenderer render;
        public float edad;
        public float duracion;
        public bool activa;
    }

    [Header("Referencias")]
    [SerializeField] private Tilemap agua;
    [SerializeField] private Camera camara;
    [SerializeField] private Transform jugador;
    [SerializeField] private string  nombreJugador = "idle";

    [Header("Tinte del agua")]
    [SerializeField] private bool aplicarTinte = true;
    [SerializeField] private Color tinteAgua = new Color(0.65f, 0.8f, 0.95f, 0.7f);

    [Header("Aspecto de la onda")]
    [SerializeField] private int pixelesPorUnidad = 16;
    [SerializeField] private Vector2Int anchoPixeles = new Vector2Int(4, 10);
    [SerializeField] private Color colorOnda = new Color(0.8f, 0.9f, 1f);
    [SerializeField, Range(0f, 1f)] private float opacidadMaxima = 0.5f;
    [SerializeField] private Vector2 duracion = new Vector2(1.2f, 2.5f);
    [SerializeField] private float derivaX = 0.15f; 

    [Header("Cantidad")]
    [SerializeField] private int maximoOndas = 40;
    [SerializeField] private float ondasPorSegundo = 12f;
    [SerializeField] private float margenCamara = 1f;

    [Header("Ondas al caminar")]
    [SerializeField] private bool ondasAlCaminar = true;
    [SerializeField] private float intervaloPasos = 0.25f;
    [SerializeField] private float velocidadMinima = 0.2f;

    [Header("Dia y noche")]
    [SerializeField, Range(0f, 1f)] private float brilloNoche = 0.4f;

    private readonly List<Onda> ondas = new List<Onda>();
    private Sprite spritePixel;
    private TilemapRenderer renderAgua;
    private SpriteRenderer renderJugador;
    private DayNightController ciclo;
    private Transform contenedor;
    private float acumulador;
    private float temporizadorPasos;
    private Vector3 ultimaPosicion;

    private void Awake()
    {
        if (agua == null)
        agua = GetComponent<Tilemap>();
        
        renderAgua = agua.GetComponent<TilemapRenderer>();

        if (aplicarTinte)
        agua.color = tinteAgua;

        if (camara == null)
        camara = Camera.main;

        if (jugador == null)
        {
            GameObject go = GameObject.Find(nombreJugador);
            if (go != null)
            jugador = go.transform;
        }

        if (jugador != null)
        {
            renderJugador = jugador.GetComponent<SpriteRenderer>();
            ultimaPosicion = jugador.position;
        }
        ciclo = FindAnyObjectByType<DayNightController>();
        spritePixel = CrearSpritePixel();

        contenedor = new GameObject("Ondas").transform;
        contenedor.SetParent(transform, false);
    }
    private void Update()
    {
        if (agua == null || camara == null)
        return;

        if (ciclo == null)
        ciclo = FindAnyObjectByType<DayNightController>();

        float brillo = ciclo != null 
        ? Mathf.Lerp(brilloNoche, 1f, ciclo.NivelDia)
        : 1f;

        acumulador += ondasPorSegundo * Time.deltaTime;
        while(acumulador >= 1f)
        {
            acumulador -= 1f;
            CrearOndaAleatoria();
        }
        ProcesarPasos();
        ActualizarOndas(brillo);
    }
    private void CrearOndaAleatoria()
    {
        float alto = camara.orthographicSize + margenCamara;
        float ancho = alto * camara.aspect;
        Vector3 centro = camara.transform.position;

        Vector3 pos = new Vector3(
            Random.Range(centro.x - ancho, centro.x + ancho),
            Random.Range(centro.y - alto, centro.y + alto),
            0f
        );

        if (!agua.HasTile(agua.WorldToCell(pos)))
        return;

        Emitir(pos, Random.Range(anchoPixeles.x, anchoPixeles.y + 1));
    }
    private void ProcesarPasos()
    {
        if (!ondasAlCaminar || jugador == null)
        return;

        Vector3 actual = jugador.position;
        float velocidad = (actual - ultimaPosicion).magnitude
          / Mathf.Max(Time.deltaTime, 0.0001f);
          ultimaPosicion = actual;
        
        temporizadorPasos -= Time.deltaTime;

        if (velocidad < velocidadMinima || temporizadorPasos > 0f)
        return;

        Vector3 pies = renderJugador != null
        ? new Vector3(actual.x, renderJugador.bounds.min.y, 0f)
        : actual;

        if (!agua.HasTile(agua.WorldToCell(pies)))
        return;

        temporizadorPasos = intervaloPasos;
        Vector3 desplazamiento = new Vector3(Random.Range(-0.15f, 0.15f), 0f, 0f);
        Emitir(pies + desplazamiento, anchoPixeles.y + 2);
    }

    private void Emitir(Vector3 pos, int anchoPx)
    {
        Onda onda = ObtenerOnda();
        if (onda == null)
        return;

        pos.x = Mathf.Round(pos.x * pixelesPorUnidad) / pixelesPorUnidad;
        pos.y = Mathf.Round(pos.y * pixelesPorUnidad) / pixelesPorUnidad;
        pos.z = 0f;

        onda.edad = 0f;
        onda.duracion = Random.Range(duracion.x, duracion.y);
        onda.activa = true;
        onda.render.transform.position = pos;
        onda.render.transform.localScale = new Vector3(
            anchoPx / (float)pixelesPorUnidad,
            1f / pixelesPorUnidad,
            1f
        );
        onda.render.enabled = true;
    }
    private Onda ObtenerOnda()
    {
        foreach (Onda o in ondas)
        {
            if (!o.activa)
            return o;
        }
        if (ondas.Count >= maximoOndas)
        return null;

        GameObject go = new GameObject("Onda");
        go.transform.SetParent(contenedor, false);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = spritePixel;
        sr.sortingLayerID = renderAgua.sortingLayerID;
        sr.sortingOrder = renderAgua.sortingOrder + 1;
        sr.enabled = false;

        Onda nueva = new Onda { render =  sr};
        ondas.Add(nueva);
        return nueva;
    }
    private void ActualizarOndas(float brillo)
    {
        foreach (Onda o in ondas)
        {
            if (!o.activa)
            continue;

            o.edad += Time.deltaTime;
            float t = o.edad / o.duracion;

            if (t >= 1f)
            {
                o.activa = false;
                o.render.enabled = false;
                continue;
            }
            Color c = colorOnda;
            c.a = Mathf.Sin(t * Mathf.PI) * opacidadMaxima * brillo;
            o.render.color = c;

            o.render.transform.position += Vector3.right * derivaX * Time.deltaTime;
        }
    }
    private static Sprite CrearSpritePixel()
    {
        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();

        return Sprite.Create(
            tex,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f),
            1f
        );

    }
}
