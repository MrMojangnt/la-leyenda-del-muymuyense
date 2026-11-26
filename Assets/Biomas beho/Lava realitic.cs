using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Lava : MonoBehaviour
{
    [Header("Animación")]
    [SerializeField] private SpriteRenderer spriteLava;
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private float intensidad = 0.2f;

    [SerializeField] private Color colorOscuro = 
     new Color(0.8f, 0.1f, 0f);

    [SerializeField] private Color colorBrillante = 
       new Color(1f, 0.7f, 0.05f);

    [Header("Daño")]
    [SerializeField] private int daño = 1;
    [SerializeField] private float intervaloDaño = 1f;

    private Collider2D triggerCollider;

    private float escalaBaseY;
    private float tiempoSiguienteDaño;
    private float temporizador;

    private void Awake()
    {
        if(spriteLava == null)
        {
            spriteLava = GetComponentInChildren<SpriteRenderer>();
        }

        triggerCollider = GetComponent<Collider2D>();

        triggerCollider.isTrigger = true;

        if(spriteLava != null)
        {
            escalaBaseY = spriteLava.transform.localScale.y;
        }
    } 

    private void Update()
    {
        if (spriteLava == null) return;

        temporizador += Time.deltaTime;

        float onda = (Mathf.Sin(temporizador * velocidad) * 1f) / 2f;

        spriteLava.color = Color.Lerp(
            colorOscuro,
            colorBrillante,
            onda
        );

        float variacion = Mathf.Sin(temporizador * velocidad)
        * intensidad * 0.05f;

        Transform objetivo = spriteLava.transform;

        objetivo.localScale = new Vector3(
            objetivo.localScale.x,
            escalaBaseY + variacion,
            objetivo.localScale.z
        );
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        Characters player = other.GetComponentInParent<Characters>();

        if( player == null) return;


        bool esJugador = other.CompareTag("Player") ||
        other.transform.root.CompareTag("Player") ||
        player.CompareTag("Player");

        if (!esJugador) return;

        if (Time.time < tiempoSiguienteDaño) return;

        player.RecibirDano("Player", DataTypes.damageType.Lava, daño );

        tiempoSiguienteDaño = Time.time + intervaloDaño;
    }
};