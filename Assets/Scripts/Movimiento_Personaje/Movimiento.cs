using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Movimiento: mainCharacter
{
    [Header("Referencias")]
    [SerializeField] private Animaciones animaciones;
    private Vector2 direccion;

    private void Awake()
    {
        //rb = GetComponent<Rigidbody2D>(); comentado porque lo hereda de characters
        if(animaciones == null)
        {
            animaciones = GetComponent<Animaciones>();
        }
        if (animaciones == null)
        {
            animaciones = GetComponentInChildren<Animaciones>();
        }
    }

    public override void Update()
    {
        base.Update();
        LeerEntrada();

        if (animaciones != null)
        {
            animaciones.SetMoveInput(direccion, false);
        }
    }

    private void FixedUpdate()
    {
        if(rb == null) return;

        if(Time.timeScale <= 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = direccion * _speed;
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
}
