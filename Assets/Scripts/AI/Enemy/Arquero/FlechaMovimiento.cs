using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class FlechaMovimiento : MonoBehaviour
{
    public float velocidad = 8f;
    public float tiempoDeExistencia = 5f;

    public Vector2 direccion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Lanzar(Vector2 dir)
    {
        direccion = dir;

        transform.rotation = Quaternion.FromToRotation(new Vector3(1f,1f,0f), dir);

        Destroy(gameObject,tiempoDeExistencia);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += (Vector3)(direccion * velocidad * Time.deltaTime);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Movimiento _)){
            //Jocksand agrega aca que te haga dano, que te quite vida pues
            Destroy(gameObject);
        }
    }

}
