using System.Data.Common;
using UnityEngine;

public class Alertar : MonoBehaviour
{
    public bool Visto;
    public bool SeEncuentraVisible;
    public Movimiento Jugador;
    public Vector2 JugadorVistoUbi;
    public GameObject AlertaPrefab;
    private AnimatorForObject Disparadore;
    private bool aparecer;
    public ZonaSpawnNoSalir Area;
    public float timering;
    public bool Sealerto;
    public int numEnemiesTST;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Disparadore = AlertaPrefab.GetComponent<AnimatorForObject>();
    }

    // Update is called once per frame
    void Update()
    {
        //Desactivar prefab de visto.
        if (Visto == true && aparecer == true)
        {
            if (Disparadore.conclusion == true)
            {
                AlertaPrefab.SetActive(false);
                aparecer = false;
            }
        }
        if (Visto == true)
        {
            timering += Time.deltaTime;
            if (timering >= 3)
            {
                Sealerto = true;
            }
        }
        if (SeEncuentraVisible == false && Visto == true)
        {
            
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Movimiento Jd))
        {
            Jugador = Jd;
            AlertaPrefab.SetActive(true);
            Disparadore.Disparador = true;
            JugadorVistoUbi = Jugador.transform.position;
            Visto = true;
            aparecer = true;
            SeEncuentraVisible = true;
        }
        if (collision.CompareTag("Enemy"))
        {
            numEnemiesTST++;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Movimiento Jd))
        {
            Jugador = null;
            SeEncuentraVisible = false;
        }
    }
}
