using UnityEngine;

public class ZonaSpawnNoSalir : MonoBehaviour
{
    public bool IsDentro;
    public string TagComprobacion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsDentro=true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(TagComprobacion))
        {
            IsDentro = true;
        }
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag(TagComprobacion))
        {
            IsDentro = true;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(TagComprobacion))
        {
            IsDentro = false;
        }
    }
}
