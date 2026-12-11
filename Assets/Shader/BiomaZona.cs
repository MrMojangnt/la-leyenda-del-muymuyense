using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Collider2D))]
public class BiomaZona : MonoBehaviour
{
    public static readonly List<BiomaZona> Todas = new List<BiomaZona>(16);

    [SerializeField] BiomaDatos datos;
    [SerializeField] float segundosTransicion = 2.5f;
    [SerializeField] Color colorGizmo = new Color(0.2f, 0.8f, 0.3f, 0.25f);

    public BiomaDatos Datos => datos;

    public float Peso
    {
        get {return lineal * lineal * (3f - 2f * lineal); }
    }

    Collider2D col;
    float lineal;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        if (!col.isTrigger) col.isTrigger = true;
    }
    void OnEnable()
    {
        Todas.Add(this);
    }
    void OnDisable()
    {
        Todas.Remove(this);
        lineal = 0f;
    }
    void Update()
    {
        Transform j = AtmosferaManager.Jugador;
        bool dentro = j != null && col.OverlapPoint(j.position);
        float paso = Time.deltaTime / Mathf.Max(0.01f, segundosTransicion);
        lineal = Mathf.MoveTowards(lineal, dentro ? 1f : 0f, paso);
    }
    void OnDrawGizmos()
    {
        Collider2D c = GetComponent<Collider2D>();
        if (c == null) return;
        Gizmos.color = colorGizmo;
        Gizmos.DrawCube(c.bounds.center, c.bounds.size);
        Gizmos.color = new Color(colorGizmo.r, colorGizmo.g, colorGizmo.b, 1f);
        Gizmos.DrawWireCube(c.bounds.center, c.bounds.size);
    }
}
