using UnityEngine;

public class DestruirEnUnPlazo : MonoBehaviour
{
    public float timering;
    public float TiempoObjetivo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timering += Time.deltaTime;
        if (timering >= TiempoObjetivo)
        {
            Destroy(gameObject);
        }
    }
}
