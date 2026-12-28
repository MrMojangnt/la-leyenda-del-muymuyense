using System.IO.Pipes;
using System.Threading;
using UnityEngine;

public class RadarComida : MonoBehaviour
{
    public int hambre;
    public bool hambriento = false;
    public Comida ObtenerComida;
    public AnimalesIA AnimalPath;
    public float timering;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timering += Time.deltaTime;
        if (timering >= 25)
        {
            timering = 0f;
            hambre -= 3;
        }

        if (hambre <= 40)
        {
            hambriento = true;
            if (ObtenerComida != null)
            {
                transform.parent.position = Vector2.MoveTowards(transform.parent.position, ObtenerComida.transform.position, AnimalPath.velocidad * Time.deltaTime);
            }
        } else
        {
            hambriento = false;
        }
        if (hambre < 80 && ObtenerComida != null)
        {
            transform.parent.position = Vector2.MoveTowards(transform.parent.position, ObtenerComida.transform.position, AnimalPath.velocidad * Time.deltaTime);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Comida comida))
        {
            ObtenerComida = comida;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Comida comida))
        {
            ObtenerComida = null;
        }
    }
}
