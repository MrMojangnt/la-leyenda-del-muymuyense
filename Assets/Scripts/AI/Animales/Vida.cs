using UnityEngine;

public class Vida : MonoBehaviour
{
    public int TiempoDeVita;
    public float Timering;
    [Header("Tiempo de vida en 3 ciclos")]
    public float TiempoDeVidaEnSegundos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Timering += Time.deltaTime;
        if (Timering >= TiempoDeVidaEnSegundos)
        {
            TiempoDeVita +=1;
            Timering = 0;
        }
        if (TiempoDeVita == 3)
        {
            Destroy(gameObject);
        }
    }
}
