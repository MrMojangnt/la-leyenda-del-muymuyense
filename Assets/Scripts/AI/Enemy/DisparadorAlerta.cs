using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class DisparadorAlerta : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Alertar alerto;
    public EnemieData enemies;
    public Vector2 dir;
    public bool Llegar;
    public float timering;
    void Start()
    {
        enemies = GetComponent<DatosGeneralesEnemigos>().Enemigos;
        Llegar = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (alerto != null)
        {
            if (alerto.Sealerto == true && Llegar == false)
            {
                timering += Time.deltaTime;
                dir = ((Vector2)alerto.JugadorVistoUbi).normalized;
                transform.position += (Vector3)(dir * enemies.speed * Time.deltaTime);
                if (timering >= 4)
                {
                    timering = 0;
                    Llegar = true;
                }
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Alertar alr))
        {
            alerto = alr;
        }
    }
}
