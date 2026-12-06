using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class mainCharacter : Characters
{
    //jugador

    public float _bucks; 

    protected int _loyalty; //opinion que tiene el pueblo de nosotros en base a nuestras acciones
    private int luck; //para ver que tan probable es que le ocurran ciertos eventos aleatorios
    private int _wisdom; //estadistica de que tan sabio es el jugador, ayuda a que tan facil aprende habilidades
    private int _perception; //detecta rastros ocultos, trampas, si un npc es realmente un monstruo


    private _tipoAlcance tipoAlcance999; //por alguna razon sale tipoAlcance1 entonces 999 porque si XD
    //temporizadores
    public float TimeCooldown; //para verificar si puede atacar
    public float TemporizadorPotencia;//para determinar la potencia segun cuanto presione
    //se está pensando en eliminar cooldown ataque para que dependa del arma y no del personaje
    
    private bool IsPressing;

    public GameObject personajeVisual;
    private Vector2 pointerPos;

    [Header("Atacar a Distancia")]
    [SerializeField] private GameObject proyectilPrefab;
    [SerializeField] private Transform firePoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        weaponInUse = GetComponentInChildren<WeaponController>();
        tipoAlcance999 = weaponInUse != null?
        weaponInUse.tipoAlcance: _tipoAlcance.puno;
        //cooldownAtaque = 2f;
    }

    void Update()
    {
        pointerPos= GetPointerInput();
        if(weaponInUse != null) 
        {weaponInUse.pointerPosition = pointerPos;}


       if (TimeCooldown > 0)
        {
            TimeCooldown-= Time.deltaTime;
            if(TimeCooldown < 0) TimeCooldown = 0;
        }

        if(Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame == true)
        {
            IsPressing = true;
            TemporizadorPotencia = 0;
            TemporizadorPotencia += Time.deltaTime;
            if(tipoAlcance999 == _tipoAlcance.puno || tipoAlcance999 == _tipoAlcance.CuerpoACuerpo)
            {
                AtacarCuerpoACuerpo();  
            }
        }

        if (Mouse.current != null && Mouse.current.leftButton.isPressed == true)
        {
            if(IsPressing == true)
            {
                TemporizadorPotencia = TemporizadorPotencia + Time.deltaTime;
            }
            
        }

        if(Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame == true)
        {
            if(IsPressing == true && tipoAlcance999 == _tipoAlcance.ADistancia)
            {
                AtacarADistancia();
                TemporizadorPotencia = 0f;
                IsPressing = false;
            }
        }
        
        
    }

    public bool ConsultarCooldown(int casito, float cooldownParametro = 0)
    {
        float cooldownPorSiAcaso;
        if(weaponInUse.weapon== null) cooldownPorSiAcaso = 2f;
        else
        {
            cooldownPorSiAcaso = weaponInUse.weapon.cooldownAtaque;
        }
        switch (casito)
        {
            case 1:
                if(TimeCooldown <= 0)
                {
                    if(weaponInUse.weapon == null)
                    TimeCooldown = cooldownPorSiAcaso;
                    return true;
                }
                else
                {
                    return false;
                }
            case 2:
                if(TimeCooldown <= cooldownParametro)
                {
                    TimeCooldown = cooldownPorSiAcaso;
                    return true;
                }
                else
                {
                    return false;
                }
            default:
                return false;

        }
    }
    public override void Morir(Characters cadaver)
    {

        if (_currentHP <= 0)
        {
            _speed = 0;
            _strenght = 0;
            _bucks = 0;
            
            personajeVisual.SetActive(false);

        }
    }   
    
    
    public Vector2 GetPointerInput()
    {
        if(Mouse.current == null) return Vector2.zero;
        Vector3 mousePos = Mouse.current.position.ReadValue();
        mousePos.z = Camera.main.nearClipPlane;

        return Camera.main.ScreenToWorldPoint(mousePos);
    }
    

    public bool SpendMoney(float price) //Gastar Dinero
    {
        //codigo de cuando tradea
        if(price > _bucks) return false;
        else
        {
            _bucks -= price;
            return true;
        }
        
    }

    //metodos par atacar
    private Collider2D BuscarCollider()
    {

        var punto = Physics2D.OverlapPoint(pointerPos);
        if(punto==null) return null;

        if (transform.root == punto.transform.root)
        {
            return null;
        }
        else{return punto;}

    }

    
    void AtacarCuerpoACuerpo()
    {
        if(weaponInUse == null)
        {
            weaponInUse = GetComponentInChildren<WeaponController>();
        }

        var targetCollider = BuscarCollider();
        if(targetCollider == null) return;
        var target = targetCollider.GetComponentInParent<Enemies>();
        if(target == null) return;

        if(CanAttack() && ConsultarCooldown(1))
        {
            target.RecibirDano(this, damageType.PlayertoEnemy, enemigo : target);
        }

    }
    

    private bool CanAttack()
    {
        if(this == null) return false;
        var targetCollider = BuscarCollider();
        if(targetCollider == null) return false;

        var targetObject = targetCollider.transform.root;

        Vector3 playerPos = transform.position;
        Vector3 targetPos = targetObject.transform.position;

        float distancia = Vector3.Distance(playerPos, targetPos);

        if(weaponInUse == null)
        {
            float alcance = 2f;
            return distancia <= alcance;
        }
        else
        {
            return distancia <= weaponInUse.alcanceActual;
        }
    }

    void AtacarADistancia()
    {
        if(proyectilPrefab == null) return;
        if(weaponInUse == null) return;
        if(!ConsultarCooldown(2, weaponInUse.weapon.cooldownAtaque - 0.2f)) return;

        float potencia = SacarPotencia();


        Vector2 puntoOrigen = firePoint !=null? 
        (Vector2)firePoint.position: (weaponInUse != null ?(Vector2)weaponInUse.transform.position :(Vector2)transform.position);
        
        Vector2 target = weaponInUse != null ? weaponInUse.pointerPosition : pointerPos;
        Vector2 direccion = target - puntoOrigen;

        if(direccion.sqrMagnitude < 0.0001f)
        {
            direccion = weaponInUse != null ? (Vector2)weaponInUse.transform.right : Vector2.right;
        }

        GameObject instancia = Instantiate(proyectilPrefab, puntoOrigen, Quaternion.identity);
        if(instancia.TryGetComponent(out Proyectil proyectil))
        {
            int danoArma = (weaponInUse != null ? weaponInUse.damageActual : 0) + Convert.ToInt32(potencia * 2f);
            proyectil.Configurar(this, direccion, potencia, danoAdicional : danoArma);
        }

    }

    private float SacarPotencia()
    {
        float potencia = 0;

        if(IsPressing == true)
        {
            TemporizadorPotencia += Time.deltaTime;
    
            switch (TemporizadorPotencia)
            {
                case float when TemporizadorPotencia <= 0.35f && TemporizadorPotencia > 0f:
                    potencia = 1;
                    return potencia;
                case float when TemporizadorPotencia <= 0.7f && TemporizadorPotencia > 0.35f:
                    potencia = 2;
                    return potencia;
                case float when TemporizadorPotencia <= 1.05f && TemporizadorPotencia > 0.7f:
                    potencia = 3;
                    return potencia;
                case float when TemporizadorPotencia <= 1.4f && TemporizadorPotencia > 1.05f:
                    potencia = 4;
                    return potencia;
                case float when TemporizadorPotencia <= 1.75f && TemporizadorPotencia > 1.4f:
                    potencia = 5;
                    return potencia;
                case float when TemporizadorPotencia >1.75f:
                    potencia = 6f;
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