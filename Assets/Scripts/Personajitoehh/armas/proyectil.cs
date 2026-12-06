using UnityEngine;

public class Proyectil : MonoBehaviour
{
    [SerializeField] private float velocidad;
    [SerializeField] private float tiempoVida = 3f;
    
    private float gravedad = 9.8f;

    private Vector2 direccion = Vector2.right;
    private Vector2 velocidadActual;
    private Characters lanzador;
    private int danoExtra;

    public void Configurar(Characters Tirador, Vector2 dir, float potencia, int danoAdicional = 0)
    {
        lanzador = Tirador;
        
        if(lanzador.weaponInUse.weapon == null) return;
        velocidad = potencia + 1.5f;
        
        direccion = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
        danoExtra = danoAdicional;

        velocidadActual = direccion.normalized * velocidad; //velocidad inicial

        float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angulo);

        Destroy(gameObject, tiempoVida);
    }

    private void Update()
    {
        transform.position += (Vector3)(direccion * velocidad * Time.deltaTime);
        //para la caida
        velocidadActual.y = velocidadActual.y - (gravedad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(lanzador != null &&  other.transform.root == lanzador.transform.root) return;

        Enemies enemigo = other.GetComponentInParent<Enemies>();
        if(enemigo != null && lanzador != null)
        {
            enemigo.RecibirDano(lanzador, damageType.PlayertoEnemy, daño: danoExtra, enemigo: enemigo);
            Destroy(gameObject);
        }
    }

}