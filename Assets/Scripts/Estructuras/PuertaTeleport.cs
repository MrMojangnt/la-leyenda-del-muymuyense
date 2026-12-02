using UnityEngine;

public class PuertaTeleport : MonoBehaviour
{
    public Transform UbicacionDelAdentro;
    public bool CanUserEnter;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //Teletransportarse a la ubicacion de una casa
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && CanUserEnter == true)
        {
            other.transform.position = UbicacionDelAdentro.position;
        }
        if (other.CompareTag("NPC"))
        {
            other.transform.position = UbicacionDelAdentro.position;
        }
    }

}
