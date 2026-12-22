using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SombrasNubes : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Camera camara;
    [SerializeField] Light2D luzGlobal;

    [Header("Aspecto")]
    [SerializeField] Color colorSombra = new Color(0.04f, 0.07f, 0.16f, 1f);
    [SerializeField, Range(0f, 1f)] float intensidad = 0.35f;
    [SerializeField, Range(0f, 1f)] float cantidadNubes = 0.5f;
    [SerializeField, Range(0.02f, 0.5f)] float suavidadBorde = 0.15f;
    [SerializeField, Range(0, 8)] int nivelesPixel = 3;
    [SerializeField] float luzDiaReferencia = 1f;

    [Header("Forma de las nubes")]
    [SerializeField] int resolucionTextura = 64;
    [SerializeField] float tamanoMundo = 32f;
    [SerializeField] float escalaRuido = 3f;
    [SerializeField] int semilla = 7;
    [SerializeField] float areaCubierta = 140f;

    [Header("Movimiento")]
    [SerializeField]float velocidad = 0.8f;
    [SerializeField, Range(0f, 360)] float direccionGrados = 20f;

    [Header("Orden de dibujo")]
    [SerializeField] int ordenDibujo = 50;

    GameObject objeto;
    SpriteRenderer sr;
    Texture2D textura;
    Sprite sprite;
    Material material;
    Vector2 deriva;
    float offX, offY;
    int tam;

    void Start()
    {
        Crear();
    }
    void OnDestroy()
    {
        Limpiar();
    }
    [ContextMenu("Regenerar nubes")]
    void Regenerar()
    {
        Limpiar();
        Crear();
    }

    void Limpiar()
    {
        if (objeto != null) Destroy(objeto);
        if (sprite != null) Destroy(sprite);
        if (textura != null) Destroy(textura);
        if (material != null) Destroy(textura);
        objeto = null;
        sr = null;
    }
    void Crear()
    {
        tam = Mathf.Clamp(resolucionTextura, 16, 256);
        offX = 1000f + semilla * 13.37f;
        offY = 1000f + semilla * 7.91f;

        textura = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        textura.wrapMode = TextureWrapMode.Repeat;
        textura.filterMode = nivelesPixel > 0 ?
        FilterMode.Point : FilterMode.Bilinear;

        float umbral = Mathf.Lerp(0.75f, 0.3f, cantidadNubes);
        Color32[] pixeles = new Color32[tam * tam];

        for (int y = 0; y < tam; y++)
        {
            for (int x = 0; x < tam; x++)
            {
                float v = RuidoPeriodico(x, y);
                v = Mathf.Clamp01((v - 0.5f) * 1.8f + 0.5f);

                float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(umbral, umbral + suavidadBorde, v));
                if (nivelesPixel > 0) a = Mathf.Round(a * nivelesPixel) / nivelesPixel;

                pixeles[y * tam + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
            }
        }
        textura.SetPixels32(pixeles);
        textura.Apply();

        float ppu = tam / Mathf.Max(1f, tamanoMundo);
        sprite = Sprite.Create(textura, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect);

        objeto = new GameObject("NubesSombra");
        sr = objeto.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.tileMode = SpriteTileMode.Continuous;
        sr.size = new Vector2(areaCubierta, areaCubierta);

        material = new Material(Shader.Find("Sprites/Default"));
        sr.sharedMaterial = material;

        SortingLayer[] capas = SortingLayer.layers;
        sr.sortingLayerID = capas[capas.Length - 1].id;
        sr.sortingOrder = ordenDibujo;
    }

    float Muestra(float px, float py)
    {
        float s = escalaRuido / tam;
        float a = Mathf.PerlinNoise(px * s + offX, py * s + offY);
        float b = Mathf.PerlinNoise(px * s * 2f + offX + 31.7f,py * s * 2f + offY + 17.3f);
        return a * 0.7f + b *  0.3f;
    }
    float RuidoPeriodico(int x, int y)
    {
        float w = x / (float)tam;
        float h = y / (float)tam;
        return Muestra(x, y) * (1f - w) * (1f - h) + Muestra(x - tam, y - tam) * w * h + Muestra(x, y - tam) * (1f - w) * h; 
    }
    
    void LateUpdate()
    {
        if (sr == null) return;

        if (camara  == null) camara = Camera.main;
        if (camara == null) return;

        float rad  = direccionGrados * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        deriva.x = Mathf.Repeat(deriva.x, tamanoMundo);
        deriva.y = Mathf.Repeat(deriva.y, tamanoMundo);

        float T = tamanoMundo;
        Vector3 c = camara.transform.position;
        float bx = Mathf.Round(c.x / T) * T;
        float by = Mathf.Round(c.y / T) * T;
        objeto.transform.position = new Vector3(bx + deriva.y - T * 0.5f, by + deriva.y - T * 0.5f, 0f);

        float dia = 1f;
        if (luzGlobal != null)
        dia = Mathf.Clamp01(luzGlobal.intensity / Mathf.Max(0.01f, luzDiaReferencia));
        
        float respiracion = 1f + 0.12f * Mathf.Sin(Time.time * 0.15f);
        float alfa = Mathf.Clamp01(intensidad * dia * respiracion);

        sr.color = new Color(colorSombra.r, colorSombra.g, colorSombra.b, alfa);
        sr.enabled = alfa > 0.0005f;
    }
}
