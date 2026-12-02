using UnityEngine;

public class Rutina : MonoBehaviour
{
    public PathFinding[] PathFindingScript;
    public int[] Horarios;
    [SerializeField] private int indice = 0;
    public DayNightController Day;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Day.Horasas == 0)
        {
            indice = 0;
        }
        if (Day.Horasas == Horarios[indice] && indice <= PathFindingScript.Length)
        {
            PathFindingScript[indice].enabled = true;
            if (transform.position == PathFindingScript[indice].PosicionEsperada.position)
            {
                PathFindingScript[indice].enabled = false;
                indice++;
            }
        }
        

        
    }
}
