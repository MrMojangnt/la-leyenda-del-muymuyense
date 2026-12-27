using UnityEngine;

public class AnimacionesAuto : MonoBehaviour
{
    private Vector3 PosicionAnterior;
    private float umbral = 0.001f;
    [Header("Animaciones: d,i,arriba, abajo")]
    public AnimatorForObject[] Animaciones;
    private SpriteRenderer Spriter;
    public Sprite Idle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PosicionAnterior = transform.position;
        Spriter = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (transform.position == PosicionAnterior)
        {
            Spriter.sprite = Idle;
        }
        else {
            Vector3 diferencia = transform.position - PosicionAnterior;
            if (diferencia.x > umbral)
            {
                //Mueve derecha
                ApagarTodos();
                Animaciones[0].Disparador = true;
                
            }
            else if (diferencia.x < -umbral)
            {
                //Mueve izquierda
                ApagarTodos();
                Animaciones[1].Disparador = true;
            }

            if (diferencia.y > umbral)
            {
                //Mueve arriba
                ApagarTodos();
                Animaciones[2].Disparador = true;
            }
            else if (diferencia.y < -umbral)
            {
                //Mueve abajo
                ApagarTodos();
                Animaciones[3].Disparador = true;
            }
            PosicionAnterior = transform.position;
        }
    }
    void Update()
    {
        
    }
    void ApagarTodos()
    {
        for(int i = 0; i < Animaciones.Length; i++)
        {
            Animaciones[i].Disparador =false;
        }
    }
}
