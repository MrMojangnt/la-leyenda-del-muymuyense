using UnityEngine;

public class Rutina : MonoBehaviour
{
    public PathFinding[] PathFindingScript;
    [SerializeField] private int indice = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (indice >= PathFindingScript.Length)
        {
            indice = 0;
        }
        
        
    }
}
