using UnityEditor.Localization.Plugins.XLIFF.V12;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
public class BrillosAgua : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Tilemap agua;
    [SerializeField] private  Light2D luzGlobal;

    [Header("Brillos")]
    [SerializeField] private int cantidad = 30;
    [SerializeField] private Vector2 velocidad = new Vector2 (1.4f, 2.8f);
    [SerializeField] private int pixelesPorUnidad = 16;
    [SerializeField] private int ordenExtra = 2;

    [Header("Color")]
    [SerializeField] private float umbralNoche = 0.4f;
    [SerializeField] private Color colorDia = Color.white;
    [SerializeField] private Color colorNoche = new Color(1f, 0.95f, 0.72f);

    private SpriteRenderer[] brillos;
    private float[] fases;
    private float[] velocidades;
    private Sprite spritePunto;
    private Sprite spriteCruz;

    private void Start()
    {
        if (agua == null)
        {
            GameObject go = GameObject.Find("agua");
            if (go != null) agua = go.GetComponent<Tilemap>();
        }
        if (agua == null)
        {
            Debug.LogWarning("BrillosAgua: falta el tilemap Agua", this);
            enabled = false;
            return;
        }

        if (luzGlobal == null)
        {
            GameObject go = GameObject.Find("Global Light 2D");
            if (go != null) luzGlobal = go.GetComponent<Light2D>();
        }
        spritePunto = CrearSprite(1, new Vector2Int[] {new Vector2Int(0, 0) });
        spriteCruz = CrearSprite(5, new Vector2Int[]
        {
            new Vector2Int(2, 0), new Vector2Int(2, 1), new Vector2Int(2, 2),
            new Vector2Int(2, 3), new Vector2Int(2, 4),
            new Vector2Int(0, 2), new Vector2Int(1, 2),
            new Vector2Int(3, 2), new Vector2Int(4, 2)
        });

        Shader unlit = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        Material mat = unlit != null ? new Material(unlit) : null;

        TilemapRenderer tr = agua.GetComponent<TilemapRenderer>();

        brillos = new SpriteRenderer[cantidad];
        fases = new float[cantidad];
        velocidades = new float[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            GameObject go = new GameObject("Brillo");
            go.transform.SetParent(transform, false);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spritePunto;
            sr.sortingLayerID = tr.sortingLayerID;
            sr.sortingOrder = tr.sortingOrder + ordenExtra;
            if (mat != null) sr.sharedMaterial = mat;

            brillos[i] = sr;
            fases[i] = Random.value * Mathf.PI * 2f;
            velocidades[i] = Random.Range(velocidad.x, velocidad.y);
            Reubicar(sr);
        }
    }
    private void Update()
    {
        if (brillos == null) return;
        
        bool noche = luzGlobal != null && luzGlobal.intensity < umbralNoche;
        Color baseColor = noche ? colorNoche : colorDia;

        for (int i = 0; i < brillos.Length; i++)
        {
            float v = Mathf.Sin(Time.time * velocidades[i] + fases[i]);
            SpriteRenderer sr = brillos[i];

            if (v < -0.9f)
            {
                Reubicar(sr);
                sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);
                continue;
            }
            if (v > 0.95f)
            {
                sr.sprite = noche ? spriteCruz : spriteCruz;
                sr.color = baseColor;
            }
            else if (v > 0.8f)
            {
                sr.sprite = spritePunto;
                sr.color = baseColor;
            }
            else
            {
                sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);
            }
        }
    }
    private void Reubicar(SpriteRenderer sr)
    {
        BoundsInt b = agua.cellBounds;

        for (int n = 0; n < 60; n++)
        {
            Vector3Int celda = new Vector3Int(
                Random.Range(b.xMin, b.xMax),
                Random.Range(b.yMin, b.yMax), 0);

            if  (!agua.HasTile(celda)) continue;

            Vector3 pos = agua.GetCellCenterWorld(celda)
              + new Vector3(Random.Range(-0.45f, 0.45f), Random.Range(-0.45f, 0.45f), 0f);
            
            pos.x = Mathf.Round(pos.x * pixelesPorUnidad) / pixelesPorUnidad;
            pos.y = Mathf.Round(pos.y * pixelesPorUnidad) / pixelesPorUnidad;
            pos.z = 0f;

            sr.transform.position = pos;
            return;
        }
    }
    private Sprite CrearSprite(int tamano, Vector2Int[] pixeles)
    {
        Texture2D tex = new Texture2D(tamano, tamano, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color32[] datos = new Color32[tamano * tamano];
        for (int i = 0; i < datos.Length; i++)
         datos[i] = new Color32(255, 255, 255, 0);

        foreach (Vector2Int p in pixeles)
         datos[p.y * tamano + p.x] = new Color32(255, 255, 255, 255);

        tex.SetPixels32(datos);
        tex.Apply();

        return Sprite.Create (tex, new Rect(0, 0, 
        tamano, tamano),
        new Vector2(0.5f, 0.5f), pixelesPorUnidad);
    }
}

