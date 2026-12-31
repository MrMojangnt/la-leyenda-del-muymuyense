using UnityEngine;

public class AnimatorForEnemies : MonoBehaviour
{
    private Vector3 PosicionAnterior;
    private float umbral = 0.001f;
    [Header("Animaciones: d,i,arriba, abajo")]
    public AnimatorForObject[] AnimacionesMovimiento;
    public AnimatorForObject[] AnimacionesAtaque;
    public AnimatorForObject[] AnimacionesHurt;
    public AnimatorForObject[] AnimacionesDeath;
    public AnimatorForObject[] AnimacionesIdle;

    private float tiempoAtaqueRestante = 0;
    public float duracionAtaque = 0.4f;

    private float tiempoHurtRestante = 0f;
    public float duracionHurt = 0.4f;

    private bool isDead;
    private int ultimaDireccion = 3;


    private SpriteRenderer Spriter;
    public Sprite Idle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PosicionAnterior = transform.position;
        if (Spriter == null)
        {
            Spriter = GetComponent<SpriteRenderer>();
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (isDead == true) return;

        if (VerificarAnimacionConTemporizador()) return;

        if (transform.position == PosicionAnterior)
        {
            ActivarIdle();
        }
        else
        {
            Vector3 diferencia = transform.position - PosicionAnterior;
            if (diferencia.x > umbral)
            {
                //Mueve derecha
                ultimaDireccion = 0;
                ApagarTodos();
                AnimacionesMovimiento[0].Disparador = true;

            }
            else if (diferencia.x < -umbral)
            {
                //Mueve izquierda
                ultimaDireccion = 1;
                ApagarTodos();
                    AnimacionesMovimiento[1].Disparador = true;
            }

            if (diferencia.y > umbral)
            {
                //Mueve arriba
                ultimaDireccion = 2;
                ApagarTodos();
                AnimacionesMovimiento[2].Disparador = true;
            }
            else if (diferencia.y < -umbral)
            {
                //Mueve abajo
                ultimaDireccion = 3;
                ApagarTodos();
                AnimacionesMovimiento[3].Disparador = true;
            }
            PosicionAnterior = transform.position;
        }
    }
    private bool VerificarAnimacionConTemporizador()
    {
        if (tiempoAtaqueRestante > 0f)
        {
            tiempoAtaqueRestante -= Time.deltaTime;
            PosicionAnterior = transform.position;
            return true; //si se retorna true el update va a terminar
        }

        if (tiempoHurtRestante > 0f)
        {
            tiempoHurtRestante -= Time.deltaTime;
            PosicionAnterior = transform.position;
            return true;
        }

        return false;
    }

    private void ActivarIdle()
    {
        if (isDead) return;
        if (AnimacionesIdle == null || AnimacionesIdle.Length == 0)
        {
            ApagarTodos();
            if (Spriter != null && Idle != null)
            {
                Spriter.sprite = Idle;
            }
            return;
        }
        if (ultimaDireccion <0 || ultimaDireccion >= AnimacionesIdle.Length) return;
        if (AnimacionesIdle[ultimaDireccion] != null && AnimacionesIdle[ultimaDireccion].Disparador == true) return;

        ApagarTodos();
        ActivarArrayAnimado(AnimacionesIdle);
    }

    public void ActivarAtaque()
    {
        if (isDead) return;
        tiempoAtaqueRestante = duracionAtaque;
        ApagarTodos();

        ActivarArrayAnimado(AnimacionesAtaque);
    }

    public void ActivarHurt()
    {
        if (isDead) return;
        tiempoHurtRestante = duracionHurt;
        ApagarTodos();
        ActivarArrayAnimado(AnimacionesHurt);
    }

    public void ActivarDeath()
    {
        isDead = true;
        tiempoAtaqueRestante = 0f;
        tiempoHurtRestante = 0f;
        ApagarTodos();
        ActivarArrayAnimado(AnimacionesDeath);
    }

    private void ActivarArrayAnimado(AnimatorForObject[] animatorArray)
    {
        if (animatorArray == null || animatorArray.Length == 0) return;
        if (ultimaDireccion < 0 || ultimaDireccion >= animatorArray.Length) return;

        if (animatorArray[ultimaDireccion] != null)
        {
            animatorArray[ultimaDireccion].Disparador = true;
        }
    }

    void ApagarTodos()
    {
        ApagarArreglo(AnimacionesMovimiento);
        ApagarArreglo(AnimacionesAtaque);
        ApagarArreglo(AnimacionesHurt);
        ApagarArreglo(AnimacionesDeath);
        ApagarArreglo(AnimacionesIdle);
    }

    void ApagarArreglo(AnimatorForObject[] arreglo)
    {
        if (arreglo == null) return;
        for (int i = 0; i < arreglo.Length; i++)
        {
            if (arreglo[i] != null)
                arreglo[i].Disparador = false;
        }
    }
}
