using UnityEngine;
using UnityEngine.UI;   

public class MesaAlquimia : MonoBehaviour
{
    public float TemporizadorPocion;
    private float maxDuracion; //cuanto va a durar hacer la pocion
    public bool pocionEnCurso; //se está haciendo la pocion
    public Image progressPotionBar;
    public Image panelMesaAlquimia;

    public bool LibroAbierto;

    public Collider2D colliderMesaAlquimia;
    
    
    
    //contenedor del prefab
    public GameObject prefabLibroRecetasAlquimia;
    private Vector3 posPrefabLibroRecetasAlquimia;
    private InteractuableMesaAlquimia InteractuableScript;



    private void Start()
    {
        if(prefabLibroRecetasAlquimia == null) return;
        posPrefabLibroRecetasAlquimia.x = 382.5f;
        posPrefabLibroRecetasAlquimia.y  = 239f;
        posPrefabLibroRecetasAlquimia.z = 0f;

        if(progressPotionBar != null)
        {
            progressPotionBar.enabled = false;//para que esté desactivado mientras no esté crafteandose
        }
        
        
    
    }   

    private void Update()
    {
        ActualizarPotionBar();
        if(InteractuableScript != null)
        {
            LibroAbierto = InteractuableScript.LibroAbierto;
        }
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
            Instantiate(prefabLibroRecetasAlquimia, posPrefabLibroRecetasAlquimia, Quaternion.identity);
            LibroAbierto = true;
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

    private void VolverFalseLibroAbierto()
    {
        LibroAbierto = false;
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
    
}