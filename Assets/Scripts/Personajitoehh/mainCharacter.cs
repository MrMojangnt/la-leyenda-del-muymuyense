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

    //para el ataque
    private bool recibiendoDanio;
    public float TimeCooldown;
    private float cooldownAtaque;

    public GameObject personajeVisual;
    private Vector2 pointerPos;

    [Header("Atacar a Distancia")]
    [SerializeField] private GameObject proyectilPrefab;
    [SerializeField] private Transform firePoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        weaponInUse = GetComponentInChildren<WeaponController>();
        cooldownAtaque = 2f;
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

        if(Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Atacar();
        }
        
        
    }

    public bool ConsultarCooldown()
    {
        if(TimeCooldown <= 0)
        {
            TimeCooldown = cooldownAtaque;
            return true;
        }
        else
        {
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

    void Atacar()
    {
        if(weaponInUse == null)
        {
            weaponInUse = GetComponentInChildren<WeaponController>();
        }

        var tipoAlcance = weaponInUse !=null? 
        weaponInUse.tipoAlcance: _tipoAlcance.puno;

        
        switch (tipoAlcance)
        {
            case _tipoAlcance.puno:
            case _tipoAlcance.CuerpoACuerpo:
                AtacarCuerpoACuerpo();
                break;
            case _tipoAlcance.ADistancia:
                AtacarADistancia();
                break;
        }
    }

    

    void AtacarCuerpoACuerpo()
    {
        var targetCollider = BuscarCollider();
        if(targetCollider == null) return;
        var target = targetCollider.GetComponentInParent<Enemies>();
        if (target == null) return;

        if (CanAttack() && ConsultarCooldown())
        {
            target.RecibirDano(this, damageType.PlayertoEnemy, enemigo: target);
        }
    }

    bool CanAttack()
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
        if(!ConsultarCooldown()) return;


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
            int danoArma = weaponInUse != null ? weaponInUse.damageActual : 0;
            proyectil.Configurar(this, direccion, danoArma);
        }

    }
}