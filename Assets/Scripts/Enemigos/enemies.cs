using System;
using UnityEngine;

public class Enemies : Characters
{
    protected int xp_otorged; //la xp que deja al jugador
    [SerializeField] private EnemieData enemieDataInstancia;
    public GameObject player;
    public mainCharacter playerScript;

    private SistemaGeneralDeAtaques sis;

    public AnimatorForEnemies animatorController;


    public float cooldownAtaqueActual;

    public bool IsDead;
    public event Action<Enemies> OnEnemyDied;



    void Awake()
    {
        if (enemieDataInstancia != null) SetearAtributos();
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        playerScript = player.GetComponent<mainCharacter>();

        if (playerScript == null)
        {
            playerScript = player.GetComponentInChildren<mainCharacter>();
        }

        if (animatorController == null)
        {
            animatorController = GetComponentInChildren<AnimatorForEnemies>();
        }

        sis = GetComponent<SistemaGeneralDeAtaques>();
    }

    private void Update()
    {
        if (IsDead)
        {
            return;
        }

        if (_currentHP <= 0)
        {
            Morir(this);
        }
    }


    private void SetearAtributos()
    {
        if (enemieDataInstancia == null) return;
        _maxHP = enemieDataInstancia.maxHP;
        _currentHP = _maxHP;

        _strenght = enemieDataInstancia.strenght;
        _speed = enemieDataInstancia.speed;
        _defense = enemieDataInstancia.defense;
        xp_otorged = enemieDataInstancia.xp_otorged;

        _Race = enemieDataInstancia.raza;

        //para el ataque
        cooldownAtaqueActual = enemieDataInstancia.cooldownAtaque;

    }

    public override void Morir(Characters victima)
    {
        if (IsDead == true) return;
        IsDead = true;
        var colider = GetComponent<Collider2D>();
        colider.enabled = false;

        if (playerScript != null)
        {
            playerScript.AddXP(xp_otorged);
        }

        animatorController.ActivarDeath();
        _speed = 0f;
        _strenght = 0;

        OnEnemyDied?.Invoke(this);
        Destroy(gameObject, 1.5f);
    }
        void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out mainCharacter target))
        {
            if (animatorController != null)
            {
                animatorController.ActivarAtaque();
            }

        }
    }

}