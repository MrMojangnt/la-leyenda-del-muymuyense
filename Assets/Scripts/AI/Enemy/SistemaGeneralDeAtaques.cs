using UnityEngine;

public class SistemaGeneralDeAtaques : MonoBehaviour
{
    public DatosGeneralesEnemigos Data;
    public bool atacando = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        atacando=true;
    }
}
