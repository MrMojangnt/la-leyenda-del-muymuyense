using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SistemaAgua : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadAgua = 2f;
    [SerializeField] private float amplitud = 0.08f;

    [Header("Movimiento del personaje")]
    [SerializeField] private float velocidadActual = 2f;

    [Header("Efectos")]
    [SerializeField] private float velocidadNado = 2f;

    [Header("Efectos")]
    [SerializeField] private Color colorAgua = new Color(0.1f,0.5f,0.9f,0.7f);

    private SpriteRenderer spriteAgua;
    private Vector3 escalaInicial;
    private bool personajeDentro;

    private void Awake()
    {
        spriteAgua = GetComponent<SpriteRenderer>();
        escalaInicial = transform.localScale;

        GetComponent<Collider2D>().isTrigger = true;

        if (spriteAgua != null)
            spriteAgua.color = colorAgua;
    }
    private void Update()
    {
        float onda = Mathf.Sin(Time.time * velocidadAgua) * amplitud;

        transform.localScale = new Vector3(
            escalaInicial.x,
            escalaInicial.y + onda,
            escalaInicial.z
        );
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            personajeDentro = true;
            Debug.Log("El personaje salió del agua");
        }
    }
    public bool EstaEnAgua()
    {
        return personajeDentro;
    }
    public float ObtenerVelocidadNado()
    {
        return velocidadNado;
    }
}
