using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ChunkManager))]
public class Colisiones : MonoBehaviour
{
    [Header("x = ancho, y = alto (0 a 1 del dibujo)")]
    public Vector2 arbol = new Vector2(0.25f, 0.12f);
    public Vector2 roca = new Vector2(0.7f, 0.35f);
    public Vector2 tronco = new Vector2(0.8f, 0.35f);

    ChunkManager cm;
    readonly HashSet<Transform> listos = new HashSet<Transform>();

    void Start()
    {
        cm = GetComponent<ChunkManager>();
    }

    void LateUpdate()
    {
        if (cm. objectsRoot == null) return;

        foreach (Transform obj in cm.objectsRoot)
                if (listos.Add(obj)) Poner(obj);
    }

    void Poner(Transform obj)
    {
        if (obj.GetComponentInChildren<Collider2D>() != null) return;

        var sr = obj.GetComponentInChildren<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;

        string nombre = obj.name.ToLower();

        if (nombre.Contains("relieve"))
        {
            sr.gameObject.AddComponent<PolygonCollider2D>();
        }
        else if (nombre.Contains("arbol") || nombre.Contains("árbol") || nombre.Contains("pino"))
        {
            Caja(sr, arbol);
        }
        else if (nombre.Contains("roca"))
        {
            Caja(sr, roca);
        }
        else if (nombre.Contains("tronco"))
        {
            Caja(sr, tronco);
        }
    }

    void Caja(SpriteRenderer sr, Vector2 forma)
    {
        Vector2[] v = sr.sprite.vertices;
        Vector2 min = v[0], max = v[0];
        foreach (var p in v)
        {
            min = Vector2.Min(min, p);
            max = Vector2.Max(max, p);
        }
        var caja = sr.gameObject.AddComponent<BoxCollider2D>();
        caja.size = new Vector2((max.x - min.x) * forma.x, (max.y - min.y) * forma.y);
        caja.offset = new Vector2((min.x + max.x) / 2f, min.y + caja.size.y / 2f);
    }
}