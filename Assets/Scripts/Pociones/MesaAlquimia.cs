using Unity.VisualScripting.Antlr3.Runtime.Tree;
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
    private Canvas jugadorHealthBar;

    public bool LibroAbierto;
    private bool velocidadBloqueada;

    public Collider2D colliderMesaAlquimia;



    //contenedor del prefab
    public GameObject prefabLibroRecetasAlquimia;
    private Vector3 posPrefabLibroRecetasAlquimia;

    private GameObject Instancia;


    private void Start()
    {
        jugadorObject = GameObject.FindGameObjectWithTag("Player");

        if (jugadorObject == null)
        {
            Debug.Log("XD COMO NO VA A HABER JUGADOR");
            return;
        }

        jugadorScript = jugadorObject.GetComponentInParent<mainCharacter>();

        if(jugadorScript == null) return;

        CalcularMaximaDuracion();

        jugadorHealthBar = BuscarLifeHealthBar();


        if (prefabLibroRecetasAlquimia == null) return;
        posPrefabLibroRecetasAlquimia.x = 382.5f;
        posPrefabLibroRecetasAlquimia.y = 239f;
        posPrefabLibroRecetasAlquimia.z = 0f;

        if (progressPotionBar != null)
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
        if (MyUtilities.VerificarDistancia(jugadorObject, transform.gameObject, 3.5f) == true)
        {
            Debug.Log("Has clickeado");
            if (LibroAbierto == false)
            {
                Instancia = Instantiate(prefabLibroRecetasAlquimia, posPrefabLibroRecetasAlquimia, Quaternion.identity);
                Instancia.transform.SetParent(gameObject.transform);

                MarcarActivo();
            }
        }



    }

    private bool VerificarLibroAbierto()
    {
        var grimorio = GameObject.FindGameObjectWithTag("Grimorio");

        if(grimorio == null)
        {
            if(LibroAbierto || velocidadBloqueada)
            {
                MarcarInactivo();
            }
            return false;
        }
        else
        {
            LibroAbierto = true;
            return true;
        }
    }

    private void CalcularMaximaDuracion()
    {
        if(jugadorScript._wisdom > 100) jugadorScript._wisdom = 100;

        int multiplicador = jugadorScript._wisdom switch //el nombre como ya dije es porque no se me ocurre otro XD
        {
            0 => -45,
            int when jugadorScript._wisdom > 0 && jugadorScript._wisdom <= 5 => -40,
            int when jugadorScript._wisdom > 5 && jugadorScript._wisdom <= 10 => -35,
            int when jugadorScript._wisdom > 10 && jugadorScript._wisdom <= 15 => -30,
            int when jugadorScript._wisdom > 15 && jugadorScript._wisdom <= 20 => -25,
            int when jugadorScript._wisdom > 20 && jugadorScript._wisdom <= 25 => -20,
            int when jugadorScript._wisdom > 25 && jugadorScript._wisdom <= 30 => -15,
            int when jugadorScript._wisdom > 30 && jugadorScript._wisdom <= 35 => -10,
            int when jugadorScript._wisdom > 35 && jugadorScript._wisdom <= 40 => -5,
            int when jugadorScript._wisdom > 40 && jugadorScript._wisdom <= 45 => 0,
            int when jugadorScript._wisdom > 45 && jugadorScript._wisdom <= 50 => 5,
            int when jugadorScript._wisdom > 50 && jugadorScript._wisdom <= 55 => 10,
            int when jugadorScript._wisdom > 55 && jugadorScript._wisdom <= 60 => 15,
            int when jugadorScript._wisdom > 60 && jugadorScript._wisdom <= 65 => 20,
            int when jugadorScript._wisdom > 65 && jugadorScript._wisdom < 70 => 25,
            int when jugadorScript._wisdom >= 70 => 30,
            _ => -45
        };


        maxDuracion -= multiplicador;

        if(maxDuracion <= 0)
        {
            maxDuracion = 10;
        }
    }
    

    private void ActualizarPotionBar()
    {
        if (progressPotionBar == null) return;
        if (pocionEnCurso == false) return;

        TemporizadorPocion += Time.deltaTime;
        progressPotionBar.fillAmount = TemporizadorPocion / maxDuracion;

        if (TemporizadorPocion >= maxDuracion) TerminarCrafteo();

    }
    private void EmpezarCrafteo()
    {

        if (pocionEnCurso == true) return;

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

        foreach (Canvas CanvasObjects in CanvasEnJugadorObject)
        {
            if (CanvasObjects.CompareTag("HealthBar") == true)
            {
                return CanvasObjects;
            }
        }

        return null;
    }

    public void MarcarInactivo()
    {
        LibroAbierto = false;
        if(jugadorHealthBar != null) jugadorHealthBar.enabled = true;

        if(jugadorScript != null && velocidadBloqueada == true)
        {
            jugadorScript._speed = 6f;
            velocidadBloqueada = false;
        }
    }
    

    public void MarcarActivo()
    {
        LibroAbierto = true;
        if(jugadorHealthBar != null) jugadorHealthBar.enabled = false;

        if(jugadorScript != null && velocidadBloqueada == false)
        {
            jugadorScript._speed = 0f;
            velocidadBloqueada = true;
        }
        
    }

}