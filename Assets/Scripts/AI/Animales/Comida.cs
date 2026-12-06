using UnityEngine;

public class Comida : MonoBehaviour
{
    public ComidaAnimales ScriptableObjects;
    public RadarComida radarComida;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (radarComida != null){
            if (radarComida.transform.parent.position == transform.position)
            {
                radarComida.hambre +=ScriptableObjects.SubidonComida;
                Destroy(gameObject);
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out RadarComida radar))
        {
            radarComida= radar;
            
            
        }
    }
}
