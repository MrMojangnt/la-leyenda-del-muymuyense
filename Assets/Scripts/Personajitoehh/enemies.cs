using UnityEngine;

public class Enemies : Characters
{
    protected int xp_ortoged; //la xp que deja al jugador
    public GameObject player;
    [Header("Rangos")]

    public float rangoDeteccion;
    public float rangoAtaque;
    public float cooldownAtaque;
    public estadosdelEnemigo states;

    [Header("Patrullaje")]
    [SerializeField] private Transform DistanciaController; 
    public float distanciaLinea;
    public bool moviendoDerecha;

    public enum estadosdelEnemigo
    {
        Quieto,
        Patrullando,
        Persiguiendo,
        Cooldown

    }

    void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        states = estadosdelEnemigo.Quieto;
    }
    

    void Update()
    {
        if(player ==null) return;

        Vector3 playerPos = player.transform.position;
        Vector3 enemyPos = transform.position;

        float distanciaAB = Vector3.Distance(playerPos, enemyPos);

        if(distanciaAB <= rangoDeteccion)
        {
            Perseguir();
        }
        else
        {
            Patrullar();
        }
        
    }

    void Perseguir()
    {
    }

    void Patrullar()
    {
        /*
        RaycastHit2D informacionLineaLeft = Physics2D.Raycast(DistanciaController.position, Vector2.left,  distanciaLinea);
        RaycastHit2D informacionLineaRight = Physics2D.Raycast(DistanciaController.position, Vector2.right, distanciaLinea);

        rb.linearVelocity = new Vector2(_speed, rb.linearVelocityY);

        if( informacionLineaRight == false)
        {
            //metodo girar
            Girar();
        }*/

    }

    private void Girar()
    {
        moviendoDerecha = !moviendoDerecha;
        transform.eulerAngles = new Vector3(0, transform.eulerAngles.y +180,0);
        _speed *= -1;
    }

    //para verificar la posicion de la linea
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(DistanciaController.transform.position, DistanciaController.transform.position 
        + Vector3.right * distanciaLinea);
    }

    public override void Morir(Characters victima)
    {
        GameObject personajeMuerto = transform.parent.gameObject;
        
        if (personajeMuerto == null) return;

        Destroy(personajeMuerto);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent(out Characters target))
        {
            target.RecibirDano(target, damageType.Enemy, enemigo: this);
        }
    }

    

    
}