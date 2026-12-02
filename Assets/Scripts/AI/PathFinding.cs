using UnityEngine;

public class PathFinding : MonoBehaviour
{
    public string Destino;
    public Transform[] PathToDoSomething;
    public Transform PosicionEsperada;
    public float Speed = 6f;
    private int indice = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        
        if (transform.position == PosicionEsperada.position)
        {
            indice = PathToDoSomething.Length +1;
            return;
            
        }
        if (indice >= PathToDoSomething.Length) 
        {
            return;
        }
        transform.position = Vector2.MoveTowards(transform.position, PathToDoSomething[indice].position, Speed * Time.deltaTime);
        if (transform.position == PathToDoSomething[indice].position)
        {
            indice++;
        }
        
        
    }
}
