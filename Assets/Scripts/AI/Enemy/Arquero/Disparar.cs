using Unity.Mathematics;
using UnityEngine;

public class Disparar : MonoBehaviour
{
    public GameObject Flecha;
    public Movimiento Jugador;
    public float Timering;
    public bool Timer = false;
    public float TiempoEntreDisparo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Timer == true){
            Timering += Time.deltaTime;
        }
        else
        {
            Timering =0;
        }
        if (Timering >= TiempoEntreDisparo)
        {
            Timering =0f;
            GameObject flechita = Instantiate(Flecha, transform.parent.position, quaternion.identity);
            Vector2 direccion = (Jugador.transform.position - transform.parent.position).normalized;
            flechita.GetComponent<FlechaMovimiento>().Lanzar(direccion);
        }

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Movimiento mov))
        {
            Jugador= mov;
            Timer = true;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Movimiento mov))
        {
            Timer = false;
            Jugador= null;
        }
    }
}
