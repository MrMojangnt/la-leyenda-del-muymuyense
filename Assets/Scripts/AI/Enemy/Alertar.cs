using UnityEngine;

public class Alertar : MonoBehaviour
{
    public bool Visto;
    public Movimiento Jugador;
    public Transform JugadorVistoUbi;
    public GameObject AlertaPrefab;
    private AnimatorForObject Disparadore;
    private bool aparecer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Disparadore = AlertaPrefab.GetComponent<AnimatorForObject>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Visto == true && aparecer == true)
        {
            if (Disparadore.conclusion == true)
            {
                AlertaPrefab.SetActive(false);
                aparecer = false;
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Movimiento Jd))
        {
            Jugador = Jd;
            AlertaPrefab.SetActive(true);
            Disparadore.Disparador = true;
            JugadorVistoUbi = Jugador.transform;
            Visto = true;
            aparecer = true;
        }
    }
}
