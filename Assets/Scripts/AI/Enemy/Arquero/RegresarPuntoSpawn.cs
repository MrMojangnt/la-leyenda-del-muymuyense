using System.Threading;
using UnityEngine;

public class RegresarPuntoSpawn : MonoBehaviour
{
    private Patrullar patrullar;
    public bool OnSpawn = true;
    public Vector2 DirSpawn;
    public float tiempoParaAsentarse;
    private SeguirAlJugador SeguirPlayer;
    private Collider2D zona;
    private bool regresando = false;
    private float timering = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        patrullar = GetComponent<Patrullar>();
        zona = patrullar.ObjetoSpawn.GetComponent<Collider2D>();
        SeguirPlayer = GetComponentInChildren<SeguirAlJugador>();
    }

    // Update is called once per frame
    void Update()
    {
        if (zona == null) return;

        bool dentro = zona.OverlapPoint(transform.position);

        if (!dentro && SeguirPlayer.PlayerSeen == false)
        {
            regresando = true;
            timering = 0f;
        } else if (regresando)
        {
            timering += Time.deltaTime;
            if (timering >= tiempoParaAsentarse)
            {
                regresando = false;
                timering = 0f;
            }
        }

        OnSpawn = !regresando;
        if (regresando)
        {
            DirSpawn = ((Vector2)patrullar.ObjetoSpawn.transform.position - (Vector2)transform.position).normalized ;
            transform.position += (Vector3)(DirSpawn * patrullar.velocidad * Time.deltaTime);
        }
    }
}
