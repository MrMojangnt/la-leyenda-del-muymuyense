using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Arquero : MonoBehaviour
{
    public Movimiento Jugador;
    public float velocidad;
    public bool Huyendo= false;
    public bool AlreadyHuyendo = false;
    public Vector3 Direccionhuida;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Huyendo == true){
            if (AlreadyHuyendo == false){
                Direccionhuida = transform.parent.position - Jugador.transform.position;
                AlreadyHuyendo = true;
                transform.parent.position = Vector3.MoveTowards(transform.parent.position,Direccionhuida.normalized,velocidad*Time.deltaTime);
            }
            if(transform.parent.position == Direccionhuida)
            {
                AlreadyHuyendo = false;
            }
        }
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.TryGetComponent(out Movimiento player))
        {
            Jugador = player;
            
            Huyendo = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Huyendo = false;
        }
    }



}
