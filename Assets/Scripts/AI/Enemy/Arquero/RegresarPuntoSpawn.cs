using UnityEngine;

public class RegresarPuntoSpawn : MonoBehaviour
{
    public Patrullar patrullar;
    public bool OnSpawn = true;
    public Vector2 DirSpawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        patrullar = GetComponent<Patrullar>();
    }

    // Update is called once per frame
    void Update()
    {
        OnSpawn = patrullar.ObjetoSpawn.GetComponent<ZonaSpawnNoSalir>().IsDentro;
        if (OnSpawn == false)
        {
            DirSpawn = ((Vector2)(patrullar.ObjetoSpawn.transform.position)*2).normalized ;
            transform.position += (Vector3)(DirSpawn * patrullar.velocidad * Time.deltaTime);
        }
    }
}
