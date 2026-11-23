using UnityEngine;
using UnityEngine.InputSystem;

public class movement: MonoBehaviour
{
    public float velocidad = 6f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 direccion;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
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

        if(spriteRenderer != null)
        {
            if(movX < 0f) spriteRenderer.flipX = true;
            else if (movX > 0f) spriteRenderer .flipX = false;
        }
    }

    void FixedUpdate()
    {
        if(rb != null)
        {
            rb.linearVelocity = direccion * velocidad;
        }
    }
}
