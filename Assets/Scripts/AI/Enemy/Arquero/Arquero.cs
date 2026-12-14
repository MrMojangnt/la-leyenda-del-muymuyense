using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Arquero : MonoBehaviour
{
    public Movimiento Jugador;
    public float velocidad;
    public bool Huyendo= false;
    public Vector2 Direccionhuida;
    public EnemieData EnemigoStats;
    public bool PuedePatrullar;
    public bool PuedeAlertar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnemigoStats = GetComponent<DatosGeneralesEnemigos>().Enemigos;
        velocidad = EnemigoStats.speed;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Huyendo == true){
            
            Direccionhuida = ((Vector2)(transform.position - Jugador.transform.position)).normalized;
            transform.parent.position += (Vector3)(Direccionhuida * velocidad * Time.deltaTime);
            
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
        if (other.TryGetComponent(out Movimiento player))
        {
            Huyendo = false;
            
        }
    }



}
