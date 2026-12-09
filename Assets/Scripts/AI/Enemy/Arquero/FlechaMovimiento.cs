using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class FlechaMovimiento : MonoBehaviour
{
    public float velocidad = 8f;
    public float tiempoDeExistencia = 2f;

    public Vector3 direccion;
    public float timering = 0f;
    public GameObject FlechaIncrustada;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Lanzar(Vector2 dir)
    {
        direccion = dir;

        transform.rotation = Quaternion.FromToRotation(new Vector3(1f,1f,0f), dir);
        
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += (Vector3)(direccion * velocidad * Time.deltaTime);
        timering += Time.deltaTime;
        if (timering >= tiempoDeExistencia)
        {
            timering = 0;
            GameObject Incrustada = Instantiate(FlechaIncrustada,transform.position, Quaternion.FromToRotation(new Vector3(-1f,-1f,0f), direccion));
            Destroy(gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Movimiento _)){
            //Jocksand agrega aca que te haga dano, que te quite vida pues
            Destroy(gameObject);
        }
    }

}
