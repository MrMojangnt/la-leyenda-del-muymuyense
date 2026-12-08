using System;
using UnityEngine;

public class Enemies : Characters
{
    protected int xp_otorged; //la xp que deja al jugador
    [SerializeField] private EnemieData enemieDataInstancia;
    public GameObject player;

    public float DistanciaPlayerEnemy;

    [Header("Rangos")]

    public float rangoDeteccionActual;
    public float rangoAtaqueActual;
    public float cooldownAtaqueActual;
    public estadosdelEnemigo states;

    [Header("Patrullaje")]
    [SerializeField] private Transform DistanciaController; 
    public float distanciaLinea;
    public bool moviendoDerecha;

    public bool IsDead;
    public event Action<Enemies> OnEnemyDied;

    public enum estadosdelEnemigo
    {
        Quieto,
        Patrullando,
        Persiguiendo,
        Cooldown

    }

    void Awake()
    {
        if(enemieDataInstancia != null) SetearAtributos();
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

        DistanciaPlayerEnemy = Vector3.Distance(playerPos, enemyPos);

        if(DistanciaPlayerEnemy <= rangoDeteccionActual)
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

    private void SetearAtributos()
    {
        if(enemieDataInstancia == null) return;
        _maxHP = enemieDataInstancia.maxHP;
        _currentHP = _maxHP;

        _strenght = enemieDataInstancia.strenght;
        _speed = enemieDataInstancia.speed;
        _defense = enemieDataInstancia.defense;
        
        _Race = enemieDataInstancia.raza;

        //para el ataque
        rangoDeteccionActual = enemieDataInstancia.rangoDeteccion;
        rangoAtaqueActual = enemieDataInstancia.rangoAtaque;
        cooldownAtaqueActual = enemieDataInstancia.cooldownAtaque;

    }

    private void Girar()
    {
        moviendoDerecha = !moviendoDerecha;
        transform.eulerAngles = new Vector3(0, transform.eulerAngles.y +180,0);
        _speed *= -1;
    }

    //temporal mientras sigue pendiente la ia del enemigo
    void Atacar()
    {
        if (weaponInUse == null)
        {
            weaponInUse = GetComponentInChildren<WeaponController>();
        }

        var TipoAlcance = weaponInUse != null?
        weaponInUse.weapon.tipoAlcance: _tipoAlcance.puno;

        switch (TipoAlcance)
        {
            case _tipoAlcance.CuerpoACuerpo:
                AtacarCuerpoACuerpo();
                break;
            default:
                Debug.Log("Error, no hay tipo alcance");
                break;

        }
    }

    private void AtacarCuerpoACuerpo()
    {
        if(enemieDataInstancia.arma == null) return;
        var targetCollider = player.GetComponent<Collider2D>();
        if(targetCollider == null) return;

        var targetScript = targetCollider.GetComponentInParent<mainCharacter>();
        if(targetScript == null) return;

        if(DistanciaPlayerEnemy <= rangoAtaqueActual)
        {
            targetScript.RecibirDano(targetScript, damageType.Enemy, enemigo: this);
        }
        
    }
    //para verificar la posicion de la linea
    /*
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(DistanciaController.transform.position, DistanciaController.transform.position 
        + Vector3.right * distanciaLinea);
    }*/

    public override void Morir(Characters victima)
    {
        if(IsDead == true) return;
        IsDead = true;

        OnEnemyDied?.Invoke(this);
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent(out mainCharacter target))
        {
            target.RecibirDano(target, damageType.Enemy, enemigo: this);
        }
    }

    

    
}