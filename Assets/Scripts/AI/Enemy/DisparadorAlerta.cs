using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class DisparadorAlerta : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Alertar alerto;
    public EnemieData enemies;
    public Vector2 dir;
    public bool Llegar;
    void Start()
    {
        enemies = GetComponent<DatosGeneralesEnemigos>().Enemigos;
    }

    // Update is called once per frame
    void Update()
    {
        if (alerto != null)
        {
            if (alerto.Sealerto == true && Llegar == false)
            {
                dir = ((Vector2)alerto.JugadorVistoUbi).normalized;
                transform.position += (Vector3)(dir * enemies.speed * Time.deltaTime);
                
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
