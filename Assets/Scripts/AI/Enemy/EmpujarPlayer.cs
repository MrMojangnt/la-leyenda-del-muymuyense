using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.Rendering;

public class EmpujarPlayer : MonoBehaviour
{
    public Rigidbody2D RigidBodyJugador;
    public float fuerza =8f;
    public float duracionEmpuje= 0.2f;
    public Movimiento movement;
    public GameObject Flecha;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            RigidBodyJugador = collision.rigidbody;
            Vector2 direccion = (RigidBodyJugador.position - (Vector2)transform.position).normalized;
            movement = RigidBodyJugador.GetComponent<Movimiento>();
            movement.Aturdir(duracionEmpuje);
            RigidBodyJugador.AddForce(direccion * fuerza, ForceMode2D.Impulse);
        }
    }
}
