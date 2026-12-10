using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

[RequireComponent(typeof(Rigidbody2D))]
public class Movimiento: mainCharacter
{
    [Header("Referencias")]
    [SerializeField] private Animaciones animaciones;
    private Vector2 direccion;
    private float tiempoAturdido;
    public void Aturdir(float duracion) => tiempoAturdido = duracion;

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

    void LateUpdate()
    {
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

        if (tiempoAturdido > 0f)
        {
            tiempoAturdido -= Time.fixedDeltaTime;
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

        float valor = 1f;

        if(_status == statusEffect.ebrio) valor = valor * -1f;

        if(teclado.leftArrowKey.isPressed || teclado.aKey.isPressed) movX -= valor;
        if(teclado.rightArrowKey.isPressed || teclado.dKey.isPressed) movX += valor;
        if(teclado.downArrowKey.isPressed || teclado.sKey.isPressed) movY -= valor;
        if(teclado.upArrowKey.isPressed || teclado.wKey.isPressed) movY += valor;

        //boton provisional
        if(teclado.bKey.isPressed) VerificarPocion();

        //boton soltar
        if(teclado.qKey.isPressed) SoltarItem();


        direccion = new Vector2(movX, movY).normalized;
    }


}
