using UnityEngine;

public class ZonaSpawnNoSalir : MonoBehaviour
{
    public bool IsDentro;
    public bool detector;
    public string TagComprobacion;
    public float timering;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsDentro=true;
    }

    // Update is called once per frame
    void Update()
    {
        if (detector == true && IsDentro == false)
        {
            timering += Time.deltaTime;
            if (timering >= 2)
            {
                IsDentro = true;
                timering = 0;
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(TagComprobacion))
        {
            detector = true;
        }
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag(TagComprobacion))
        {
            detector = true;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(TagComprobacion))
        {
            IsDentro = false;
            detector = false;
        }
    }
}
