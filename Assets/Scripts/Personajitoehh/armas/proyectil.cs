using UnityEngine;

public class Proyectil : MonoBehaviour
{
    [SerializeField] private float velocidad;
    [SerializeField] private float tiempoVida = 3f;
    
    private float gravedad = 4f;

    private Vector2 direccion = Vector2.right;
    private Vector2 velocidadActual;
    private Characters lanzador;
    private int danoExtra;
    private float angulo;

    public void Configurar(Characters Tirador, Vector2 dir, float potencia, int danoAdicional = 0)
    {
        lanzador = Tirador;


        if(lanzador == null) return;
        if(lanzador.weaponInUse == null) return;
        if(lanzador.weaponInUse.weapon == null) return;
        

        
        if(lanzador.weaponInUse.weapon == null) return;
        velocidad = potencia + 1.5f;
        
        direccion = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
        danoExtra = danoAdicional;

        velocidadActual = direccion.normalized * velocidad; //velocidad inicial

        angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angulo);

        Destroy(gameObject, tiempoVida);
    }

    private void Update()
    {
        //para la caida
        velocidadActual.y = velocidadActual.y - (gravedad * Time.deltaTime);
        transform.position = transform.position + (Vector3)(velocidadActual * Time.deltaTime);
        angulo = Mathf.Atan2(velocidadActual.y, velocidadActual.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angulo);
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