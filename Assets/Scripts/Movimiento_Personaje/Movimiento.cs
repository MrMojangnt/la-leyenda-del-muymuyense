using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class movement: MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField]private float velocidad = 6f;

    [Header("Referencias opcionales")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Vector2 direccion;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if(spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Update()
    {
        LeerEntrada();
        ActualizarVolteo();
    }

    private void FixedUpdate()
    {
        if(rb == null) return;

        if(Time.timeScale <= 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = direccion * velocidad;
    }




    private void LeerEntrada()
    {
        var teclado = Keyboard.current;
        if (teclado == null)
        {
            direccion = Vector2.zero;
            return;
        }
        float movX = 0f;
        float movY = 0f;

        if(teclado.leftArrowKey.isPressed || teclado.aKey.isPressed) movX -= 1f;
        if(teclado.rightArrowKey.isPressed || teclado.dKey.isPressed) movX += 1f;
        if(teclado.downArrowKey.isPressed || teclado.sKey.isPressed) movY -= 1f;
        if(teclado.upArrowKey.isPressed || teclado.wKey.isPressed) movY += 1f;

        direccion = new Vector2(movX, movY).normalized;
    }

    private void ActualizarVolteo()
    {
        if(spriteRenderer == null) return;

        if (direccion.x < -0.1f)
        {
            spriteRenderer.flipX = true;
        }
        else if (direccion.x > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
    }
}
