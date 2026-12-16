using UnityEngine;

public class Patrullar : MonoBehaviour
{
    public DatosGeneralesEnemigos DatosEnemigo;
    public float velocidad;
    [SerializeField]private Collider2D AreaDeSpawn;
    public GameObject ObjetoSpawn;
    [SerializeField] private Vector2 PosicionSpawn;
    public LayerMask Obstaculos;
    public float radio = 0.3f;
    public int intentos = 10;
    private Vector2 destino;
    public bool moviendo;
    public float esperaHasta;
    [Header("Trigger para detener el patrullaje")]
    public bool PuedeSeguirPatrullando = true;
    private RegresarPuntoSpawn Spawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DatosEnemigo = GetComponent<DatosGeneralesEnemigos>();
        velocidad = DatosEnemigo.Enemigos.speed;
        PosicionSpawn = ObjetoSpawn.GetComponent<Transform>().position;
        AreaDeSpawn = ObjetoSpawn.GetComponent<Collider2D>();
        Spawn = GetComponent<RegresarPuntoSpawn>();
    }

    // Update is called once per frame
     void Update()
    {
            if (DatosEnemigo.PuedePatrullar != false){
            if (AreaDeSpawn == null)
            {
                Debug.LogWarning("No se ha asignado un area de spawn para el arquero " + gameObject.name);
                return;
            }
            if (!moviendo)
            {
                if (Time.time >= esperaHasta)
                {
                    ElegirDestino();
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
            if (DatosEnemigo.PuedePatrullar == true && Spawn.OnSpawn == true && PuedeSeguirPatrullando == true)
            {
                Mover(nueva);
            }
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