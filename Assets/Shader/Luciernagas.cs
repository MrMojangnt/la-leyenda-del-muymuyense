using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

public class Luciernagas : MonoBehaviour
{
    private class Luciernaga
    {
        public Transform t;
        public SpriteRenderer sr;
        public Vector2 centro;
        public float semilla;
        public float fase;
        public float velParpadeo;
        public bool activa;
    }
    [Header( "Referencias")]
    [SerializeField] private Camera camara;
    [SerializeField] private Light2D luzGlobal;
    [Tooltip("Opcional: tilemap de arboles. Si lo pones, solo hay lucierganas cerca de arboles")]
    [SerializeField] private Tilemap arboles;

    [Header("Cantidad y zona")]
    [SerializeField] private int cantidad = 40;
    [SerializeField] private float margenCamara = 2f;
    [SerializeField] private int radioArbolesCeldas = 3;

    [Header("Movimientos")]
    [SerializeField] private float velocidad = 0.4f;
    [SerializeField] private float radioVuelo = 0.6f;

    [Header("Brillo")]
    [SerializeField] private Vector2 parpadeo = new Vector2(0.8f, 2f);
    [SerializeField] private Color color = new Color (0.85f, 1f, 0.4f);
    [SerializeField] private int ordenVisual = 8;

    [Header("Noche")]
    [SerializeField] private float globalNoche = 0.35f;
    [SerializeField] private float globalDia = 0.8f;

    private Luciernaga[] lista;
    private Sprite sprite;

    private void Start()
    {
        if (camara == null)
        camara = Camera.main;

        if (luzGlobal == null)
        {
            GameObject go = GameObject.Find("Global Light 2D");
            if (go != null)
            luzGlobal = go.GetComponent<Light2D>();
        }
        if (camara == null)
        {
            Debug.LogWarning("Luciernagas: no hay camara", this);
            enabled = false;
            return;
        }
        sprite = CrearSprite();

        Shader unlit = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        Material mat = unlit != null? new Material(unlit) : null;

        lista = new Luciernaga[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            GameObject go = new GameObject("Luciernaga");
            go.transform.SetParent(transform, false);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = ordenVisual;
            if (mat != null)
            sr.sharedMaterial = mat;

            Luciernaga l = new Luciernaga();
            l.t = go.transform;
            l.sr = sr;
            l.semilla = Random.value * 100f;
            l.fase = Random.value * 6.28f;
            l.velParpadeo = Random.Range(parpadeo.x, parpadeo.y); 
            lista[i] = l;

            Reubicar(l);
        }
    }
    private void Update()
    {
        if (lista == null)
        return;

        float factor = FactorNoche();
        bool hayNoche = factor > 0.01f;

        float alto = camara.orthographicSize;
        float ancho = alto *  camara.aspect;
        Vector3 c = camara.transform.position;

        foreach (Luciernaga l in lista)
        {
            if (!hayNoche)
            {
                l.sr.enabled = false;
                continue;
            }
            if (!l.activa)
            {
                Reubicar(l);
                if (!l.activa)
                {
                    l.sr.enabled = false;
                    continue;
                }
            }
        
            if (Mathf.Abs(l.centro.x - c.x) > ancho + margenCamara ||
            Mathf.Abs(l.centro.y - c.y) > alto + margenCamara)
            {
            Reubicar(l);
             if (!l.activa)
             {
                 l.sr.enabled = false;
                 continue;
             }
            }
         if (Mathf.Abs(l.centro.x - c.x) > ancho + margenCamara ||
             Mathf.Abs(l.centro.y - c.y) > alto + margenCamara)
         {
             Reubicar(l);
             if (!l.activa)
             {
                 l.sr.enabled = false;
                 continue;
             }
         }
         float nx = Mathf.PerlinNoise(l.semilla, Time.time * velocidad) - 0.5f;
         float ny = Mathf.PerlinNoise(l.semilla + 50f, Time.time * velocidad) - 0.5f;
         Vector2 pos = l.centro + new Vector2(nx, ny) * 2f * radioVuelo;
         l.t.position = new Vector3(pos.x, pos.y, 0f);

         float b = 0.5f * 0.5f * Mathf.Sin(Time.time * l.velParpadeo + l.fase);
         float alfa = b * b * factor;

         l.sr.enabled = true;
         l.sr.color = new Color(color.r, color.g, color.b, alfa);
        }
    }
    private float FactorNoche()
    {
        if (luzGlobal == null)
        return 1f;

        float dia = Mathf.InverseLerp(globalNoche, globalDia, luzGlobal.intensity);
        return 1f - dia;
    }
    private void Reubicar(Luciernaga l)
    {
        float alto = camara.orthographicSize;
        float ancho = alto * camara.aspect;
        Vector3 c = camara.transform.position;
        
        l.activa = false;

        for (int n = 0; n < 15; n++)
        {
            Vector2 p = new Vector2(
                c.x + Random.Range(-ancho, ancho),
                c.y + Random.Range(-alto, alto));
            if (arboles != null && !CercaDeArboles(p))
            continue;

            l.centro = p;
            l.t.position = new Vector3(p.x, p.y, 0f);
            l.activa = true;
            return;
        }
    }
    private bool CercaDeArboles(Vector2 pos)
    {
        Vector3Int celda = arboles.WorldToCell(new Vector3(pos.x, pos.y, 0f));

        for (int dx = -radioArbolesCeldas; dx <= radioArbolesCeldas; dx++)
        {
            for (int dy = -radioArbolesCeldas; dy <= radioArbolesCeldas; dy++)
            {
                if (arboles.HasTile(new Vector3Int(celda.x + dx, celda.y + dy, 0)))
                return true;
            }
        }
        return false;
    }
    private Sprite CrearSprite()
    {
        Texture2D tex = new Texture2D(3, 3, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color32 vacio = new Color32(255, 255, 255, 0);
        Color32 suave = new Color32(255, 255, 255, 110);
        Color32 centro = new Color32(255, 255, 255, 255);

        Color32[] datos = new Color32[]
        {
            vacio, suave, vacio,
            suave, centro, suave,
            vacio, suave, vacio
        };
        tex.SetPixels32(datos);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, 3, 3), new Vector2(0.5f, 0.5f), 16f);
    }
}

