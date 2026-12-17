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
        VerificarLibroAbierto();
    }

    //el nombre del prefab es LibroAlquimia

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