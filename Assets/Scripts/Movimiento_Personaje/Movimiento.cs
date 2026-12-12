using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Movimiento : mainCharacter
{
    [Header("Referencias")]
    [SerializeField] private Animaciones animaciones;
    [SerializeField] private Transform visual;

    [Header("Correr (Shift)")]
    [SerializeField] private float multiplicadorCorrer = 1.6f;

    [Header("Agacharse (C)")]
    [SerializeField] private float multiplicadorAgachado = 0.5f;
    [SerializeField, Range(0.4f, 1f)] private float escalaAgachado = 0.8f;
    [SerializeField] private float suavizadoAgachado = 14f;
    [SerializeField] private float velocidadAnimAgachado = 0.6f;
    [SerializeField] private float compensacionPies = 2.5f;

    [Header("Salto (Espacio)")]
    [SerializeField] private float alturaSalto = 1.2f;
    [SerializeField] private float duracionSalto = 0.55f;
    [SerializeField] private float enfriamientoSalto = 0.2f;
    [SerializeField] private float multiplicadorSalto = 1.1f;

    public bool Corriendo => corriendo;
    public bool Agachado => agachado;
    public bool Saltando => saltando;

    private Vector2 direccion;
    private float tiempoAturdido;
    public void Aturdir(float duracion) => tiempoAturdido = duracion;

    private bool corriendo;
    private bool agachado;
    private bool saltando;
    private float tiempoSalto;
    private float proximoSalto;
    private float escalaActual = 1f;
    private Vector3 posVisualBase;
    private Vector3 escalaVisualBase = Vector3.one;

    private void Awake()
    {
        if (animaciones == null)
        {
            animaciones = GetComponent<Animaciones>();
        }
        if (animaciones == null)
        {
            animaciones = GetComponentInChildren<Animaciones>();
        }

        if (visual == null && animaciones != null)
        {
            SpriteRenderer sr = animaciones.GetComponentInChildren<SpriteRenderer>();
            if (sr != null) visual = sr.transform;
        }
        if (visual != null)
        {
            posVisualBase = visual.localPosition;
            escalaVisualBase = visual.localScale;
        }
    }

    void LateUpdate()
    {
        LeerEntrada();
        float altura = ActualizarSalto();
        ActualizarVisual(altura);

        if (animaciones != null)
        {
            animaciones.SetMoveInput(direccion, corriendo);
            animaciones.SetVelocidadAnimacion(agachado ? velocidadAnimAgachado : 1f);
        }
    }
    private void FixedUpdate()
    {
        if (rb  == null) return;
        
        if (Time.timeScale <= 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        if (tiempoAturdido > 0f)
        {
            tiempoAturdido -= Time.fixedDeltaTime;
            return;
        }
        float mult = 1f;
        if (corriendo) mult = multiplicadorCorrer;
        else if (agachado) mult = multiplicadorAgachado;
        if (saltando) mult *= multiplicadorSalto;

        rb.linearVelocity = direccion * _speed * mult;
    } 
    private void LeerEntrada()
    {
        var teclado = Keyboard.current;
        if (teclado == null)
        {
            direccion = Vector2.zero;
            corriendo = false;
            agachado = false;
            return;
        }
        float movX = 0f;
        float movY = 0f;

        float valor = 1f;

        if (_status == statusEffect.ebrio) valor = valor * -1f;

        if(teclado.leftArrowKey.isPressed || teclado.aKey.isPressed) movX -= valor;
        if (teclado.rightArrowKey.isPressed || teclado.dKey.isPressed) movX += valor;
        if (teclado.downArrowKey.isPressed || teclado.sKey.isPressed) movY -= valor;
        if (teclado.upArrowKey.isPressed || teclado.wKey.isPressed) movY += valor;

        if (teclado.bKey.isPressed) VerificarPocion();

        if (teclado.qKey.isPressed) SoltarItem();

        direccion = new Vector2(movX, movY).normalized;

        agachado = !saltando && teclado.cKey.isPressed;
        corriendo = !agachado && teclado.leftShiftKey.isPressed && direccion.sqrMagnitude > 0.01f;

        if (teclado.spaceKey.wasPressedThisFrame) IniciarSalto();
    }   
    private void IniciarSalto()
    {
        if (saltando || agachado || tiempoAturdido > 0f || Time.time < proximoSalto) return;

        saltando = true;
        tiempoSalto = 0f;
        if (animaciones != null) animaciones.PlayJump();
    } 
    private float ActualizarSalto()
    {
        if (!saltando) return 0f;

        tiempoSalto += Time.deltaTime;
        float t = Mathf.Clamp01(tiempoSalto / Mathf.Max(0.05f, duracionSalto));

        if (t >= 1f)
        {
            saltando = false;
            proximoSalto = Time.time + enfriamientoSalto;
            return 0f;
        }
        return 4f * t * (1f - t) * alturaSalto;
    }
    private void ActualizarVisual(float altura)
    {
        if (visual == null) return;

        float objetivo = agachado ? escalaAgachado : 1f;
        escalaActual = Mathf.Lerp(escalaActual, objetivo, suavizadoAgachado * Time.deltaTime);

        visual.localScale = new Vector3(escalaVisualBase.x * (1f +(1f - escalaActual) * 0.5f),
        escalaVisualBase.y * escalaActual, escalaVisualBase.z);

        float bajarPies = (1f - escalaActual) * compensacionPies; 
        visual.localPosition = posVisualBase + Vector3.up * (altura - bajarPies);
    }
}