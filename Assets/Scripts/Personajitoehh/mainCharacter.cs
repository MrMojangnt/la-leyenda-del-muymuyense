using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class mainCharacter : Characters
{
    //jugador

    public float _bucks;

    public int _loyalty; //opinion que tiene el pueblo de nosotros en base a nuestras acciones
    public int luck; //para ver que tan probable es que le ocurran ciertos eventos aleatorios
    public int _wisdom; //estadistica de que tan sabio es el jugador, ayuda a que tan facil aprende habilidades
    private int _perception; //detecta rastros ocultos, trampas, si un npc es realmente un monstruo


    private _tipoAlcance tipoAlcance999; //por alguna razon sale tipoAlcance1 entonces 999 porque si XD
    //temporizadores
    public float TimeCooldown; //para verificar si puede atacar
    public float TemporizadorPotencia;//para determinar la potencia segun cuanto presione
                                      //se está pensando en eliminar cooldown ataque para que dependa del arma y no del personaje

    public bool IsPressing;

    public int maxXP;
    public int XP;

    private Vector2 pointerPos;

    [SerializeField] public Inventario inventarioJugador;
    [SerializeField] public AccesoRapido accesoRapido;

    [Header("Atacar a Distancia")]
    [SerializeField] private GameObject proyectilPrefab;
    [SerializeField] private Transform firePoint;


    [SerializeField] protected Animaciones animaciones;

    void Start()
    {
        nivel = 1;
        rb = GetComponent<Rigidbody2D>();
        CalcularMaxXPPorNivel();
        weaponInUse = GetComponentInChildren<WeaponController>();
        tipoAlcance999 = weaponInUse != null ?
        weaponInUse.tipoAlcance : _tipoAlcance.puno;
        //cooldownAtaque = 2f;
    }

    void Update()
    {
        if (_currentHP <= 0)
        {
            Morir(this);
        }

        ActualizarArma();

        pointerPos = GetPointerInput();
        if (weaponInUse != null)
        { weaponInUse.pointerPosition = pointerPos; }


        if (TimeCooldown > 0)
        {
            TimeCooldown -= Time.deltaTime;
            if (TimeCooldown < 0) TimeCooldown = 0;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame == true)
        {
            InvocarAtaquesCuerpoACuerpo();
            return;
        }

        if (Mouse.current != null && Mouse.current.leftButton.isPressed == true)
        {
            if (IsPressing == true)
            {
                TemporizadorPotencia = TemporizadorPotencia + Time.deltaTime;
            }

        }

        if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame == true)
        {
            if (IsPressing == true && tipoAlcance999 == _tipoAlcance.ADistancia)
            {
                weaponInUse.AtacarADistancia();
                TemporizadorPotencia = 0f;
                IsPressing = false;
            }
        }
    }

    //solo para las animaciones
    public void ActivarAtaqueAnimacion()
    {
        animaciones.PlayAttack();
    }

    public void ActivarHurtAnimacion()
    {
        animaciones.PlayHurt();
    }

    private void InvocarAtaquesCuerpoACuerpo()
    {
        switch (tipoAlcance999)
        {
            case _tipoAlcance.puno:
                AtacarConPuno();
                break;
            case _tipoAlcance.CuerpoACuerpo:
                weaponInUse.AtacarCuerpoACuerpo();
                break;
            case _tipoAlcance.ADistancia:
                IsPressing = true;
                TemporizadorPotencia = 0;
                TemporizadorPotencia += Time.deltaTime;
                break;
        }
    }
    public bool ConsultarCooldown()
    {
        float cooldownPorSiAcaso;
        if (weaponInUse == null || weaponInUse.weapon == null) cooldownPorSiAcaso = 2f;
        else
        {
            cooldownPorSiAcaso = weaponInUse.weapon.cooldownAtaque;
        }
        if (TimeCooldown <= 0)
        {
            TimeCooldown = cooldownPorSiAcaso;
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

            animaciones.PlayDeath();
            gameObject.SetActive(false);

        }
    }

    //metodos de xp
    public void AddXP(int experienciaLaboralXD)
    {
        if (experienciaLaboralXD == 0) return;

        XP += experienciaLaboralXD;

        while (XP >= maxXP)
        {
            XP -= maxXP;
            SubirNivel();
        }
    }

    private void SubirNivel()
    {
        nivel++;
        _maxHP += 10;
        _strenght += 5;
        CalcularMaxXPPorNivel();
    }

    public void CalcularMaxXPPorNivel()
    {
        int numBase = 100;
        int incremento = 150;
        maxXP = numBase + (nivel - 1) * incremento;
    }

    public static Vector2 GetPointerInput()
    {
        if (Mouse.current == null) return Vector2.zero;
        Vector3 mousePos = Mouse.current.position.ReadValue();
        mousePos.z = Camera.main.nearClipPlane;

        return Camera.main.ScreenToWorldPoint(mousePos);
    }

    private void ActualizarArma()
    {
        if (weaponInUse == null) return;

        tipoAlcance999 = weaponInUse.tipoAlcance;
    }

    public void VerificarArma()
    {
        if (accesoRapido == null)
        {
            Debug.LogError("No hay un script de acceso rapido asignado en el script del objeto del jugador");
            return;
        }

        if (accesoRapido.armaEnMano == false)
        {
            weaponInUse = null;
            return;
        }

        weaponInUse = GetComponentInChildren<WeaponController>();
        Debug.Log($"WeaponinUse sigue siendo nula creo. Mira: {weaponInUse}");
        if (weaponInUse != null) return;

        var weaponObject = MyUtilities.BuscarHijoPorTag(gameObject.transform, "Weapon");
        weaponInUse = weaponObject.GetComponent<WeaponController>();
        Debug.Log($"WeaponinUse sigue siendo nula creo. Mira: {weaponInUse}");


        if (weaponInUse == null)
        {
            weaponInUse = weaponObject.GetComponentInChildren<WeaponController>();
        }

        Debug.Log($"WeaponinUse sigue siendo nula creo. Mira: {weaponInUse}");


    }

    //metodos par atacar
    public Collider2D BuscarCollider()
    {

        var punto = Physics2D.OverlapPoint(pointerPos);
        if (punto == null) return null;

        if (transform.root == punto.transform.root)
        {
            return null;
        }
        else { return punto; }

    }

    private void AtacarConPuno()
    {
        var targetCollider = BuscarCollider();
        if (targetCollider == null) return;
        var target = targetCollider.GetComponentInParent<Enemies>();
        if (target == null) return;

        if (ConsultarCooldown())
        {
            ActivarAtaqueAnimacion();

            if (CanAttack(targetCollider))
            {
                target.RecibirDano(this, damageType.PlayertoEnemy, enemigo: target);
            }
        }
    }


    public bool CanAttack(Collider2D targetCollider)
    {
        if (this == null) return false;
        if (targetCollider == null) return false;

        var targetObject = targetCollider.transform.root;

        if (targetObject.CompareTag("Enemy") == false)
        {
            return false;
        }

        Vector3 playerPos = transform.position;
        Vector3 targetPos = targetObject.transform.position;

        float distancia = Vector3.Distance(playerPos, targetPos);

        if (weaponInUse == null)
        {
            float alcance = 2f;
            return distancia <= alcance;
        }
        else
        {
            return distancia <= weaponInUse.alcanceActual;
        }
    }

    public void SoltarItem() //para verificar que el jugador tenga un item en su jerarquia, probablemente lo cambie cuando determinemos como será el inventario
    {
        var itemAgarrable = gameObject.GetComponentInChildren<AgarrarItem>();
        if (itemAgarrable == null) return;

        itemAgarrable.transform.SetParent(null);
        itemAgarrable.agarrado = false;
    }


    public void VerificarPocion()
    {
        var pocionScript = gameObject.GetComponentInChildren<PocionController>();
        if (pocionScript == null) return;
        else
        {
            pocionScript.BeberPocion(this);
        }
    }

}