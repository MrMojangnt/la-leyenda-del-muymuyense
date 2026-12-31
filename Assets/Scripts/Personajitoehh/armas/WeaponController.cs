using UnityEngine;
using System;


public class WeaponController : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] protected Characters portadorArma;
    private mainCharacter portadorJugador;
    private Enemies portadorEnemigo;

    public GameObject proyectilPrefabActual;
    public Transform firePoint;

    public WeaponData weapon;
    private SpriteRenderer weaponRenderer;
    private string nombreActual;
    public int damageActual;
    public int durabilidadActual;
    public float alcanceActual;
    public _tipoAlcance tipoAlcance;
    [Range(0, 10)]
    public float pesoActual;


    //los cooldown


    //propiedades
    public Vector2 pointerPosition { get; set; }




    void Start()
    {
        if (portadorArma is mainCharacter player)
        {
            portadorJugador = player;
        }
        else if (portadorArma is Enemies enemigo)
        {
            portadorEnemigo = enemigo;
        }

        if (portadorArma == null)
        {
            var jugadorObject = GameObject.FindGameObjectWithTag("Player");

            portadorArma = jugadorObject.GetComponent<Characters>();
            portadorJugador = jugadorObject.GetComponent<mainCharacter>();
        }

        SetearArma();
        AplicarPeso();
    }

    void Update()
    {
        Vector2 direction = (pointerPosition - (Vector2)transform.position).normalized;
        transform.right = direction;

        Vector2 scale = transform.localScale;
        if (direction.x < 0)
        {
            scale.y = -1;
        }
        else if (direction.x > 0)
        {
            scale.y = 1;
        }
        transform.localScale = scale;

    }

    void AplicarPeso()
    {
        if (portadorArma == null) return;
        portadorArma._speed -= pesoActual;

    }

    void SetearArma()
    {

        if (weapon != null)
        {
            nombreActual = weapon.nombre;
            damageActual = weapon.damage;
            durabilidadActual = weapon.durabilidad;
            alcanceActual = weapon.alcance;
            tipoAlcance = weapon.tipoAlcance;
            pesoActual = weapon.peso;
            proyectilPrefabActual = weapon.proyectilPrefab;

            weaponRenderer = GetComponentInChildren<SpriteRenderer>();
            weaponRenderer.sprite = weapon.weaponImage;

        }
        else
        {
            nombreActual = "super_punch";
            damageActual = portadorArma._strenght;
            durabilidadActual = int.MaxValue;
            pesoActual = 0;
            alcanceActual = 5;
            tipoAlcance = _tipoAlcance.puno;
        }
    }

    public float Usar(float danio)
    {
        danio += damageActual;
        if (durabilidadActual > 0) durabilidadActual -= 1;
        else
        {
            Destroy(gameObject);
        }

        return danio;
    }

    //funciones para atacar
    public void AtacarCuerpoACuerpo()
    {
        if (portadorJugador == null) return;

        var targetCollider = portadorJugador.BuscarCollider();
        if (targetCollider == null) return;
        var target = targetCollider.GetComponentInParent<Enemies>();
        if (target == null) return;

        if (portadorJugador.CanAttack(targetCollider) && portadorJugador.ConsultarCooldown())
        {
            portadorJugador.ActivarAtaqueAnimacion();
            target.RecibirDano(portadorJugador, damageType.PlayertoEnemy, enemigo: target);
        }
    }

    public void AtacarADistancia()
    {
        if (portadorJugador == null) return;
        if (proyectilPrefabActual == null) return;
        if (weapon == null) return;

        if (!portadorJugador.ConsultarCooldown()) return;

        float potencia = SacarPotencia();
        /*
        Vector2 puntoOrigen = firePoint != null?
        (Vector2)firePoint.position : (portadorJugador != null ? (Vector2)portadorJugador.transform.position : (Vector2)transform.position);
        */

        Vector2 puntoOrigen = firePoint != null ?
        (Vector2)firePoint.position : (Vector2)transform.position;

        Vector2 target = pointerPosition;
        Vector2 direccion = (target - puntoOrigen).normalized;

        if (direccion.sqrMagnitude < 0.0001f)
        {
            direccion = (Vector2)transform.right;
        }

        GameObject instancia = Instantiate(proyectilPrefabActual, puntoOrigen, Quaternion.identity);
        if (instancia.TryGetComponent<Proyectil>(out Proyectil proyectil))
        {
            int danoArma = damageActual + Convert.ToInt32(potencia * 2f);
            proyectil.Configurar(portadorJugador, direccion, potencia, danoAdicional: danoArma);
        }
    }

    public float SacarPotencia()
    {
        if (portadorJugador == null) return 0f;
        float potencia = 0f;
        var j = portadorJugador; //solo para no escribir tanto xddd

        if (j.IsPressing == true)
        {
            j.TemporizadorPotencia = j.TemporizadorPotencia + Time.deltaTime;

            switch (j.TemporizadorPotencia)
            {
                case float when j.TemporizadorPotencia <= 0.4f && j.TemporizadorPotencia > 0:
                    potencia = 2f;
                    return potencia;
                case float when j.TemporizadorPotencia <= 0.8f && j.TemporizadorPotencia > 0.4f:
                    potencia = 4f;
                    return potencia;
                case float when j.TemporizadorPotencia <= 1.2f && j.TemporizadorPotencia > 0.8f:
                    potencia = 6f;
                    return potencia;
                case float when j.TemporizadorPotencia > 1.2f:
                    potencia = 7f;
                    return potencia;
                default:
                    return potencia;
            }
        }
        else
        {
            return potencia;
        }
    }
}