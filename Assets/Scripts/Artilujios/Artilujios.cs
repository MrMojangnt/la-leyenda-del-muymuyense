using UnityEngine;

public class Artilujios : MonoBehaviour
{
    public float esperaHasta;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Esperar(float tiempo)
    {
        esperaHasta = Time.time + tiempo;
    }
}
//