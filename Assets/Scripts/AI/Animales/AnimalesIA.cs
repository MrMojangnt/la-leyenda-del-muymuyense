using System;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class AnimalesIA : MonoBehaviour
{
    public float velocidad;
    public string Raza;
    public int DanoProducido;
    [Header("Area de spawn")]
    public Collider2D AreaDeSpawn;
    [Header("Obstaculos")]
    public LayerMask Obstaculos;
    public float radio = 0.3f;
    public int intentos = 10;
    public RadarComida radarcomida;
    public Reproduccion rp;
    private Vector2 destino;
    public bool moviendo;
    public float esperaHasta;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        radarcomida = GetComponentInChildren<RadarComida>();
        rp = GetComponentInChildren<Reproduccion>();
        AreaDeSpawn = GetComponentInParent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (AreaDeSpawn == null)
        {
            Debug.LogWarning("No se ha asignado un area de spawn para el animal " + gameObject.name);
            return;
        }
        if (!moviendo)
        {
            if (Time.time >= esperaHasta)
            {
                ElegirDestino();
                //Aca va la logica para mover el animal
            }
            return;
        }
        Vector2 pos = transform.position;
        Vector2 hacia = destino - pos;
        float paso = velocidad * Time.deltaTime;
        if (hacia.sqrMagnitude <= paso)
        {
            Mover(destino);
            Esperar(UnityEngine.Random.Range(1f, 3f));
            return;
        }
        Vector2 nueva = Vector2.MoveTowards(pos, destino, paso);

         if (!ValidarArea(nueva) || ValidarObstaculos(pos, hacia.normalized, paso + 0.1f))
        {
            Esperar(0.3f);
            return;
        }
        if (radarcomida.ObtenerComida == null || rp.OtroAnimal == null || rp.OtroAnimal.isReproduccion == false )
        {
            Mover(nueva);
        }
        
    }
    //Movimiento
    void ElegirDestino() 
    {
        Vector2 pos = transform.position;
        Bounds b = AreaDeSpawn.bounds;
        for (int i = 0; i < intentos; i++)
        {
            Vector2 candidato = new Vector2(
                UnityEngine.Random.Range(b.min.x + radio, b.max.x - radio),
                UnityEngine.Random.Range(b.min.y + radio, b.max.y - radio));
            if (!ValidarArea(candidato) || PuntoOcupado(candidato)) continue;

            Vector2 d = candidato - pos;
            if (d.sqrMagnitude < 0.01f) continue;
            if (ValidarObstaculos(pos, d.normalized, d.magnitude)) continue;
            destino = candidato;
            moviendo = true;
            return;
        }
    }
    bool ValidarArea(Vector2 pos)
    {
        Bounds b = AreaDeSpawn.bounds;
        return pos.x > b.min.x + radio && pos.x < b.max.x - radio && pos.y > b.min.y + radio && pos.y < b.max.y - radio &&
        AreaDeSpawn.OverlapPoint(pos);
    }
    void Mover(Vector2 p)
    {
        transform.position = new Vector3(p.x, p.y, transform.position.z);
    }
    void Esperar(float tiempo)
    {
        moviendo = false;
        esperaHasta = Time.time + tiempo;
    }
    bool ValidarObstaculos(Vector2 desde, Vector2 dir, float distancia)
    {
        foreach (var hit in Physics2D.CircleCastAll(desde, radio, dir, distancia, Obstaculos))
            if (!hit.collider.transform.IsChildOf(transform)) return true;
        return false;
    }
    bool PuntoOcupado(Vector2 punto)
    {
        foreach (var Overlap in Physics2D.OverlapCircleAll(punto, radio, Obstaculos))
            if (!Overlap.transform.IsChildOf(transform)) return true;
        return false;
    }
    void OnDrawGizmosSelected()
    {
        if (!moviendo) return;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, destino);
        Gizmos.DrawWireSphere(destino, radio);
    }
}
