using UnityEngine;
using UnityEngine.UI;   

public class MesaAlquimia : MonoBehaviour
{
    public float TemporizadorPocion;
    private float maxDuracion; //cuanto va a durar hacer la pocion
    public bool pocionEnCurso; //se está haciendo la pocion
    public Image progressPotionBar;
    public Image panelMesaAlquimia;

    private GameObject jugadorObject;
    private mainCharacter jugadorScript;
    private GameObject jugadorHealthBar;

    public bool LibroAbierto;

    public Collider2D colliderMesaAlquimia;
    
    
    
    //contenedor del prefab
    public GameObject prefabLibroRecetasAlquimia;
    private Vector3 posPrefabLibroRecetasAlquimia;

    private GameObject Instancia;


    private void Start()
    {
        jugadorObject = GameObject.FindGameObjectWithTag("Player");

        if(jugadorObject == null) Debug.Log("XD COMO NO VA A HABER JUGADOR");

        jugadorScript = jugadorObject.GetComponentInParent<mainCharacter>();
                
        foreach(Transform children in jugadorObject.transform)
        {
            if(children.CompareTag("HealthBar") == true)
            {
                jugadorHealthBar = children.gameObject;
                break;
            }
        }

        if(prefabLibroRecetasAlquimia == null) return;
        posPrefabLibroRecetasAlquimia.x = 382.5f;
        posPrefabLibroRecetasAlquimia.y  = 239f;
        posPrefabLibroRecetasAlquimia.z = 0f;

        if(progressPotionBar != null)
        {
            progressPotionBar.enabled = false;//para que esté desactivado mientras no esté crafteandose
        }
        
        
    
    }   

    private void FixedUpdate()
    {
        ActualizarPotionBar();
        VerificarLibroAbierto();
    }

    private void SetearPrefab()
    {
        //el nombre del prefab es LibroAlquimia
        
    }

    void OnMouseDown()
    {
        Debug.Log("Has clickeado");
        if(LibroAbierto == false)
        {
            Instancia = Instantiate(prefabLibroRecetasAlquimia, posPrefabLibroRecetasAlquimia, Quaternion.identity);
            Instancia.transform.SetParent(gameObject.transform);

            MarcarActivo();
            
        }


    }

    private bool VerificarLibroAbierto()
    {
        var grimorio = GameObject.FindGameObjectWithTag("Grimorio");

        if(grimorio == null)
        {
            LibroAbierto = false;
            jugadorScript._speed = 6f;
            return false;
        }
        else
        {
            LibroAbierto = true;

            return true;
        }
    }

    private void ActualizarPotionBar()
    {
        if(progressPotionBar == null) return;
        if(pocionEnCurso == false) return;

        TemporizadorPocion += Time.deltaTime;
        progressPotionBar.fillAmount = TemporizadorPocion / maxDuracion;

        if(TemporizadorPocion >= maxDuracion) TerminarCrafteo();

    }
    private void EmpezarCrafteo()
    {
        if(pocionEnCurso == true) return;

        if (VerificarCrafteo())
        {
            maxDuracion = Random.Range(25f, 35f);

            TemporizadorPocion = 0f;
            progressPotionBar.fillAmount = 0f;

            pocionEnCurso = true;
            progressPotionBar.enabled = true;
        }

        
    }


    private void TerminarCrafteo()
    {
        pocionEnCurso = false;
        progressPotionBar.enabled = false;
        TemporizadorPocion = 0f;
        progressPotionBar.fillAmount = 0f;
    }

    public bool VerificarCrafteo()
    {
        //if se puede craftear xd, no están hechos los scriptable objects
       // if(Slot1) return false; //para evitar error de compilacion xd
        return true;
    }
    
    public Canvas BuscarLifeHealthBar()
    {
        var CanvasEnJugadorObject = jugadorObject.transform.GetComponentsInChildren<Canvas>();

        foreach(Canvas CanvasObjects in CanvasEnJugadorObject)
        {
            if(CanvasObjects.CompareTag("HealthBar") == true)
            {
                return CanvasObjects;
            }
        }

        return null;
    }

    public void MarcarActivo()
    {
        LibroAbierto = true;
        if(LibroAbierto == true)
        {
            var barrita = BuscarLifeHealthBar();

            barrita.enabled = false;

            jugadorScript._speed = 0f;
        }
    }

}