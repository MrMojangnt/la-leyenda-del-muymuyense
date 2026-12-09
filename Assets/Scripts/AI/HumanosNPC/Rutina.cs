using UnityEngine;

public class Rutina : MonoBehaviour
{
    public PathFinding[] PathFindingScript;
    public int[] Horarios;
    [SerializeField] private int indice = 0;
    public DayNightController Day;
    public PathFinding[] RandomPathScript;
    public int rndRutine;
    public int randomIndex;
    public bool HasRandomRutine = false;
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
            rndRutine = Random.Range(0,10);
        }
        if (Day.Horasas == Horarios[indice] && indice <= PathFindingScript.Length && rndRutine <= 8)
        {
            
            PathFindingScript[indice].enabled = true;
            if (transform.position == PathFindingScript[indice].PosicionEsperada.position)
            {
                PathFindingScript[indice].enabled = false;
                indice++;
            }
        }
        else if(rndRutine >= 9 && HasRandomRutine == true)
        {
            randomIndex= Random.Range(0, RandomPathScript.Length);
            RandomPathScript[randomIndex].enabled = true;
            if (transform.position == PathFindingScript[indice].PosicionEsperada.position)
            {
                RandomPathScript[indice].enabled = false;

            }
        }
        

        
    }
}
