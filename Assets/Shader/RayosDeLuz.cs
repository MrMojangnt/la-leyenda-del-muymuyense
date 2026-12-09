using UnityEngine;

public class RayosDeLuz : MonoBehaviour
{
    [Header("Conexion")]
    [SerializeField] private DayNightController ciclo;

    [Header("Conexion")]
    [SerializeField] private int cantidad = 6;
    [SerializeField] private float angulo = -35f;
    [SerializeField] private Vector2 ancho = new Vector2(1.5f, 3.5f);
    [SerializeField] private float largo = 14;
    [SerializeField] private Vector2 areaDispersion = new Vector2(14f, 6f);

    [Header("Apariencia")]
    [SerializeField] private Color color = new Color(1f, 0.75f, 0.4f);    [SerializeField, Range(0f, 1f)] private float alphaMax = 0.3f;
    [SerializeField] private float velocidadPulso = 0.5f;
    [SerializeField] private int sortingOrder = 100;
    [SerializeField] private Material material;

    [Header("Cuando se ven(hora 0-1)")]
    [SerializeField] private Vector2 amanecer = new Vector2(0.22f, 0.40f);
    [SerializeField] private Vector2 atardecer = new Vector2(0.62f, 0.85f);

    private SpriteRenderer[] rayos;

    private void Start()
    {
        Sprite sprite = CrearSprite();
        rayos = new SpriteRenderer[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            GameObject go = new GameObject("Rayo " + i);
            go.transform.SetParent(transform, false);

            float x = Random.Range(-areaDispersion.x, areaDispersion.x) * 0.5f;
            float y = Random.Range(0f, areaDispersion.y);
            go.transform.localPosition = new Vector3(x, y, 0f);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, angulo + Random.Range(-4, 4f));
            go.transform.localScale = new Vector3(Random.Range(ancho.x, ancho.y), largo, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;
            sr.color = new Color(color.r, color.g, color.b, 0f);

            if (material != null)
            sr.sharedMaterial = material;

            else
            {
                Shader s = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (s != null) sr.material = new Material(s);
            }
            rayos[i] = sr;
        }
    } 
    private void Update()
    {
        if (rayos == null) return;

        float h = ciclo != null ? ciclo.HoraActual : 0.5f;
        float factor = Mathf.Max(Ventana(h, amanecer), Ventana(h, atardecer));

        for (int i = 0; i < rayos.Length; i++)
        {
            float pulso = 0.7f + 0.3f * Mathf.Sin(Time.time * velocidadPulso + i * 1.7f);
            Color c = rayos[i]. color;
            c.a = factor * alphaMax * pulso;
            rayos[i].color = c;
        }
    }
    private float Ventana(float h, Vector2 rango)
    {
        float t = Mathf.InverseLerp(rango.x, rango.y, h);
        if (t <= 0f || t >= 1f) return 0f;
        return Mathf.Sin(t * Mathf.PI);
    }
    private Sprite CrearSprite()
    {
        int w = 64, hgt = 256;
        Texture2D tex = new Texture2D(w, hgt, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < hgt; y++)
        {
            float vy = y / (float)(hgt - 1);
            float fadeLargo = Mathf.SmoothStep(0f, 1f, vy);
            for (int x = 0; x < w; x++)
            {
                float vx = Mathf.Abs(x / (float)(w - 1) - 0.5f) * 2f;
                float fadeBorde = 1f - Mathf.SmoothStep(0f, 1f, vx);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, fadeBorde * fadeLargo));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, hgt), new Vector2(0.5f, 0.5f), w);
    }
}
