using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(ChunkManager))]
public class MesetaBuilder : MonoBehaviour
{
    [Header("Esquina (obligatorias)")]
    public GameObject esquinaArribaIzq;
    public GameObject esquinaArribaDer;
    public GameObject esquinaAbajoIzq;
    public GameObject esquinaAbajoDer;

    [Header("Bordes rectos (se repiten)")]
    public GameObject arriba;
    public GameObject abajo;
    public GameObject izquierda;
    public GameObject derecha;

    [Header("Variedad")]
    public int variantes = 6;
    public int maxRepetirAncho = 3; 
    public int maxRepetirAlto = 2;
    public int orderInLayer = 4;

    void Awake()
    {
        var manager = GetComponent<ChunkManager>();

        if (esquinaArribaIzq == null || esquinaArribaDer == null ||
            esquinaAbajoIzq == null || esquinaAbajoDer == null)
        {
            Debug.LogWarning("MesetaBuilder: falta esquinas.");
            return;
        }

        var root = new GameObject("PlantillasMesetas");
        root.SetActive(false);

        var azar = new System.Random(manager.settings.seed);
        var lista = new List<Meseta>();
        int mayor = 0;

        for (int i = 0; i < variantes; i++)
        {
            int nx = arriba != null && abajo != null ? azar.Next(0, maxRepetirAncho + 1) : 0;
            int ny = izquierda != null && derecha != null ? azar.Next(0, maxRepetirAlto + 1) : 0;
            var meseta = Armar(root.transform, nx, ny);
            mayor = Mathf.Max(mayor, meseta.size.x, meseta.size.y);
            lista.Add(meseta);
        }

        var copia = Instantiate(manager.settings);
        copia.mesetas = lista.ToArray();
        copia.mesetaRegion = Mathf.Max(copia.mesetaRegion, mayor + 4);
        manager.settings = copia;
    }

    Meseta Armar(Transform root, int nx, int ny)
    {
        var molde = new GameObject($"Meseta {nx}x{ny}");
        molde.transform.SetParent(root, false);
        var t = molde.transform;

        float izqW = Medida(esquinaAbajoIzq).x;
        float derW = Medida(esquinaAbajoDer).x;
        float medioW = nx > 0 ? Medida(arriba).x : 0f;
        float abajoH = Medida(esquinaAbajoIzq).y;
        float arribaH = Medida(esquinaArribaIzq).y;
        float medioH = ny > 0 ? Medida(izquierda).y : 0f;

        float ancho = izqW + nx * medioW + derW;
        float alto = abajoH + ny * medioH + arribaH;

        Poner(esquinaAbajoIzq, t, 0f, 0f);
        Poner(esquinaAbajoDer, t, ancho - Medida(esquinaAbajoDer).x, 0f);
        Poner(esquinaArribaIzq, t, 0f, alto - Medida(esquinaArribaIzq).y);
        Poner(esquinaArribaDer, t, ancho - Medida(esquinaArribaDer).x, alto - Medida(esquinaArribaDer).y);

        for (int k = 0; k < nx; k++)
        {
            float x = izqW + k * medioW;
            Poner(abajo, t, x, 0f);
            Poner(arriba,  t, x, alto - Medida(arriba).y);
        }
        for  (int k = 0; k < ny; k++)
        {
            float y = abajoH + k * medioH;
            Poner(izquierda, t, 0f, y);
            Poner(derecha, t,  ancho - Medida(derecha).x, y);
        }
        return new Meseta
        {
            prefab = molde,
            size = new Vector2Int(Mathf.CeilToInt(ancho), Mathf.CeilToInt(alto))
        };
    }
    static Vector2 Medida(GameObject pieza)
    {
        return pieza.GetComponentInChildren<SpriteRenderer>(true).sprite.bounds.size;
    }

    void Poner(GameObject prefab, Transform padre, float x, float y)
    {
      var pieza = Instantiate(prefab, padre);
      pieza.transform.localPosition = Vector3.zero;
      var sr = pieza.GetComponentInChildren<SpriteRenderer>(true);
      Vector3 desfase = sr.transform.position - pieza.transform.position + sr.sprite.bounds.min;
      pieza.transform.localPosition = new Vector3 (x, y, 0f) - desfase;
      sr.sortingOrder = orderInLayer;
    }
}
